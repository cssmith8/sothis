using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using Sothis.SothisCode.Cards.Vars;
using Sothis.SothisCode.Powers;

namespace Sothis.SothisCode.Cards.Uncommon;

public class SunnyFlares : SothisCard
{
    public SunnyFlares() : base(2, CardType.Skill, CardRarity.Uncommon, TargetType.RandomEnemy)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        (IEnumerable<DynamicVar>)
        [
            (DynamicVar) new ReliefVar(1M),
            (DynamicVar) new RepeatVar(5)
        ];

    protected override async Task OnPlay(MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext, CardPlay play)
    {
        SunnyFlares card = this;
        ArgumentNullException.ThrowIfNull(card.Owner.Creature.CombatState);
        await CreatureCmd.TriggerAnim(card.Owner.Creature, "Cast", card.Owner.Character.CastAnimDelay);
        int times = card.DynamicVars.Repeat.IntValue;
        decimal relief = card.DynamicVars._vars["Relief"].BaseValue;
        for (int i = 0; i < times; i++)
        {
            Creature? target = card.Owner.RunState.Rng.CombatTargets.NextItem<Creature>(
                (IEnumerable<Creature>) card.Owner.Creature.CombatState.HittableEnemies);
            if (target == null)
                break;
            await PowerCmd.Apply<ReliefEnemy>(choiceContext, target, relief, card.Owner.Creature, (CardModel) card);
        }
    }

    protected override void OnUpgrade() => this.DynamicVars.Repeat.UpgradeValueBy(2M);
}
