# Performance Optimization Opportunities — AddressFormatter.NET

> **Scope:** `src/AddressFormatter.Core` and `src/AddressFormatter.DependencyInjection` (15 handwritten runtime C# files + 6 generated configuration files)  
> **Target Framework:** `netstandard2.1`  
> **Hot Path:** `AddressFormatter.FormatAddress` / `FormatAddressLines`

## Implementation Status

All Critical, Moderate and Info findings below have been addressed. Notes on items where the final implementation differs from the recommendation:

- **C2 (Dedupe):** comma-level deduplication *was* intended (it mirrors the reference `cleanupRender` in OpenCage's address-formatter, and the `cr` / `ph` OpenCage testcases depend on it). The discarded `modifier` result was a bug, not dead work. `Dedupe` now dedupes ", "-separated chunks within each line, and runs once after the regex loop instead of on all 12 iterations.
- **C1 (abbreviations):** the abbreviation regex was mis-ported (`$@"(^|\\s)...\\b"` in a verbatim string matches a literal backslash), so abbreviations never applied. It is now `(^|\s)Src\b` with substitution `${1}Dest`, cached per `ComponentReplacement`. Template `replace` rules are parsed once per template and cached.
- **M4 (`GetCountyCode`):** the substring check was reversed. It now checks whether the input county *contains* a known name (e.g. "Città metropolitana di Firenze" → `FI`), matching the reference implementation.
- **Stubble template cache (new):** Stubble's default parsed-template cache holds only 15 entries, fewer than the number of distinct templates and `{{#first}}` bodies. It is now sized to 4096. This doubled throughput across the OpenCage testcase corpus.

Verified against all 471 OpenCage `testcases` (468 → 471 passing).

## Executive Summary

Every call to `AddressFormatter.FormatAddress` executes a 6-stage pipeline. Profiling the code statically reveals significant CPU and heap-allocation overhead concentrated in three areas:

1. **Uncached `new Regex(...)` inside nested loops and hot-path methods** (`AddressCleaner`, `AddressHelpers`) — up to `23 × R` regex constructions per address in template replacements, and hundreds per call when `Abbreviate = true`.
2. **Redundant & dead-work `Dedupe` inside a 12-iteration regex loop** (`Renderer.CleanupRender`) — splits, allocates dictionaries/lists, and rejoins the rendered string 24 times per address, including an inner `Dedupe` call whose return value is discarded.
3. **O(K × A) linear scans and full collection copies** (`AddressHelpers.ApplyAliases`, `AddressCleaner.CleanupInput`, `GetStateCode`, `GetCountyCode`) — copies ~100 alias mappings twice per call and linearly scans them for all 23 dictionary keys (most of which are `null`).

```mermaid
flowchart LR
    A["ToInternalAddress<br/>(M1: 23 keys, 0 capacity)"] --> B["DetermineCountryCode<br/>(M5/M6: ToUpper, 2x lookup)"]
    B --> C["ApplyAliases<br/>(C3: 2x list copy, O(K*A))"]
    C --> D["FindTemplate<br/>(OK: Dict lookup)"]
    D --> E["CleanupInput<br/>(C1: new Regex in loops,<br/>M3/M4: linear scans)"]
    E --> F["Render + CleanupRender<br/>(C2: 24x Dedupe + dead work,<br/>M2: 2x ToDictionary)"]
```

---

## Scan Execution Checklist

| Pattern / Recipe | Hits | Notes |
|---|---:|---|
| `.IndexOf("...")` without `StringComparison` | 0 | Clean |
| `.Substring(` | 0 | Clean |
| `.StartsWith` / `.EndsWith` without `StringComparison` | 0 | Clean |
| `.Contains("...")` without `StringComparison` | 0 | Clean |
| `.ToLower()` / `.ToUpper()` (culture-sensitive) | 4 | 3 in `AddressHelpers.cs`, 1 in `Renderer.cs` |
| Chained `.Replace()` (3+ on one line) | 0 | 8 single regex `.Replace(` calls |
| `params` array allocations | 0 | Clean |
| LINQ on `IEnumerable<char>` | 0 | Clean |
| `new Regex(` total | 22 | **10 uncached** (5 in loops / 5 per-call) vs **12 static compiled** (`0/22` `[GeneratedRegex]`) |
| Static `Regex.Replace` / `Regex.Split` calls | 2 | `Regex.Split` in `GetFirstHelper`, `Regex.Replace` in `PostFormatReplace` |
| `static readonly (IReadOnly)Dictionary<` | 6 | `0/6` `FrozenDictionary` (requires .NET 8+) |
| Per-call `new List<` / `new Dictionary<` | 4 | 3 `List<string>`, 1 `Dictionary<string, int>` (+ 2 `.ToDictionary()`, 3 `.ToList()`) |
| `StringComparison.CurrentCulture*` | 4 | All in `AddressCleaner.cs` (`GetStateCode` / `GetCountyCode`) |
| LINQ calls on hot path | 23 | Includes O(N×M) scans, list copies, duplicate `ToDictionary` |
| `new HttpClient(` / uncached `JsonSerializerOptions` | 0 | Clean (unused `System.Text.Json` package in `.csproj`) |
| Unsealed vs sealed leaf classes | 10 / 0 | `0/10` runtime classes sealed |

---

## 🔴 Critical Findings

### C1. Uncached `new Regex(...)` Inside Nested Loops and Hot-Path Methods (10 instances)

- **Impact:** Parses and constructs `Regex` objects on every `FormatAddress` invocation — up to `23 × R` regexes per address in `CleanupInput` template replacements and hundreds per call when `options.Abbreviate == true`.
- **Locations:**
  - `src/AddressFormatter.Core/AddressCleaner.cs`: L80, L85, L94 (inside `foreach (inputKey)` × `foreach (replacement)`), L105 (`washingtonRegex`), L138–140 (`multiCodeRegex`, `postcodeRangeRegex`), L169 (inside triple-nested abbreviation loop), L181 (`urlRegex`)
  - `src/AddressFormatter.Core/AddressHelpers.cs`: L57 (`componentRegex`), L110 (`camelToSnakeRegex`)
- **Recommended Fix:**
  1. Hoist the 6 static-pattern regexes (`washingtonRegex`, `multiCodeRegex`, `postcodeRangeRegex`, `componentRegex`, `camelToSnakeRegex`) to `private static readonly Regex` fields with `RegexOptions.Compiled`.
  2. Replace `urlRegex` (`^https?://`) with `value.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || value.StartsWith("https://", StringComparison.OrdinalIgnoreCase)`.
  3. In `CleanupInput` replacements (L76–98):
     - Skip keys whose value is `null`/whitespace before iterating replacements.
     - Replace `new Regex($"^{inputKey}=")` with a plain prefix check (`replacement[0].StartsWith(inputKey, StringComparison.OrdinalIgnoreCase) && replacement[0].Length > inputKey.Length && replacement[0][inputKey.Length] == '='`).
     - Cache or pre-compile the template replacement patterns (e.g., via `ConcurrentDictionary<string, Regex>` or pre-built compiled regexes on `Template`).
     - Avoid calling both `IsMatch` and `Replace` on the same regex (L87–89); `Replace` already returns the original string reference when there is no match.
  4. In `CleanupInput` abbreviations (L165–174): check `!string.IsNullOrWhiteSpace(input[abbreviation.Component])` *before* entering the inner `foreach (var replacement in abbreviation.Replacements)` loop, and pre-compile/cache the replacement regexes.
  5. Defer `multiCodeRegex.Match(input.Postcode)` (L140) until the `else if` branch at L150 so it is not executed when `Postcode.Length > 20` or when `postcodeRangeRegex` matches.
- **Caveat:** `AddressFormatter.Core` targets `netstandard2.1`. If multi-targeting `net8.0+`, use `[GeneratedRegex]` for static patterns.

---

### C2. Redundant & Dead-Work `Dedupe` Inside 12-Iteration Regex Loop in `CleanupRender` (Compound Allocation)

- **Impact:** `CleanupRender` runs twice per `Render()` call (L106 and L116) and invokes `Dedupe(modifiedText.Split('\n'), ...)` on **every** iteration of the 12-regex loop — 24 full `Split` + `Dictionary` + `List` + `string.Join` cycles per address. Furthermore, the inner `modifier` callback (`s => { Dedupe(s.Split(", "), ", "); }`) **discards its return value** because C# strings are immutable — 100% wasted allocations on every line of every iteration.
- **Location:** `src/AddressFormatter.Core/Renderer.cs`: L39–81
- **Recommended Fix:**

```csharp
private static string Dedupe(string[] inputChunks, string delimiter)
{
    var seen = new HashSet<string>(inputChunks.Length, StringComparer.Ordinal);
    var result = new List<string>(inputChunks.Length);

    foreach (var chunk in inputChunks)
    {
        var trimmedChunk = chunk.Trim();

        if (string.Equals(trimmedChunk, "new york", StringComparison.OrdinalIgnoreCase))
        {
            seen.Add(trimmedChunk);
            result.Add(trimmedChunk);
            continue;
        }

        if (seen.Add(trimmedChunk))
        {
            result.Add(trimmedChunk);
        }
    }

    return string.Join(delimiter, result);
}

private static string CleanupRender(string text)
{
    var modifiedText = text;
    foreach (var (regex, replacement) in CleanupReplacementsRegex)
    {
        modifiedText = regex.Replace(modifiedText, replacement);
    }

    return Dedupe(modifiedText.Split('\n'), "\n").Trim();
}
```

- **Additional cleanups in `Renderer.cs`:**
  - Remove redundant `$"{text}"` (L70) and `$"{trimmedChunk}"` (L59) string interpolations.
  - Replace `Dictionary<string, int>` + `ContainsKey` + indexer with `HashSet<string>` + `seen.Add(...)`.
- **Caveat:** Verify against `RendererTests` / OpenCage test cases whether comma-level deduplication was intended. If it is required, change `modifier` to `Func<string, string>` and run it once after the regex loop rather than inside it.

---

### C3. O(K × A) Linear Alias Scan and Full List Copies on Every `FormatAddress` Call

- **Impact:** Every `FormatAddress` call copies `input.Keys` to a `List<string>`, copies all ~100 `Aliases` to a `List<AliasMapping>`, filters and copies them into a *second* `List<AliasMapping>` for non-small-district countries (~95%+ of calls), allocates a new `AliasMapping` via `AliasMapping.District`, and runs `tailoredAliases.FirstOrDefault(a => a.Alias == key)` (~2,300 string comparisons + 23 closure allocations per call).
- **Locations:**
  - `src/AddressFormatter.Core/AddressHelpers.cs`: L135–160
  - `src/AddressFormatter.Core/Configuration/AliasMapping.cs`: L8–12
- **Recommended Fix:**
  - Pre-build a `static readonly Dictionary<string, string>` (`Alias → Name`, `StringComparer.Ordinal`) once at startup.
  - Make `SmallDistrictCountries` a `HashSet<string>` (`StringComparer.Ordinal`).
  - Handle the `"district"` override directly without copying any list:

```csharp
foreach (var key in inputKeys)
{
    var targetName = key == "district" && !SmallDistrictCountries.Contains(input.CountryCode!)
        ? "state_district"
        : AliasLookup.TryGetValue(key, out var mapped) ? mapped : null;

    if (targetName != null &&
        (!input.TryGetValue(targetName, out var existing) || string.IsNullOrWhiteSpace(existing)))
    {
        input[targetName] = input[key];
    }
}
```

---

## 🟡 Moderate Findings

### M1. `Address.ToInternalAddress()` Inserts All 23 Fields Into a Default-Capacity Dictionary

- **Impact:** Default `Dictionary<string, string?>` capacity (0) resizes multiple times (`0 → 3 → 7 → 17 → 37`) on every call, and inserting all 23 properties unconditionally (even when `null`) inflates `input.Keys` for every downstream loop (`ApplyAliases`, `CleanupInput`, `Render`).
- **Locations:** `src/AddressFormatter.Core/Configuration/Address.cs`: L32–57, `src/AddressFormatter.Core/Configuration/InternalAddress.cs`: L5
- **Recommended Fix:** Add `public InternalAddress(int capacity) : base(capacity, StringComparer.Ordinal) { }` and initialize with capacity `24` — or insert only non-null properties and switch downstream `input[key]` reads to `TryGetValue` / `GetValueOrDefault`.

### M2. Duplicate `ToDictionary` Allocation & Uncached `Regex.Split` in `Renderer.Render` / `GetFirstHelper`

- **Impact:** Allocates two identical `Dictionary<string, object?>` copies of `input` per `Render` call (L85 and L101), calls uncached `Regex.Split(possibilitiesString, @"\s*\|\|\s*")` on every `{{#first}}` block, and uses static `Regex.Replace` in `PostFormatReplace` (which can thrash the default 15-entry static regex cache).
- **Location:** `src/AddressFormatter.Core/Renderer.cs`: L83–115
- **Recommended Fix:** Pass `templateInput` into `GetFirstHelper` instead of calling `input.ToDictionary(...)` a second time (or mutate/reuse one dictionary), hoist `@"\s*\|\|\s*"` to a `static readonly Regex` (or split on `"||"` and `.Trim()`), and cache `PostFormatReplace` regexes.

### M3. O(K × C) Linear `KnownComponents.All(...)` Scan and Unconditional List/LINQ Allocations in `CleanupInput`

- **Impact:** Allocates `unknownComponents` on every call even when all components are known, runs an O(K × C) linear scan with a closure per key against `string[] KnownComponents`, then allocates a second list via `.Where(...).ToList()` and an iterator via `.Select(...)`.
- **Locations:** `src/AddressFormatter.Core/AddressCleaner.cs`: L120–134, `src/AddressFormatter.Core/Configuration/Configuration.KnownComponents.cs`: L7
- **Recommended Fix:** Change `KnownComponents` to `HashSet<string>` (`StringComparer.Ordinal`), check `!string.IsNullOrWhiteSpace(val) && !KnownComponents.Contains(inputKey)` in a single pass, and allocate `unknownComponents` lazily only when an unknown component is encountered.

### M4. Linear Scans with `CurrentCultureIgnoreCase` in `GetStateCode` / `GetCountyCode`

- **Impact:** Performs culture-sensitive linear scans (`FirstOrDefault` + nested `Values.Any` with closures) over all state/county mappings on every call.
- **Location:** `src/AddressFormatter.Core/AddressCleaner.cs`: L14–62
- **Recommended Fix:** Pre-index `StateCodes` into a `Dictionary<string, Dictionary<string, string>>` (`StringComparer.OrdinalIgnoreCase`) for O(1) lookups. For `GetCountyCode` (which uses substring matching on `Names.Values`), replace LINQ with `foreach` loops and `StringComparison.OrdinalIgnoreCase` (or `InvariantCultureIgnoreCase` where Unicode case-folding is required).

### M5. Culture-Sensitive `.ToUpper()` / `.ToLower()` Calls (4 instances)

- **Impact:** Culture-aware casing is slower and can mis-case ASCII country codes under Turkish-like locales (e.g., `"ie".ToUpper()` → `"İE"`).
- **Locations:** `src/AddressFormatter.Core/AddressHelpers.cs`: L30, L34, L51; `src/AddressFormatter.Core/Renderer.cs`: L48
- **Recommended Fix:** Use `.ToUpperInvariant()` (or initialize `Templates` with `StringComparer.OrdinalIgnoreCase` to avoid allocating uppercase strings), and `string.Equals(trimmedChunk, "new york", StringComparison.OrdinalIgnoreCase)` in `Dedupe`.

### M6. Per-Call Array, LINQ, and Redundant Lookup Allocations (5 instances)

- **Impact:** Unnecessary heap allocations and duplicate lookups on every `FormatAddress` / `FormatAddressLines` call.
- **Locations:**
  - `src/AddressFormatter.Core/TemplateHelpers.cs`: L21–24 (`new[] { "road", "postcode" }.Count(...)`)
  - `src/AddressFormatter.Core/AddressHelpers.cs`: L47–54 (duplicate `Templates.TryGetValue` for the same key)
  - `src/AddressFormatter.Core/AddressHelpers.cs`: L77–82 (`Split('=')` + `ValidReplacementComponents.FirstOrDefault(...)`)
  - `src/AddressFormatter.Core/AddressFormatter.cs`: L51 (`result.Split('\n').Where(...).ToArray()`)
- **Recommended Fix:**
  - `TemplateHelpers.cs`: `if (string.IsNullOrWhiteSpace(input.Road) && string.IsNullOrWhiteSpace(input.Postcode))`
  - `AddressHelpers.cs`: Reuse `template` from L47 instead of re-querying `Templates` at L53; replace `Split('=')` + `FirstOrDefault` with `StartsWith("state=", StringComparison.Ordinal)` + slice after `'='`.
  - `AddressFormatter.cs`: Use `result.Split('\n', StringSplitOptions.RemoveEmptyEntries)` (plus a non-LINQ filter if whitespace-only lines can occur).

### M7. Non-Readonly Lazy `_stubbleVisitorRenderer` Field

- **Impact:** Prevents JIT devirtualization and has a benign thread-safety race on first concurrent access.
- **Location:** `src/AddressFormatter.Core/Renderer.cs`: L21, L104
- **Recommended Fix:** `private static readonly StubbleVisitorRenderer _stubbleVisitorRenderer = new StubbleBuilder().Build();`

---

## ℹ️ Info Findings

### I1. Unsealed Leaf Classes (0 of 10 sealed)

- **Impact:** Prevents JIT devirtualization and fast pointer-equality type checks.
- **Locations:** `AddressFormatter`, `Renderer`, `Address`, `AddressFormatterOptions`, `AliasMapping`, `CodeMapping`, `ComponentReplacements`, `ComponentReplacement`, `InternalAddress`, `Template`.
- **Recommended Fix:** Seal internal classes (`Renderer`, `InternalAddress`) immediately; seal public classes if compatible with the library's SemVer/breaking-change policy.

### I2. Stateless `AddressFormatter` Registered as `Transient` in DI

- **Impact:** Allocates a new `AddressFormatter` instance on every DI resolution despite holding zero instance state.
- **Location:** `src/AddressFormatter.DependencyInjection/ServiceCollectionExtensions.cs`: L15
- **Recommended Fix:** Change `AddTransient<IAddressFormatter, Core.AddressFormatter>()` to `AddSingleton<IAddressFormatter, Core.AddressFormatter>()`.

### I3. Unused `System.Text.Json` Dependency & Multi-Targeting Opportunity

- **Impact:** `AddressFormatter.Core.csproj` references `System.Text.Json` `10.0.16` with 0 usages in the project. Targeting only `netstandard2.1` also precludes `FrozenDictionary` (for the 6 static lookup tables in `Configuration.*.cs`), `[GeneratedRegex]`, and `Span.Split`.
- **Location:** `src/AddressFormatter.Core/AddressFormatter.Core.csproj`: L4–11
- **Recommended Fix:** Remove the unused `System.Text.Json` package reference; optionally multi-target `<TargetFrameworks>netstandard2.1;net8.0</TargetFrameworks>` to unlock `FrozenDictionary` and `[GeneratedRegex]` on modern .NET runtimes.

---

## Positive Practices Already in Place

- ✅ **Static compiled cleanup regexes** — `Renderer.CleanupReplacementsRegex` pre-compiles its 12 patterns once (`Renderer.cs`: L23–37).
- ✅ **Compile-time generated configuration** — Templates, aliases, abbreviations, and state/county codes are pre-generated as C# code rather than parsed from YAML at runtime.
- ✅ **No sync-over-async, `Substring`, `params`, or uncached `HttpClient` / `JsonSerializerOptions` anti-patterns.**

---

## Recommended Implementation Roadmap

| Phase | Items | Expected Impact | Risk |
|---|---|---|---|
| **Phase 1 — Quick Wins** | C1 (hoist/cache regexes), C2 (fix `CleanupRender`/`Dedupe`), C3 (dictionary alias lookup) | Largest latency & allocation drop (likely 5×–20× on abbreviation/replacement paths) | Low — verify with full unit test suite |
| **Phase 2 — Hot-Path Polish** | M1 (`InternalAddress` capacity/non-null), M2 (single `ToDictionary`), M3 (`HashSet` `KnownComponents`), M4–M7 | Further GC reduction & culture-bug elimination | Low |
| **Phase 3 — Structural / TFM** | I1 (seal internal classes), I2 (`AddSingleton`), I3 (remove unused `System.Text.Json`, optional `net8.0` multi-target for `FrozenDictionary` / `[GeneratedRegex]`) | Smaller dependency graph + modern .NET throughput boost | Low (note SemVer if sealing public types) |

### Verification Strategy

1. Run `dotnet test` against `src/AddressFormatter.UnitTests` before and after each phase to confirm zero behavioral regressions (especially around `CleanupRender` / `Dedupe` and `Abbreviate`).
2. Add a BenchmarkDotNet project covering:
   - Standard US/EU address formatting (`FormatAddress`)
   - Formatting with `Abbreviate = true`
   - Formatting with template `Replace` and `PostFormatReplace` rules
   - `FormatAddressLines`

---

> ⚠️ **Disclaimer:** These findings were generated by static code analysis and AI assistance. Always validate behavioral equivalence with the unit test suite and measure actual throughput/allocation gains with BenchmarkDotNet before shipping changes to production.

