using AddressFormatter.Configuration;

namespace AddressFormatter
{
    public interface IAddressFormatter
    {
        string Format(Address input, AddressFormatterOptions? options = null);
        string[] FormatLines(Address input, AddressFormatterOptions? options = null);
    }
}