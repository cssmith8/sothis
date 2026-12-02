using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using Sothis.SothisCode.Cards.Vars;

namespace Sothis.SothisCode.Cards.Common;

public class Refresh : SothisCard
{
    public Refresh() : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        (IEnumerable<DynamicVar>)
        [
            (DynamicVar) new CardsVar(1)
        ];

    protected override async Task OnPlay(MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext, CardPlay play)
    {
        Refresh card = this;
        CardPile exhaustPile = PileType.Exhaust.GetPile(card.Owner);
        int selectCount = Math.Min(card.DynamicVars.Cards.IntValue, exhaustPile.Cards.Count);
        if (selectCount <= 0)
            return;

        CardSelectorPrefs prefs = new CardSelectorPrefs(
            new LocString("card_selection", "SOTHIS-REFRESH_SELECT"),
            selectCount);
        IEnumerable<CardModel> selected = await CardSelectCmd.FromCombatPile(choiceContext, exhaustPile, card.Owner, prefs);
        await CardPileCmd.Add(selected, PileType.Hand, clonedBy: card);
    }

    protected override void OnUpgrade() => this.DynamicVars.Cards.UpgradeValueBy(1M);
}
