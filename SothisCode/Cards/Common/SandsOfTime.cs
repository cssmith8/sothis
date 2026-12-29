using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Sothis.SothisCode.Cards.Vars;

namespace Sothis.SothisCode.Cards.Common;

public class SandsOfTime : SothisCard
{
    public SandsOfTime() : base(0, CardType.Skill, CardRarity.Common, TargetType.Self) { }

    protected override IEnumerable<DynamicVar> CanonicalVars => [new SandsOfTimeVar(8M)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);
        await GainSandsOfTime(choiceContext, DynamicVars[SandsOfTimeVar.Key].IntValue);
    }

    protected override void OnUpgrade() => DynamicVars[SandsOfTimeVar.Key].UpgradeValueBy(4M);
}
