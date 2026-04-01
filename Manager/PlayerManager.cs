using Microsoft.Extensions.Logging;
using ModuleName.Extensions;
using Sharp.Extensions.CommandManager;
using Sharp.Extensions.GameEventManager;
using Sharp.Shared.Enums;
using Sharp.Shared.Listeners;
using Sharp.Shared.Objects;
using Sharp.Shared.Types;

namespace ModuleName.Manager;

internal interface IPlayerManager
{
    IReadOnlySafeEvent<Action<IGameClient>>                             ClientJoinedEvent       { get; }
    IReadOnlySafeEvent<Action<IGameClient, NetworkDisconnectionReason>> ClientDisconnectedEvent { get; }
}

internal sealed class PlayerManager : IManager, IPlayerManager, IClientListener
{
    private readonly InterfaceBridge        _bridge;
    private readonly ICommandManager        _commandManager;
    private readonly IGameEventManager      _gameEventManager;
    private readonly ILogger<PlayerManager> _logger;

    private readonly SafeEvent<Action<IGameClient>>                             _clientJoinedEvent;
    private readonly SafeEvent<Action<IGameClient, NetworkDisconnectionReason>> _clientDisconnectedEvent;

    public IReadOnlySafeEvent<Action<IGameClient>>                             ClientJoinedEvent       => _clientJoinedEvent;
    public IReadOnlySafeEvent<Action<IGameClient, NetworkDisconnectionReason>> ClientDisconnectedEvent => _clientDisconnectedEvent;

    public PlayerManager(InterfaceBridge        bridge,
                         ICommandManager        commandManager,
                         IGameEventManager      gameEventManager,
                         ILogger<PlayerManager> logger)
    {
        _bridge           = bridge;
        _commandManager   = commandManager;
        _gameEventManager = gameEventManager;
        _logger           = logger;

        _clientJoinedEvent       = new SafeEvent<Action<IGameClient>>(logger);
        _clientDisconnectedEvent = new SafeEvent<Action<IGameClient, NetworkDisconnectionReason>>(logger);
    }

    public void Load()
    {
        _bridge.ClientManager.InstallClientListener(this);

        _gameEventManager.HookEvent("player_connect", OnPlayerConnect);
        _gameEventManager.HookEvent("player_connect_full", OnPlayerConnect);

        _commandManager.RegisterClientCommand("hello", OnCommandHello);
    }

    private void OnCommandHello(IGameClient client, StringCommand command)
    {
        client.Print(HudPrintChannel.Chat, $"Hello {client.Name}");
    }

    public void Unload()
    {
        // Commands and event hooks are automatically unregistered by ShutdownAllSharpExtensions.
        // Only manual registrations (e.g., client listeners) need explicit cleanup here.
        _bridge.ClientManager.RemoveClientListener(this);
    }

    public void OnClientPutInServer(IGameClient client)
    {
        _logger.LogInformation("Client {name} is in the game now.", client.Name);
        _clientJoinedEvent.ForEachSafe(h => h(client));
    }

    public void OnClientDisconnected(IGameClient client, NetworkDisconnectionReason reason)
    {
        _logger.LogInformation("Client {name} is disconnected: {reason}", client.Name, reason);
        _clientDisconnectedEvent.ForEachSafe(h => h(client, reason));
    }

    // block so we dont broadcast to clients
    private static HookReturnValue<bool> OnPlayerConnect(IGameEvent e, ref bool serverOnly)
        => new (EHookAction.SkipCallReturnOverride);

    public int ListenerVersion  => IClientListener.ApiVersion;
    public int ListenerPriority => 0;
}
