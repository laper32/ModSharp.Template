using Microsoft.Extensions.DependencyInjection;
using ModuleName.Module;

namespace ModuleName.Extensions;

internal static class ModuleServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddModule<TInterface, TImplementation>()
            where TInterface : class
            where TImplementation : class, TInterface, IModule
        {
            services.AddSingleton<TImplementation>();
            services.AddSingleton<IModule>(sp => sp.GetRequiredService<TImplementation>());
            services.AddSingleton<TInterface>(sp => sp.GetRequiredService<TImplementation>());

            return services;
        }

        public IServiceCollection AddModule<TImplementation>()
            where TImplementation : class, IModule
        {
            services.AddSingleton<TImplementation>();
            services.AddSingleton<IModule>(sp => sp.GetRequiredService<TImplementation>());

            return services;
        }
    }
}
