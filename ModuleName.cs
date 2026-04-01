using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ModuleName.Extensions;
using ModuleName.Manager;
using ModuleName.Module;
using Sharp.Extensions.CommandManager;
using Sharp.Extensions.EntityHookManager;
using Sharp.Extensions.GameEventManager;
using Sharp.Shared;
using Sharp.Shared.Abstractions;

namespace ModuleName;

public class ModuleName : IModSharpModule
{
    private readonly InterfaceBridge     _bridge;
    private readonly ILogger<ModuleName> _logger;
    private readonly ServiceProvider     _serviceProvider;

    public ModuleName(
        ISharedSystem sharedSystem,
        string dllPath,
        string sharpPath,
        Version version,
        IConfiguration coreConfiguration,
        bool hotReload)
    {
        var bridge = new InterfaceBridge(dllPath, sharpPath, version, sharedSystem);

        var configuration = new ConfigurationBuilder()
                            .AddJsonFile(Path.Combine(dllPath, "appsettings.json"), true, false)
                            .Build();

        // Uncomment if you want to use GameData stuff.
        // sharedSystem.GetModSharp().GetGameData().Register("ModuleName.games");

        var services = new ServiceCollection();

        services.AddSingleton(bridge);
        services.AddSingleton<IConfiguration>(configuration);
        services.AddSingleton(sharedSystem.GetLoggerFactory());
        services.AddLogging(p => { p.ClearProviders(); });

        services.AddSingleton(sharedSystem);
        services.AddSingleton(sharedSystem.GetModSharp().GetGameData());
        services.AddEntityHookManager();
        services.AddGameEventManager();
        services.AddCommandManager();

        // Managers: infrastructure layer. May depend on other Managers, but NOT on Modules.
        // Modules: feature layer. May depend on Managers and other Modules.
        // Avoid circular dependencies (A needs B, B needs A).
        services.AddManager<IPlayerManager, PlayerManager>();

        services.AddModule<IDamageMultiplierModule, DamageMultiplierModule>();
        services.AddModule<MoneyModule>();

        _bridge          = bridge;
        _logger          = sharedSystem.GetLoggerFactory().CreateLogger<ModuleName>();
        _serviceProvider = services.BuildServiceProvider();
    }

    public bool Init()
    {
        _serviceProvider.LoadAllSharpExtensions();

        foreach (var manager in _serviceProvider.GetServices<IManager>())
        {
            manager.Load();
        }

        foreach (var module in _serviceProvider.GetServices<IModule>())
        {
            module.Load();
        }

        return true;
    }

    public void PostInit()
    {
        foreach (var manager in _serviceProvider.GetServices<IManager>())
        {
            SafeInvoke(manager, static m => m.PostLoad());
        }

        foreach (var module in _serviceProvider.GetServices<IModule>())
        {
            SafeInvoke(module, static m => m.PostLoad());
        }
    }

    public void Shutdown()
    {
        foreach (var module in _serviceProvider.GetServices<IModule>())
        {
            SafeInvoke(module, static m => m.Unload());
        }

        foreach (var manager in _serviceProvider.GetServices<IManager>())
        {
            SafeInvoke(manager, static m => m.Unload());
        }

        // This will unregister all commands and unhook all events registered through the extensions.
        _serviceProvider.ShutdownAllSharpExtensions();

        // Uncomment if you want to use GameData stuff.
        // _bridge.GetModSharp().GetGameData().Unregister("ModuleName.games");

        _serviceProvider.Dispose();
    }

    private void SafeInvoke<T>(T instance, Action<T> action)
    {
        try
        {
            action(instance);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "{Type} threw an exception", instance!.GetType().Name);
        }
    }

    string IModSharpModule.DisplayName => "ProjectDisplayName";
    string IModSharpModule.DisplayAuthor => "ProjectDisplayAuthor";
}
