<p align="center">
  <img src="https://raw.githubusercontent.com/JJH47E/AddressFormatter.NET/main/assets/icon.png" alt="AddressFormatter.NET" width="128" height="128" />
</p>

<h1 align="center">AddressFormatter.NET</h1>

<p align="center">
  <strong>The universal address formatter for .NET.</strong><br />
  One API. 250+ countries and territories. Every address in the shape its own country expects.
</p>

<p align="center">
  <a href="https://www.nuget.org/packages/AddressFormatter.Core/"><img src="https://img.shields.io/nuget/v/AddressFormatter.Core?label=AddressFormatter.Core" alt="AddressFormatter.Core on NuGet" /></a>
  <a href="https://www.nuget.org/packages/AddressFormatter.DependencyInjection/"><img src="https://img.shields.io/nuget/v/AddressFormatter.DependencyInjection?label=AddressFormatter.DependencyInjection" alt="AddressFormatter.DependencyInjection on NuGet" /></a>
  <a href="LICENSE"><img src="https://img.shields.io/badge/license-MIT-blue" alt="MIT license" /></a>
</p>

---

Every country writes its addresses differently. Germans put the house number after the street. The French put the postcode before the city. Americans abbreviate the state, and the British give the postcode its own line. Getting this right for one country is easy; getting it right for the whole world has, until now, meant leaving .NET.

**AddressFormatter.NET is the first open-source universal address formatter for .NET.** Give it the parts of an address, and it returns a correctly formatted postal address for any of more than 250 countries and territories, following that country's own conventions.

It is a native C# implementation of [OpenCage's `address-formatting`](https://github.com/OpenCageData/address-formatting) templates, the same community-maintained data behind address formatters in JavaScript, Java, Go, PHP, Perl, Ruby, Kotlin and more, and the inspiration of [fragaria/address-formatter](https://github.com/fragaria/address-formatter). Now .NET has one too.

## One call, any country

```text
United States             Germany                   France                          United Kingdom
─────────────             ───────                   ──────                          ──────────────
301 Hamilton Avenue       Unter den Linden 11       17 Rue du Faubourg Saint-Honoré 10 Downing Street
Palo Alto, CA 94303       10117 Berlin              75008 Paris                     London
United States of America  Germany                   France                          SW1A 2AA
                                                                                    United Kingdom
```

Same `Address` type, same method call. The formatter picks the right template from the country code.

## Features

- 🌍 **Worldwide coverage.** Templates for 250+ countries and territories, kept in step with the OpenCage data.
- 🧹 **Cleans up as it goes.** Removes empty lines, repeated parts and stray punctuation, tidies postcodes, and resolves state and county codes (`California` → `CA`, `Città metropolitana di Firenze` → `FI`).
- ✂️ **Optional abbreviations.** `Fifth Avenue` → `Fifth Ave`, using the abbreviation lists for each language.
- 🧩 **Every OpenCage component.** Strongly typed properties for the full component set, plus `CustomComponents` for anything else.
- 💉 **Dependency injection ready.** `services.AddAddressFormatter()` and inject `IAddressFormatter`.
- ⚡ **Fast and culture-safe.** Regexes, templates and lookups are built once and cached; output doesn't change with the current culture.
- 📦 **Broad compatibility.** `AddressFormatter.Core` targets .NET Standard 2.1; `AddressFormatter.DependencyInjection` ships for .NET 8 and .NET 10.

## Installation

| Package | Use it for |
| --- | --- |
| [AddressFormatter.Core](https://www.nuget.org/packages/AddressFormatter.Core/) | The formatter itself |
| [AddressFormatter.DependencyInjection](https://www.nuget.org/packages/AddressFormatter.DependencyInjection/) | Registering it with `Microsoft.Extensions.DependencyInjection` |

```shell
dotnet add package AddressFormatter.Core
# or, with DI integration
dotnet add package AddressFormatter.DependencyInjection
```

## Usage

### With dependency injection

```c#
using AddressFormatter.Core;
using AddressFormatter.Core.Configuration;
using AddressFormatter.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();

services.AddAddressFormatter();

using var serviceProvider = services.BuildServiceProvider();

var addressFormatter = serviceProvider.GetRequiredService<IAddressFormatter>();

Console.Write(addressFormatter.Format(new Address {
    HouseNumber = "301",
    Road = "Hamilton Avenue",
    Neighbourhood = "Crescent Park",
    City = "Palo Alto",
    Postcode = "94303",
    County = "Santa Clara County",
    State = "California",
    Country = "United States of America",
    CountryCode = "US"
}));

/*
301 Hamilton Avenue
Palo Alto, CA 94303
United States of America
*/
```

### Without dependency injection

```c#
using AddressFormatter.Core.Configuration;

Console.Write(AddressFormatter.Core.AddressFormatter.FormatAddress(new Address {
    HouseNumber = "11",
    Road = "Unter den Linden",
    City = "Berlin",
    Postcode = "10117",
    Country = "Germany",
    CountryCode = "DE"
}));

/*
Unter den Linden 11
10117 Berlin
Germany
*/
```

Use `FormatAddressLines` (or `IAddressFormatter.FormatLines`) to get a `string[]` of lines instead of a single string.

### Options

Pass an `AddressFormatterOptions` to change how an address is formatted:

```c#
var formatted = AddressFormatter.Core.AddressFormatter.FormatAddress(address, new AddressFormatterOptions
{
    Abbreviate = true,
});

/*
350 Fifth Ave
New York, NY 10118
United States of America
*/
```

| Option | Default | What it does |
| --- | --- | --- |
| `Abbreviate` | `false` | Abbreviates common words such as `Avenue` → `Ave`, using the address's language. |
| `AppendCountry` | `false` | Adds the country name when the address doesn't include one. |
| `CleanupPostcode` | `true` | Drops postcodes that are obviously invalid, such as ranges or lists. |
| `CountryCode` | `null` | Forces a country template, overriding `Address.CountryCode`. |
| `FallbackCountryCode` | `null` | The country template to use when no valid country code is given. |

### Components without a property

Every OpenCage component has a property on `Address`. For anything else, use `CustomComponents`:

```c#
var address = new Address
{
    Road = "Example Street",
    City = "Example City",
    CountryCode = "GB",
    CustomComponents = new Dictionary<string, string?> { { "restaurant", "Meat & Eat" } }
};
```

## Credits

The formatting rules come from [OpenCage's `address-formatting`](https://github.com/OpenCageData/address-formatting) project and its contributors, who have catalogued how the world writes its addresses. This library was inspired by [fragaria/address-formatter](https://github.com/fragaria/address-formatter) for JavaScript.

## License

[MIT](LICENSE)
