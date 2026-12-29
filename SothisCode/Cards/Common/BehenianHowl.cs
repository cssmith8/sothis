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
            (DynamicVar) new SandsOfTimeVar(2M),
            (DynamicVar) new SoulHeatVar(0M)
        ];

    protected override async Task OnPlay(MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext, CardPlay play)
    {
        int heat = await TryUseDistortion(GetSoulHeat().Amount);
        int amount = heat * DynamicVars[SandsOfTimeVar.Key].IntValue;
        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);
        await GainSandsOfTime(choiceContext, amount);
    }

    protected override void OnUpgrade() => DynamicVars[SandsOfTimeVar.Key].UpgradeValueBy(1M);
}
