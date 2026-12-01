using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Sothis.SothisCode.Cards.Vars;

namespace Sothis.SothisCode.Cards.Common;

public class AstralCalling : SothisCard
{
    public AstralCalling() : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        (IEnumerable<DynamicVar>)
        [
            (DynamicVar) new BlockVar(6M, ValueProp.Move),
            (DynamicVar) new CardsVar(1)
        ];

    protected override async Task OnPlay(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        AstralCalling card = this;
        await CreatureCmd.GainBlock(card.Owner.Creature, card.DynamicVars.Block, play);

        var drawPile = PileType.Draw.GetPile(card.Owner);
        int selectCount = Math.Min(card.DynamicVars.Cards.IntValue, drawPile.Cards.Count);
        if (selectCount <= 0)
            return;

        var prefs = new CardSelectorPrefs(
            new LocString("card_selection", "SOTHIS-ASTRAL_CALLING_SELECT"),
            selectCount);
        var selected = await CardSelectCmd.FromCombatPile(
            choiceContext,
            drawPile,
            card.Owner,
            prefs);
        await CardPileCmd.Add(selected, PileType.Hand, clonedBy: card);
    }

    protected override void OnUpgrade() => this.DynamicVars.Cards.UpgradeValueBy(1M);
}
