using AddressFormatter.Core;
using Microsoft.Extensions.DependencyInjection;

namespace AddressFormatter.DependencyInjection
{
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Registers the AddressFormatter and other core services with the DI container.
        /// </summary>
        /// <param name="services">The IServiceCollection to add the services to.</param>
        /// <returns>The updated IServiceCollection.</returns>
        public static IServiceCollection AddAddressFormatter(this IServiceCollection services)
        {
            services.AddSingleton<IAddressFormatter, Core.AddressFormatter>();

            return services;
        }
    }
}