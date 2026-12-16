namespace AddressFormatter.DataBuilder.Models;

internal sealed record YamlFile(string Name, string Content);

internal sealed record AliasMapping(string Alias, string Name);

internal sealed record ComponentReplacements(string Component, ComponentReplacement[] Replacements);

internal sealed record ComponentReplacement(string Src, string Dest);

internal sealed record CodeMapping(string Key, string? Name, Dictionary<string, string>? Names);

internal sealed record Template
{
    public string? AddressTemplate { get; init; }
    public string? FallbackTemplate { get; init; }
    public string[][]? Replace { get; init; }
    public string[][]? PostFormatReplace { get; init; }
    public string? UseCountry { get; init; }
    public string? ChangeCountry { get; init; }
    public string? AddComponent { get; init; }
}
