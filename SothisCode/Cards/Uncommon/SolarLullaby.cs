using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Sothis.SothisCode.Cards.Vars;
using Sothis.SothisCode.Powers;

namespace Sothis.SothisCode.Cards.Uncommon;

public class SolarLullaby : SothisCard
{
    public SolarLullaby() : base(2, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }
    
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        (IEnumerable<DynamicVar>)
        [
            (DynamicVar) new ReliefVar(0M)
        ];

    protected override async Task OnPlay(MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext, CardPlay play)
    {
        SolarLullaby card = this;
        await CreatureCmd.TriggerAnim(card.Owner.Creature, "Cast", card.Owner.Character.CastAnimDelay);

        ICombatState combatState = card.Owner.Creature.CombatState!;
        foreach (Creature creature in combatState.Creatures)
        {
            // ReliefAlly: grant block equal to its stacks, then consume all of it.
            ReliefAlly? reliefAlly = creature.GetPower<ReliefAlly>();
            if (reliefAlly != null && reliefAlly.Amount > 0)
            {
                reliefAlly.Flash();
                await CreatureCmd.GainBlock(creature, reliefAlly.Amount, ValueProp.Unpowered, null);
                await PowerCmd.Decrement((PowerModel) reliefAlly);
            }

            // ReliefEnemy: deal damage equal to its stacks, then consume all of it.
            ReliefEnemy? reliefEnemy = creature.GetPower<ReliefEnemy>();
            if (reliefEnemy != null && reliefEnemy.Amount > 0)
            {
                reliefEnemy.Flash();
                await CreatureCmd.Damage(choiceContext, creature, reliefEnemy.Amount, ValueProp.Unpowered, creature, null, null);
                await PowerCmd.Decrement((PowerModel) reliefEnemy);
            }

            // Base Relief (if ever applied): grant block, then consume.
            Relief? relief = creature.GetPower<Relief>();
            if (relief != null && relief.Amount > 0)
            {
                relief.Flash();
                await CreatureCmd.GainBlock(creature, relief.Amount, ValueProp.Unpowered, null);
                await PowerCmd.Decrement((PowerModel) relief);
            }
        }
    }

    protected override void OnUpgrade() => this.EnergyCost.UpgradeBy(-1);
}