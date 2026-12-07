using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using Sothis.SothisCode.Cards.Vars;
using Sothis.SothisCode.Powers;

namespace Sothis.SothisCode.Cards.Uncommon;

public class Soulburn : SothisCard
{
    public Soulburn() : base(3, CardType.Skill, CardRarity.Uncommon, Sothis.SothisCode.CustomTargetType.Anyone)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        (IEnumerable<DynamicVar>)
        [
            (DynamicVar) new ReliefVar(2M),
            (DynamicVar) new SoulHeatVar(0M)
        ];

    protected override async Task OnPlay(MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext, CardPlay play)
    {
        Soulburn card = this;
        ArgumentNullException.ThrowIfNull(play.Target, "cardPlay.Target");
        await CreatureCmd.TriggerAnim(card.Owner.Creature, "Cast", card.Owner.Character.CastAnimDelay);

        int heat = await TryUseDistortion(GetSoulHeat().Amount);
        decimal amount = card.DynamicVars._vars["Relief"].BaseValue * heat;
        if (amount <= 0)
            return;

        if (play.Target.Side == CombatSide.Enemy)
        {
            await PowerCmd.Apply<ReliefEnemy>(choiceContext, play.Target, amount, card.Owner.Creature, (CardModel) card);
        }
        else
        {
            await PowerCmd.Apply<ReliefAlly>(choiceContext, play.Target, amount, card.Owner.Creature, (CardModel) card);
        }
    }

    protected override void OnUpgrade() => this.EnergyCost.UpgradeBy(-1);
}
