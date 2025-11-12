using AddressFormatter.Core;
using AddressFormatter.Core.Configuration;
using AddressFormatter.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;

Console.ForegroundColor = ConsoleColor.Cyan;
Console.WriteLine("--- Address Formatter DI Demo ---");
Console.ResetColor();

var services = new ServiceCollection();

services.AddAddressFormatter();

using var serviceProvider = services.BuildServiceProvider();

Address inputAddress = GetAddressInput();

Console.WriteLine("\n---------------------------------");
Console.ForegroundColor = ConsoleColor.Yellow;
Console.WriteLine("Attempting to resolve IAddressFormatter...");
Console.ResetColor();

try
{
    var formatter = serviceProvider.GetRequiredService<IAddressFormatter>();

    string formatted = formatter.Format(inputAddress);

    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("\n[SUCCESS] IAddressFormatter resolved and used.");
    Console.WriteLine("\n" + formatted);
    Console.ResetColor();
}
catch (InvalidOperationException ex)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"[ERROR] Failed to resolve IAddressFormatter. Check DI setup.\nDetails: {ex.Message}");
    Console.ResetColor();
}

Console.WriteLine("\nPress any key to exit...");
Console.ReadKey();

static string Prompt(string promptText)
{
    Console.Write($"\n{promptText}: ");
    return Console.ReadLine() ?? string.Empty;
}

static Address GetAddressInput()
{
    Console.ForegroundColor = ConsoleColor.Magenta;
    Console.WriteLine("\n-- Enter Address Details --");
    Console.ResetColor();

    return new Address
    {
        HouseNumber = Prompt("House Name or Number"),
        Road = Prompt("Road Name"),
        City = Prompt("City"),
        County = Prompt("State/County/Province"),
        CountryCode = Prompt("Country Code (ISOAlpha2)"),
        Postcode = Prompt("Postcode")
    };
}