using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using Sothis.SothisCode.Cards.Vars;
using Sothis.SothisCode.Powers;

namespace Sothis.SothisCode.Cards.Common;

public class Relief : SothisCard
{
    public Relief() : base(2, CardType.Skill, CardRarity.Common, Sothis.SothisCode.CustomTargetType.Anyone)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        (IEnumerable<DynamicVar>)
        [
            (DynamicVar) new ReliefVar(6M)
        ];

    protected override async Task OnPlay(MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext, CardPlay play)
    {
        Relief card = this;
        ArgumentNullException.ThrowIfNull(play.Target, "cardPlay.Target");
        await CreatureCmd.TriggerAnim(card.Owner.Creature, "Cast", card.Owner.Character.CastAnimDelay);
        if (play.Target.Side == CombatSide.Enemy)
        {
            await PowerCmd.Apply<ReliefEnemy>(choiceContext, play.Target, card.DynamicVars._vars["Relief"].BaseValue, card.Owner.Creature, (CardModel) card);
        }
        else
        {
            await PowerCmd.Apply<ReliefAlly>(choiceContext, play.Target, card.DynamicVars._vars["Relief"].BaseValue, card.Owner.Creature, (CardModel) card);
        }
    }

    protected override void OnUpgrade() => this.DynamicVars._vars["Relief"].UpgradeValueBy(2M);
}
