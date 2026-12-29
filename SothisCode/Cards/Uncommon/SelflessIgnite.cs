using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Sothis.SothisCode.Cards.Vars;
using Sothis.SothisCode.Powers;

namespace Sothis.SothisCode.Cards.Uncommon;

public class SelflessIgnite : SothisCard
{
    public SelflessIgnite() : base(2, CardType.Skill, CardRarity.Uncommon, CustomTargetType.Anyone) { }

    protected override IEnumerable<DynamicVar> CanonicalVars => [new ReliefVar(0M), new AfflictionVar(3M)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        var self = Owner.Creature;
        await CreatureCmd.TriggerAnim(self, "Cast", Owner.Character.CastAnimDelay);
        await Relief.Trigger(choiceContext, play.Target);
        await PowerCmd.Apply<AfflictionAlly>(choiceContext, self, DynamicVars[AfflictionVar.Key].BaseValue, self, this);
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
