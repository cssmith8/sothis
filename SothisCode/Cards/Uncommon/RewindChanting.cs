using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Sothis.SothisCode.Cards.Uncommon;

public class RewindChanting : SothisCard
{
    public RewindChanting() : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    public override bool isChantingCard => true;

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        [SothisKeywords.Chanting, CardKeyword.Ethereal];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        (IEnumerable<DynamicVar>)
        [
            (DynamicVar) new DamageVar(3M, ValueProp.Move)
        ];

    protected override CardLocation GetResultLocationForCardPlay()
    {
        if (IsDupe || ExhaustOnNextPlay || Keywords.Contains(CardKeyword.Exhaust))
            return base.GetResultLocationForCardPlay();
        return new CardLocation(Owner, PileType.Hand, CardPilePosition.Bottom);
    }

    protected override async Task OnPlay(MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext, CardPlay play)
    {
        RewindChanting card = this;
        ArgumentNullException.ThrowIfNull(play.Target, "cardPlay.Target");
        await DamageCmd.Attack(card.DynamicVars.Damage.BaseValue).FromCard((CardModel) card, play).Targeting(play.Target).WithHitFx("vfx/vfx_attack_slash").Execute(choiceContext);
    }

    protected override void OnUpgrade() => this.DynamicVars.Damage.UpgradeValueBy(2M);
}
