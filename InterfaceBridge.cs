using System.Reflection;
using Microsoft.Extensions.Logging;
using Sharp.Shared;
using Sharp.Shared.Managers;

namespace ModuleName;

internal sealed class InterfaceBridge
{
    public string               SharpPath          { get; }
    public string               RootPath           { get; }
    public string               DllPath            { get; }
    public string               DataPath           { get; }
    public string               ConfigPath         { get; }
    public Version              Version            { get; }
    public DateTime             FileTime           { get; }
    public IEventManager        EventManager       { get; }
    public IEntityManager       EntityManager      { get; }
    public IClientManager       ClientManager      { get; }
    public IConVarManager       ConVarManager      { get; }
    public ITransmitManager     TransmitManager    { get; }
    public IHookManager         HookManager        { get; }
    public IFileManager         FileManager        { get; }
    public ISchemaManager       SchemaManager      { get; }
    public IEconItemManager     EconItemManager    { get; }
    public ISoundManager        SoundManager       { get; }
    public IModSharp            ModSharp           { get; }
    public IPhysicsQueryManager PhysicsQuery       { get; }
    public IGameData            GameData           { get; }
    public ILoggerFactory       LoggerFactory      { get; }
    public ISharpModuleManager  SharpModuleManager { get; }

    private readonly ILogger<InterfaceBridge> _logger;

    public InterfaceBridge(string dllPath, string sharpPath, Version version, ISharedSystem sharedSystem)
    {
        SharpPath          = sharpPath;
        DllPath            = dllPath;
        RootPath           = Path.GetFullPath(Path.Combine(sharpPath, ".."));
        DataPath           = Path.GetFullPath(Path.Combine(sharpPath, "data"));
        ConfigPath         = Path.GetFullPath(Path.Combine(sharpPath, "configs"));
        Version            = version;
        EventManager       = sharedSystem.GetEventManager();
        EntityManager      = sharedSystem.GetEntityManager();
        ClientManager      = sharedSystem.GetClientManager();
        ConVarManager      = sharedSystem.GetConVarManager();
        TransmitManager    = sharedSystem.GetTransmitManager();
        HookManager        = sharedSystem.GetHookManager();
        FileManager        = sharedSystem.GetFileManager();
        SchemaManager      = sharedSystem.GetSchemaManager();
        EconItemManager    = sharedSystem.GetEconItemManager();
        SoundManager       = sharedSystem.GetSoundManager();
        ModSharp           = sharedSystem.GetModSharp();
        PhysicsQuery       = sharedSystem.GetPhysicsQueryManager();
        GameData           = sharedSystem.GetModSharp().GetGameData();
        LoggerFactory      = sharedSystem.GetLoggerFactory();
        SharpModuleManager = sharedSystem.GetSharpModuleManager();
        _logger            = sharedSystem.GetLoggerFactory().CreateLogger<InterfaceBridge>();

        FileTime = GetSelfBuildTime();

        Directory.CreateDirectory(DataPath);
        Directory.CreateDirectory(ConfigPath);
    }

    private DateTime GetSelfBuildTime()
    {
        var assembly = Assembly.GetExecutingAssembly();

        try
        {
            foreach (var attr in assembly.GetCustomAttributes<AssemblyMetadataAttribute>())
            {
                if (attr.Key.Equals("BuildTime", StringComparison.OrdinalIgnoreCase) && attr.Value is not null)
                {
                    return DateTime.Parse(attr.Value);
                }
            }

            throw new TypeAccessException("Could not find BuildTime in [AssemblyMetadata]");
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Failed to get build timestamp");

            return File.GetLastWriteTime(assembly.Location);
        }
    }
}
