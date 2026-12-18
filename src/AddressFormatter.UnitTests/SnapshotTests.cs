using AddressFormatter.Core.Configuration;
using AwesomeAssertions;
using YamlDotNet.Core;
using YamlDotNet.Core.Events;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace AddressFormatter.UnitTests;

/// <summary>
/// Snapshot tests driven by OpenCage's own test cases in the address-formatting submodule
/// (address-formatting/testcases). Each YAML document gives an address's components and the
/// exact output every implementation of the templates is expected to produce.
///
/// - testcases/countries: one file per country or territory.
/// - testcases/other: fallback behaviour (unknown country, no country).
/// - testcases/abbreviations: run with <see cref="AddressFormatterOptions.Abbreviate"/> on.
///
/// The cases are pinned to the submodule's commit, so updating the submodule updates the snapshots.
/// </summary>
public class SnapshotTests
{
    private static readonly string TestCasesRoot = Path.Combine(AppContext.BaseDirectory, "testcases");

    private static readonly Lazy<IReadOnlyDictionary<string, SnapshotCase>> Cases = new(LoadCases);

    public static IEnumerable<object[]> CountryCases() => CaseIds("countries");

    public static IEnumerable<object[]> OtherCases() => CaseIds("other");

    public static IEnumerable<object[]> AbbreviationCases() => CaseIds("abbreviations");

    [Theory]
    [MemberData(nameof(CountryCases))]
    public void Format_CountryTestCase_MatchesExpectedOutput(string caseId) => AssertCase(caseId);

    [Theory]
    [MemberData(nameof(OtherCases))]
    public void Format_FallbackTestCase_MatchesExpectedOutput(string caseId) => AssertCase(caseId);

    [Theory]
    [MemberData(nameof(AbbreviationCases))]
    public void Format_AbbreviationTestCase_MatchesExpectedOutput(string caseId) =>
        AssertCase(caseId, new AddressFormatterOptions { Abbreviate = true });

    [Fact]
    public void TestCases_AreLoaded()
    {
        // Guards against the theories silently running nothing, e.g. if the submodule isn't checked out.
        CaseIds("countries").Count().Should().BeGreaterThan(400);
        Cases.Value.Values.Select(c => c.File).Distinct().Count().Should().BeGreaterThan(200);
    }

    private static void AssertCase(string caseId, AddressFormatterOptions? options = null)
    {
        var testCase = Cases.Value[caseId];

        var address = new Address
        {
            // Every component, typed or not, reaches the formatter through the same internal dictionary,
            // so passing them as custom components tests exactly what the typed properties would.
            CustomComponents = testCase.Components.ToDictionary(kvp => kvp.Key, kvp => (string?)kvp.Value)
        };

        var result = Core.AddressFormatter.FormatAddress(address, options);

        result.Should().Be(testCase.Expected,
            "{0} ({1}) should match OpenCage's expected output", testCase.File, testCase.Description);
    }

    private static IEnumerable<object[]> CaseIds(string folder) =>
        Cases.Value.Keys
            .Where(id => id.StartsWith(folder + "/", StringComparison.Ordinal))
            .Select(id => new object[] { id });

    private static IReadOnlyDictionary<string, SnapshotCase> LoadCases()
    {
        if (!Directory.Exists(TestCasesRoot))
        {
            throw new DirectoryNotFoundException(
                $"OpenCage test cases not found at {TestCasesRoot}. Is the address-formatting submodule checked out?");
        }

        var deserializer = new DeserializerBuilder()
            .WithNamingConvention(UnderscoredNamingConvention.Instance)
            .IgnoreUnmatchedProperties()
            .Build();

        var cases = new SortedDictionary<string, SnapshotCase>(StringComparer.Ordinal);

        foreach (var path in Directory.EnumerateFiles(TestCasesRoot, "*.yaml", SearchOption.AllDirectories))
        {
            var file = Path.GetRelativePath(TestCasesRoot, path).Replace('\\', '/');

            using var reader = new StreamReader(path);
            var parser = new Parser(reader);
            parser.Consume<StreamStart>();

            var index = 0;
            while (parser.Accept<DocumentStart>(out _))
            {
                var doc = deserializer.Deserialize<SnapshotCaseYaml>(parser);
                index++;

                if (doc?.Components == null || doc.Expected == null) continue;

                // e.g. "countries/de.yaml #3: Alt-berlin"
                var id = $"{file} #{index}: {doc.Description}";
                cases[id] = new SnapshotCase(file, doc.Description ?? $"#{index}", doc.Components, doc.Expected);
            }
        }

        return cases;
    }

    private sealed record SnapshotCase(
        string File,
        string Description,
        Dictionary<string, string> Components,
        string Expected);

    private sealed class SnapshotCaseYaml
    {
        public string? Description { get; set; }
        public Dictionary<string, string>? Components { get; set; }
        public string? Expected { get; set; }
    }
}
