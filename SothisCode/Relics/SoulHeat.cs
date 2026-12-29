using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Relics;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.ValueProps;
using Sothis.SothisCode.Powers;

namespace Sothis.SothisCode.Relics;

public class SoulHeat : SothisRelic
{
    public override RelicRarity Rarity => RelicRarity.Starter;

    private const string IconRoot = MainFile.ResPath + "/images/relics";
    private static int IconLevel(int amount) => Math.Clamp(amount, 0, 10);
    internal static string IconFor(int amount) => $"{IconRoot}/soul_heat_{IconLevel(amount)}.png";

    public override string PackedIconPath => IconFor(Amount);
    protected override string PackedIconOutlinePath => $"{IconRoot}/soul_heat_{IconLevel(Amount)}_outline.png";
    protected override string BigIconPath => $"{IconRoot}/big/soul_heat_{IconLevel(Amount)}.png";

    private int _amount;
    
    public override bool ShowCounter => CombatManager.Instance.IsInProgress;
    
    public int Amount
    {
        get => this._amount;
        private set
        {
            this.AssertMutable();
            if (IconLevel(_amount) != IconLevel(value))
                RelicIconChanged(); // Invalidate the game's cached inspection image.
            _amount = value;
            InvokeDisplayAmountChanged();
        }
    }
    
    public override int DisplayAmount => Amount;

    public int SetSoulHeat(int amountToSet)
    {
        Amount = (amountToSet > 0) ? amountToSet : 0;
        return amountToSet;
    }

    public int IncreaseSoulHeat(int amountToIncrease)
    {
        int currentHeat = Amount;
        currentHeat += amountToIncrease;
        if (currentHeat <= 0) currentHeat = 0;
        Amount = currentHeat;
        return currentHeat;
    }
    
    public int DecreaseSoulHeat(int amountToDecrease)
    {
        return IncreaseSoulHeat(0 - amountToDecrease);
    }

    public void ResetSoulHeat()
    {
        int amountToReset = 0;
        foreach (PowerModel power in this.Owner.Creature.Powers)
        {
            if (power is not ConcentrationPower concentrationPower) continue;
            amountToReset += concentrationPower.Amount;
        }
        Amount = amountToReset;
    }
    
    public override Task BeforeCombatStart()
    {
        this.ResetSoulHeat();
        return Task.CompletedTask;
    }

    public override Task AfterCombatEnd(CombatRoom room)
    {
        Amount = 0;
        return Task.CompletedTask;
    }
    
    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side == CombatSide.Player) return;
        foreach (PowerModel power in this.Owner.Creature.Powers)
        {
            if (power is not InnerWarmthPower innerWarmthPower) continue;
            await PowerCmd.Decrement((PowerModel) innerWarmthPower);
            return;
        }
        this.ResetSoulHeat();
    }
    
    public override Task AfterDamageGiven(
        PlayerChoiceContext choiceContext,
        Creature? dealer,
        DamageResult result,
        ValueProp props,
        Creature target,
        CardModel? cardSource)
    {
        SoulHeat soulHeat = this;
        if (dealer == null
            || dealer.Player != soulHeat.Owner
            || !CombatManager.Instance.IsInProgress
            || result.TotalDamage <= 0
            || dealer == target)
        {
            return Task.CompletedTask;
        }
        Amount++;
        return Task.CompletedTask;
    }
    
    public override Task AfterPowerAmountChanged(
        PlayerChoiceContext choiceContext,
        PowerModel power,
        Decimal amount,
        Creature? applier,
        CardModel? cardSource)
    {
        if (applier != Owner.Creature || amount <= 0 || power is not (ReliefAlly or ReliefEnemy or Relief))
            return Task.CompletedTask;
        Amount++;
        return Task.CompletedTask;
    }
}

// The inventory's normal amount handler only updates the number, not the artwork.
[HarmonyPatch(typeof(NRelicInventoryHolder), nameof(NRelicInventoryHolder.OnDisplayAmountChanged))]
internal static class SoulHeatIconPatch
{
    private static void Postfix(NRelicInventoryHolder __instance)
    {
        var relic = __instance.Relic;
        if (relic.Model is SoulHeat heat && relic.IsNodeReady() && relic.Icon.Texture?.ResourcePath != heat.PackedIconPath)
            relic.Reload();
    }
}
