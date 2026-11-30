using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Sothis.SothisCode.Cards.Vars;
using Sothis.SothisCode.Relics;

namespace Sothis.SothisCode.Cards.Common;

public class ScorchingSands : SothisCard
{
    public ScorchingSands() : base(0, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        (IEnumerable<DynamicVar>)
        [
            (DynamicVar) new DamageVar(3M, ValueProp.Move),
            (DynamicVar) new SoulHeatVar(0M)
        ];

    protected override async Task OnPlay(MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext, CardPlay play)
    {
        ScorchingSands card = this;
        ArgumentNullException.ThrowIfNull(play.Target, "cardPlay.Target");
        int heat = await TryUseDistortion(GetSoulHeat().Amount);
        int damage = card.DynamicVars.Damage.IntValue + heat;
        await DamageCmd.Attack(damage).FromCard((CardModel) card, play).Targeting(play.Target).WithHitFx("vfx/vfx_attack_slash").Execute(choiceContext);
    }

    protected override void OnUpgrade() => this.DynamicVars.Damage.UpgradeValueBy(2M);
}