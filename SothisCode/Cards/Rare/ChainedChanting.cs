using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Sothis.SothisCode.Cards.Vars;
using Sothis.SothisCode.Relics;

namespace Sothis.SothisCode.Cards.Rare;

public class ChainedChanting : SothisCard
{
    public ChainedChanting() : base(2, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
    {
    }

    public override bool isChantingCard => true;

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        [SothisKeywords.Chanting];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        (IEnumerable<DynamicVar>)
        [
            (DynamicVar) new DamageVar(1M, ValueProp.Move),
            (DynamicVar) new SoulHeatVar(0M)
        ];

    protected override async Task OnPlay(MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext, CardPlay play)
    {
        ChainedChanting card = this;
        ArgumentNullException.ThrowIfNull(play.Target, "cardPlay.Target");
        SoulHeat soulHeat = GetSoulHeat();
        int hits = await TryUseDistortion(soulHeat.Amount);
        if (hits <= 0)
            return;
        await DamageCmd.Attack(card.DynamicVars.Damage.BaseValue).WithHitCount(hits).FromCard((CardModel) card, play).Targeting(play.Target).WithHitFx("vfx/vfx_attack_slash").Execute(choiceContext);
        soulHeat.ResetSoulHeat();
    }

    protected override void OnUpgrade() => this.DynamicVars.Damage.UpgradeValueBy(2M);
}
