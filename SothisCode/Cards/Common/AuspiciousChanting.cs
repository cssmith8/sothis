using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Sothis.SothisCode.Cards.Common;

public class AuspiciousChanting : SothisCard
{
    public AuspiciousChanting() : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    public override bool isChantingCard => true;

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        [SothisKeywords.Chanting, CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        (IEnumerable<DynamicVar>)
        [
            (DynamicVar) new BlockVar(3M, ValueProp.Move),
            (DynamicVar) new CardsVar(3)
        ];

    protected override async Task OnPlay(MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext, CardPlay play)
    {
        AuspiciousChanting card = this;
        await CreatureCmd.GainBlock(card.Owner.Creature, card.DynamicVars.Block, play);
        await CardPileCmd.Draw(choiceContext, card.DynamicVars.Cards.BaseValue, card.Owner);
    }

    protected override void OnUpgrade() => this.DynamicVars.Block.UpgradeValueBy(2M);
}
