using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Sothis.SothisCode.Powers;

public class Relief : SothisPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public static async Task Trigger(PlayerChoiceContext choiceContext, Creature target)
    {
        if (target.GetPower<ReliefAlly>() is { Amount: > 0 } ally)
        {
            ally.Flash();
            await CreatureCmd.GainBlock(target, ally.Amount, ValueProp.Unpowered, null);
            await PowerCmd.Decrement(ally);
        }
        if (target.GetPower<ReliefEnemy>() is { Amount: > 0 } enemy)
        {
            enemy.Flash();
            await CreatureCmd.Damage(choiceContext, target, enemy.Amount, ValueProp.Unpowered, target);
            await PowerCmd.Decrement(enemy);
        }
        if (target.GetPower<Relief>() is { Amount: > 0 } relief)
        {
            relief.Flash();
            await CreatureCmd.GainBlock(target, relief.Amount, ValueProp.Unpowered, null);
            await PowerCmd.Decrement(relief);
        }
    }
    
    public override async Task BeforeSideTurnEndEarly(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        Relief relief = this;
        if (side != relief.Owner.Side)
            return;
        relief.Flash();
        await CreatureCmd.GainBlock(relief.Owner, (Decimal) relief.Amount, ValueProp.Unpowered, null);
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side != CombatSide.Enemy)
            return;
        Relief relief = this;
        await PowerCmd.Decrement((PowerModel) relief);
    }
}
