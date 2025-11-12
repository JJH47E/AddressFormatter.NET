using AddressFormatter.Core.Configuration;

namespace AddressFormatter.Core
{
    public interface IAddressFormatter
    {
        string Format(Address input, AddressFormatterOptions? options = null);
        string[] FormatLines(Address input, AddressFormatterOptions? options = null);
    }
}