using Microsoft.Extensions.Logging;
using Sharp.Shared.Enums;
using Sharp.Shared.HookParams;
using Sharp.Shared.Objects;

namespace ModuleName.Module;

internal sealed class MoneyModule : IModule
{
    private readonly InterfaceBridge         _bridge;
    private readonly IDamageMultiplierModule _damageMultiplier;
    private readonly ILogger<MoneyModule>    _logger;

    private readonly IConVar _maxMoney;

    public MoneyModule(InterfaceBridge         bridge,
                       IDamageMultiplierModule damageMultiplier,
                       ILogger<MoneyModule>    logger)
    {
        _bridge           = bridge;
        _damageMultiplier = damageMultiplier;
        _logger           = logger;

        _maxMoney = bridge.ConVarManager.FindConVar("mp_maxmoney")
                    ?? throw new InvalidOperationException("Failed to find cvar mp_maxmoney");
    }

    public void Load()
    {
        _bridge.HookManager.PlayerSpawnPost.InstallForward(OnPlayerSpawned);
    }

    public void Unload()
    {
        _bridge.HookManager.PlayerSpawnPost.RemoveForward(OnPlayerSpawned);
    }

    private void OnPlayerSpawned(IPlayerSpawnForwardParams @params)
    {
        var controller = @params.Controller;

        if (controller.GetInGameMoneyService() is not { } moneyService)
            return;

        // it will call StateChange automatically
        moneyService.Account = _maxMoney.GetInt32();

        // if you need to set/get schema fields that aren't listed in the interface
        var moneyEarned = moneyService.GetNetVar<int>("m_iMoneyEarnedForNextRound");

        // this will also call StateChange automatically
        moneyService.SetNetVar("m_iMoneyEarnedForNextRound", moneyEarned * 2);

        controller.Print(HudPrintChannel.Chat,
                         $"Your damage multiplier factor is {_damageMultiplier.GetMultiplier(@params.Client)}");
    }
}
