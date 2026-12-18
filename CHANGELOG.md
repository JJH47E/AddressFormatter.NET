# Changelog

All notable changes to this project are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [2.0.2] - 2026-12-18

No changes to the published packages' behaviour or public API.

### Added

- Package icon for `AddressFormatter.Core` and `AddressFormatter.DependencyInjection`.
- Snapshot tests that run all of OpenCage's `address-formatting` test cases (468 country cases
  across 250 countries and territories, plus fallback and abbreviation cases) and check the output
  matches exactly.

### Changed

- New NuGet package descriptions and tags.
- Rewrote the README, which is also shown on NuGet. Fixed its example without dependency injection,
  which called an `AddressFormatter.Format` method that doesn't exist; it now uses
  `AddressFormatter.Core.AddressFormatter.FormatAddress`.

## [2.0.1] - 2026-12-16

No changes to the published packages' behaviour or public API.

### Changed

- Internal: tidied and modernised the `AddressFormatter.DataBuilder` code generator. The generated
  configuration data is unchanged.

## [2.0.0] - 2026-12-16

Applies to both `AddressFormatter.Core` and `AddressFormatter.DependencyInjection`.

### ⚠️ Breaking changes

- **`Address.Restaurant` has been removed.** Pass it, and any other component without a
  dedicated property, through the new `Address.CustomComponents` dictionary instead:

  ```csharp
  // 1.x
  var address = new Address { Restaurant = "Meat & Eat", /* ... */ };

  // 2.0
  var address = new Address
  {
      /* ... */
      CustomComponents = new Dictionary<string, string?> { { "restaurant", "Meat & Eat" } }
  };
  ```

- **Formatted output can differ from 1.x** for the same input. This comes from the bug fixes below
  and from updated OpenCage address-formatting data. Re-check any stored or snapshot-tested output.

### Added

- `Address.CustomComponents`: pass any OpenCage component name (snake_case key) that has no
  dedicated property. Unknown components are still collected into the attention line, as before.
- New `Address` properties covering the full set of OpenCage component names and aliases, including
  `House`, `Place`, `Hamlet`, `PostalCity`, `Municipality`, `Region`, `Island`, `Archipelago`,
  `Continent`, `Building`, `Footway`, `Street`, `Path`, `Pedestrian`, `Square`, `Suburb`,
  `Borough`, `Quarter`, `Ward`, `Town`, `Township`, `Province`, `Territory`, `PostalCode`,
  `Department` and others.
- `AddressFormatter.DependencyInjection` now ships a `net10.0` build alongside `net8.0`.

### Changed

- `AddAddressFormatter()` registers `IAddressFormatter` as a **singleton** instead of transient.
  The formatter holds no state, so this is safe to inject anywhere and avoids an allocation per
  resolution.
- The template engine moved from Nustache to Stubble (`Stubble.Core`).
- Removed the unused `System.Text.Json` dependency from `AddressFormatter.Core`.
- Updated the bundled OpenCage `address-formatting` templates and data.
- Performance work across the formatting pipeline:
  - Regexes are compiled once and cached instead of being rebuilt on every call.
  - Alias, state-code and known-component lookups use dictionaries and hash sets instead of linear scans.
  - Template replacement rules are parsed once per template.
  - The rendered-template cache is large enough to hold every bundled template (Stubble's default was 15 entries).
  - Far fewer LINQ and intermediate-collection allocations.

### Fixed

- **`AddressFormatterOptions.Abbreviate` had no effect.** The abbreviation pattern was ported
  incorrectly and never matched. Abbreviations are now applied, e.g. `Fifth Avenue` → `Fifth Ave`.
- **Repeated comma-separated parts within a line were not removed**, e.g. `Limón, Limón, Barrio Hospital`
  is now `Limón, Barrio Hospital`. "New York, New York" is still kept as-is.
- **County codes were not found when the county name contained extra words**, e.g.
  `Città metropolitana di Firenze` now resolves to `FI`.
- Country codes are upper-cased using the invariant culture, so formatting no longer breaks under
  Turkish and similar locales (`"ie"` → `"IE"`, not `"İE"`).
- State and county code lookups no longer depend on the current culture (ordinal, case-insensitive matching).

## [1.0.0] - 2025-11-13

- Initial release.

[2.0.2]: https://github.com/JJH47E/AddressFormatter.NET/compare/v2.0.1...v2.0.2
[2.0.1]: https://github.com/JJH47E/AddressFormatter.NET/compare/v2.0.0...v2.0.1
[2.0.0]: https://github.com/JJH47E/AddressFormatter.NET/compare/v1.0.0...v2.0.0
[1.0.0]: https://github.com/JJH47E/AddressFormatter.NET/releases/tag/v1.0.0
