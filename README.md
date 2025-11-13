# AddressFormatter.NET

A reimplementation of [fragaria/address-formatter](https://github.com/fragaria/address-formatter) for dotnet!

## Installation

AddressFormatter is available on Nuget.

- AddressFormatter.Core
    - https://www.nuget.org/packages/AddressFormatter.Core/
- AddressFormatter.DependencyInjection
    - https://www.nuget.org/packages/AddressFormatter.DependencyInjection/

## Usage

### AddressFormatter.DependencyInjection

```c#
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

### AddressFormatter.Core

```c#
Console.Write(AddressFormatter.Format(new Address {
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
