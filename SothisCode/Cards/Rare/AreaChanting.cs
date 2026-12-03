using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Sothis.SothisCode.Cards.Rare;

public class AreaChanting : SothisCard
{
    public AreaChanting() : base(2, CardType.Attack, CardRarity.Rare, TargetType.AllEnemies)
    {
    }

    public override bool isChantingCard => true;

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        [SothisKeywords.Chanting];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        (IEnumerable<DynamicVar>)
        [
            (DynamicVar) new DamageVar(1M, ValueProp.Move)
        ];

    protected override async Task OnPlay(MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext, CardPlay play)
    {
        AreaChanting card = this;
        ArgumentNullException.ThrowIfNull(card.CombatState);
        await DamageCmd.Attack(card.DynamicVars.Damage.BaseValue).FromCard((CardModel) card, play).TargetingAllOpponents(card.CombatState).WithHitFx("vfx/vfx_attack_slash").Execute(choiceContext);
    }

    protected override void OnUpgrade() => this.DynamicVars.Damage.UpgradeValueBy(2M);
}
