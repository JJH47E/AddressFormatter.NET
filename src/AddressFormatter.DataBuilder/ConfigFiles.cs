using AddressFormatter.DataBuilder.Models;

namespace AddressFormatter.DataBuilder;

/// <summary>
/// Resolves paths relative to the repository root, reading source YAML from the
/// <c>address-formatting</c> submodule and writing generated code into <c>AddressFormatter.Core</c>.
/// </summary>
internal static class ConfigFiles
{
    private const string SolutionFileName = "AddressFormatter.slnx";

    private static readonly string RepositoryRoot = FindRepositoryRoot();
    private static readonly string SourceDirectory = Path.Combine(RepositoryRoot, "address-formatting", "conf");
    private static readonly string OutputDirectory = Path.Combine(RepositoryRoot, "src", "AddressFormatter.Core", "Configuration");

    public static string Read(params ReadOnlySpan<string> pathParts)
    {
        var filePath = Path.Combine([SourceDirectory, .. pathParts]);
        Console.WriteLine($"Reading {filePath}");
        return File.ReadAllText(filePath);
    }

    public static YamlFile[] ReadAll(string directoryName) =>
    [
        .. Directory.GetFiles(Path.Combine(SourceDirectory, directoryName), "*.yaml")
            .Select(path => new YamlFile(Path.GetFileName(path), Read(directoryName, Path.GetFileName(path))))
    ];

    public static void Write(string fileName, string content)
    {
        var filePath = Path.Combine(OutputDirectory, fileName);
        Console.WriteLine($"Writing {filePath}");
        File.WriteAllText(filePath, content);
    }

    private static string FindRepositoryRoot()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            if (File.Exists(Path.Combine(directory.FullName, SolutionFileName)))
            {
                return directory.FullName;
            }
        }

        throw new InvalidOperationException(
            $"Could not locate the repository root ({SolutionFileName}) above {AppContext.BaseDirectory}.");
    }
}
