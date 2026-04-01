using Microsoft.Extensions.DependencyInjection;
using ModuleName.Manager;

namespace ModuleName.Extensions;

internal static class ManagerServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddManager<TInterface, TImplementation>()
            where TInterface : class
            where TImplementation : class, TInterface, IManager
        {
            services.AddSingleton<TImplementation>();
            services.AddSingleton<IManager>(sp => sp.GetRequiredService<TImplementation>());
            services.AddSingleton<TInterface>(sp => sp.GetRequiredService<TImplementation>());

            return services;
        }

        public IServiceCollection AddManager<TImplementation>()
            where TImplementation : class, IManager
        {
            services.AddSingleton<TImplementation>();
            services.AddSingleton<IManager>(sp => sp.GetRequiredService<TImplementation>());

            return services;
        }
    }
}
