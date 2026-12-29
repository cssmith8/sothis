using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using Sothis.SothisCode.Cards.Vars;

namespace Sothis.SothisCode.Cards.Rare;

public class RefreshingMantra : SothisCard
{
    public RefreshingMantra() : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        (IEnumerable<DynamicVar>)
        [
            (DynamicVar) new SoulHeatVar(5M)
        ];

    protected override async Task OnPlay(MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext, CardPlay play)
    {
        RefreshingMantra card = this;
        if (!await ResolveHeatRequirement())
            return;

        CardPile exhaustPile = PileType.Exhaust.GetPile(card.Owner);
        List<CardModel> cards = exhaustPile.Cards.ToList();
        if (cards.Count > 0)
        {
            await CardPileCmd.Add(cards, PileType.Discard, clonedBy: card);
        }
        GetSoulHeat().SetSoulHeat(0);
    }

    protected override void OnUpgrade() => DynamicVars[SoulHeatVar.Key].UpgradeValueBy(-2M);
}
