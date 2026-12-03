using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using Sothis.SothisCode.Cards.Common;

namespace Sothis.SothisCode.Cards.Rare;

public class ForgeChanting : SothisCard
{
    public ForgeChanting() : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        (IEnumerable<IHoverTip>)
        [
            (IHoverTip) HoverTipFactory.FromCard<EnemyChanting>()
        ];

    protected override async Task OnPlay(MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext, CardPlay play)
    {
        ForgeChanting card = this;
        CardSelectorPrefs prefs = new CardSelectorPrefs(
            new LocString("card_selection", "SOTHIS-FORGE_CHANTING_SELECT"),
            1);
        IEnumerable<CardModel> selected = await CardSelectCmd.FromHand(choiceContext, card.Owner, prefs, null, (AbstractModel) card);
        foreach (CardModel original in selected.ToList())
        {
            await CardCmd.TransformTo<EnemyChanting>(original);
        }
    }

    protected override void OnUpgrade() => this.EnergyCost.UpgradeBy(-1);
}
