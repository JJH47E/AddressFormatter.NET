using AddressFormatter.Configuration;

namespace AddressFormatter
{
    public class AddressFormatter
    {
        /// <summary>
        /// Returns the country code for the given address, if none can be found the fallback is returned
        /// </summary>
        /// <param name="input">The input address</param>
        /// <param name="fallbackCountryCode">Optional country code to return if none can be resolved</param>
        /// <returns></returns>
        public string DetermineCountryCode(Address input, string? fallbackCountryCode)
        {
            
        }
    }
}