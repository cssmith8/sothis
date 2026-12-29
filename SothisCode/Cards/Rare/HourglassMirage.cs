using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using Sothis.SothisCode.Cards.Vars;

namespace Sothis.SothisCode.Cards.Rare;

public class HourglassMirage : SothisCard
{
    public HourglassMirage() : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self) { }

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new SoulHeatVar(10M)];
    protected override bool ShouldGlowGoldInternal =>
        GetSoulHeat().Amount >= DynamicVars[SoulHeatVar.Key].IntValue || PlayerHasDistortion();

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        var heat = GetSoulHeat();
        if (await TryUseDistortion(heat.Amount) < DynamicVars[SoulHeatVar.Key].IntValue)
            return;

        await PowerCmd.Apply<ExtraTurnPower>(choiceContext, Owner.Creature, 1M, Owner.Creature, this);
        heat.ResetSoulHeat();
        PlayerCmd.EndTurn(Owner, canBackOut: false);
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
