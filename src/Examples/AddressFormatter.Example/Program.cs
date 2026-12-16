using AddressFormatter.Core.Configuration;

Console.ForegroundColor = ConsoleColor.Cyan;
Console.WriteLine("--- Address Formatter Core Demo ---");
Console.ResetColor();


var inputAddress = GetAddressInput();

Console.WriteLine("\n---------------------------------");

var formatter = new AddressFormatter.Core.AddressFormatter();

var formatted = formatter.Format(inputAddress, new AddressFormatterOptions
{
    AppendCountry = true,
});

Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("\n[SUCCESS]");
Console.WriteLine("\n" + formatted);
Console.ResetColor();

Console.WriteLine("\nPress any key to exit...");
Console.ReadKey();

static string Prompt(string promptText)
{
    Console.Write($"{promptText}: ");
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