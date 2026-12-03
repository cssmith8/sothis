using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Sothis.SothisCode.Cards;

namespace Sothis.SothisCode.Powers;

public class Chanting : SothisPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override decimal ModifyDamageAdditive(
        Creature? target,
        decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
        if (dealer != Owner)
            return 0M;
        if (!props.IsPoweredAttack())
            return 0M;
        if (cardSource is not SothisCard { isChantingCard: true })
            return 0M;
        return Amount;
    }

    public override decimal ModifyBlockAdditive(
        Creature target,
        decimal block,
        ValueProp props,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
        if (cardSource is not SothisCard { isChantingCard: true })
            return 0M;
        if (cardSource.Owner.Creature != Owner)
            return 0M;
        if (!props.IsPoweredCardOrMonsterMoveBlock())
            return 0M;
        return Amount;
    }

    public override Task AfterDamageGiven(
        PlayerChoiceContext choiceContext,
        Creature? dealer,
        DamageResult result,
        ValueProp props,
        Creature target,
        CardModel? cardSource)
    {
        Chanting chanting = this;
        if (dealer == null
            || dealer != chanting.Owner
            || !CombatManager.Instance.IsInProgress
            || result.TotalDamage <= 0 
            || cardSource == null
            || cardSource is SothisCard { isChantingCard: true }
            )
        {
            return Task.CompletedTask;
        }
        PowerCmd.Remove(chanting);
        return Task.CompletedTask;
    }
}
