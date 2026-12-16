using System.Reflection;

namespace AddressFormatter.DataBuilder;

public static class FileLoader
{
    public static string LoadConfigurationYaml(params string[] pathParts)
    {
        var assemblyPath = Assembly.GetExecutingAssembly().Location;
        var assemblyDirectory = Path.GetDirectoryName(assemblyPath);

        if (string.IsNullOrWhiteSpace(assemblyDirectory))
        {
            throw new InvalidOperationException("Cannot determine the directory of the executing assembly.");
        }

        var parentDirectory = Path.GetFullPath(Path.Combine(assemblyDirectory, "..", "..", "..", "..", "..", "address-formatting", "conf"));

        var filePath = parentDirectory;
        
        foreach (var path in pathParts)
        {
            filePath = Path.Combine(filePath, path);
        }
        
        Console.WriteLine($"Attempting to load file from: {filePath}");

        var yamlContent = File.ReadAllText(filePath);
        
        return yamlContent;
    }

    public static void SaveConfigurationFile(string fileContent, string fileName)
    {
        var assemblyPath = Assembly.GetExecutingAssembly().Location;
        var assemblyDirectory = Path.GetDirectoryName(assemblyPath);

        if (string.IsNullOrWhiteSpace(assemblyDirectory))
        {
            throw new InvalidOperationException("Cannot determine the directory of the executing assembly.");
        }

        var destinationDirectory = Path.GetFullPath(Path.Combine(assemblyDirectory, "..", "..", "..", "..", "AddressFormatter.Core", "Configuration"));

        var filePath = Path.Combine(destinationDirectory, fileName);
        
        Console.WriteLine($"Attempting to save file to: {filePath}");

        File.WriteAllText(filePath, fileContent);
    }
    
    public static YamlFileData[] LoadManyConfigurationYaml(string directoryName)
    {
        var fileData = new List<YamlFileData>();
        
        var assemblyPath = Assembly.GetExecutingAssembly().Location;
        var assemblyDirectory = Path.GetDirectoryName(assemblyPath);
        
        if (string.IsNullOrWhiteSpace(assemblyDirectory))
        {
            throw new InvalidOperationException("Cannot determine the directory of the executing assembly.");
        }
        
        var directoryToSearch = Path.GetFullPath(Path.Combine(assemblyDirectory, "..", "..", "..", "..", "..", "address-formatting", "conf", directoryName));
        var filePaths = Directory.GetFiles(directoryToSearch, "*.yaml");

        foreach (var filePath in filePaths)
        {
            var pathParts = filePath.Split('/');
            var fileName = pathParts.Last();
            
            fileData.Add(new YamlFileData
            {
                FileName = fileName,
                FileContent = LoadConfigurationYaml("abbreviations", fileName)
            });
        }

        return fileData.ToArray();
    }
}