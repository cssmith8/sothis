using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Sothis.SothisCode.Cards.Vars;

namespace Sothis.SothisCode.Cards.Common;

public class VoidSeek : SothisCard
{
    public VoidSeek() : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        (IEnumerable<DynamicVar>)
        [
            (DynamicVar) new DamageVar(8M, ValueProp.Move),
            (DynamicVar) new CardsVar(1)
        ];

    protected override async Task OnPlay(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        VoidSeek card = this;
        ArgumentNullException.ThrowIfNull(play.Target, "cardPlay.Target");
        await DamageCmd.Attack(card.DynamicVars.Damage.BaseValue)
            .FromCard((CardModel)card, play)
            .Targeting(play.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

        var discardPile = PileType.Discard.GetPile(card.Owner);
        int selectCount = Math.Min(card.DynamicVars.Cards.IntValue, discardPile.Cards.Count);
        if (selectCount <= 0)
            return;

        var prefs = new CardSelectorPrefs(
            new LocString("card_selection", "SOTHIS-VOID_SEEK_SELECT"),
            selectCount);
        var selected = await CardSelectCmd.FromCombatPile(
            choiceContext,
            discardPile,
            card.Owner,
            prefs);
        await CardPileCmd.Add(selected, PileType.Hand, clonedBy: card);
    }

    protected override void OnUpgrade()
    {
        this.DynamicVars.Cards.UpgradeValueBy(1M);
    }
}
