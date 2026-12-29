using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Sothis.SothisCode.Cards.Vars;

namespace Sothis.SothisCode.Cards.Common;

public class BehenianHowl : SothisCard
{
    public BehenianHowl() : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        (IEnumerable<DynamicVar>)
        [
            (DynamicVar) new DynamicVar("Stacks", 2M),
            (DynamicVar) new SoulHeatVar(0M)
        ];

    protected override async Task OnPlay(MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext, CardPlay play)
    {
        int amount = GetSoulHeat().Amount * DynamicVars["Stacks"].IntValue;
        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);
        await GainSandsOfTime(choiceContext, amount);
    }

    protected override void OnUpgrade() => this.DynamicVars._vars["Stacks"].UpgradeValueBy(1M);
}
