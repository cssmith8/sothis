using System.Linq;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Sothis.SothisCode.Extensions;
using Sothis.SothisCode.Relics;

namespace Sothis.SothisCode.Powers;

public class BloodySolsticePower : SothisPower
{
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;
    
    public override string CustomPackedIconPath => "bloody_solstice.png".PowerImagePath();
    public override string CustomBigIconPath => "bloody_solstice.png".BigPowerImagePath();

    public override decimal ModifyDamageMultiplicative(
        Creature? target,
        decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
        if (dealer != Owner && !Owner.Pets.Contains(dealer))
            return 1M;
        if (cardSource == null)
            return 1M;

        // Purification is a Skill that can deal damage; double that damage too.
        if (cardSource is Sothis.SothisCode.Cards.Purification)
            return 2M;

        if (!props.IsPoweredAttack())
            return 1M;
        return 2M;
    }

    public override decimal ModifyPowerAmountGivenMultiplicative(
        PowerModel power,
        Creature giver,
        decimal amount,
        Creature? target,
        CardModel? cardSource)
    {
        if (giver != Owner)
            return 1M;
        if (power is Relief or ReliefAlly or ReliefEnemy)
            return 2M;
        return 1M;
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side != CombatSide.Enemy)
            return;
        BloodySolsticePower bloodySolsticePower = this;
        await PowerCmd.Decrement((PowerModel) bloodySolsticePower);

        // Only resolve the death clause when Bloody Solstice has dropped to zero.
        if (bloodySolsticePower.Amount > 0)
            return;

        // The player survives only if their Soul Heat is exactly 7.
        if (GetSoulHeatAmount() == 7)
            return;

        bloodySolsticePower.Flash();
        await CreatureCmd.Kill(this.Owner);
    }

    private int GetSoulHeatAmount()
    {
        if (!this.Owner.IsPlayer || this.Owner.Player == null)
            return 0;
        foreach (RelicModel relic in this.Owner.Player.Relics)
        {
            if (relic is SoulHeat soulHeat)
                return soulHeat.Amount;
        }
        return 0;
    }
}
