using Microsoft.Extensions.Logging;
using ModuleName.Manager;
using Sharp.Shared.Enums;
using Sharp.Shared.HookParams;
using Sharp.Shared.Objects;
using Sharp.Shared.Types;
using Sharp.Shared.Units;

namespace ModuleName.Module;

internal interface IDamageMultiplierModule
{
    float GetMultiplier(IGameClient client);
}

internal sealed class DamageMultiplierModule : IModule, IDamageMultiplierModule
{
    private readonly InterfaceBridge _bridge;
    private readonly IPlayerManager _playerManager;
    private readonly ILogger<DamageMultiplierModule> _logger;

    private readonly float[] _multiplier = new float[PlayerSlot.MaxPlayerCount]; 

    public DamageMultiplierModule(InterfaceBridge bridge,
                                  IPlayerManager playerManager,
                                  ILogger<DamageMultiplierModule> logger)
    {
        _bridge = bridge;
        _playerManager = playerManager;
        _logger = logger;
    }

    public void Load()
    {
        _bridge.HookManager.PlayerDispatchTraceAttack.InstallHookPre(OnPlayerTakeDamage);
        _playerManager.ClientJoinedEvent.Register(OnPlayerConnected);
    }

    public void Unload()
    {
        _bridge.HookManager.PlayerDispatchTraceAttack.RemoveHookPre(OnPlayerTakeDamage);
        _playerManager.ClientJoinedEvent.Unregister(OnPlayerConnected);
    }

    private void OnPlayerConnected(IGameClient client)
    {
        _multiplier[client.Slot] = 1.0f;
    }

    public float GetMultiplier(IGameClient client)
    {
        return _multiplier[client.Slot];
    }

    private HookReturnValue<long> OnPlayerTakeDamage(IPlayerDispatchTraceAttackHookParams @params, HookReturnValue<long> ret)
    {
        // skip if not done by a player
        if (!@params.IsPawn)
            return new HookReturnValue<long>();

        var attackerSlot = (byte) @params.AttackerPlayerSlot;

        @params.Damage *= _multiplier[attackerSlot];

        return new HookReturnValue<long>(EHookAction.ChangeParamReturnDefault);
    }

}
