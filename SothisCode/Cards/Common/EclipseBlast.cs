using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Sothis.SothisCode.Cards.Vars;

namespace Sothis.SothisCode.Cards.Common;

public class EclipseBlast : SothisCard
{
    private const decimal SelfDamage = 4M;

    public EclipseBlast() : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        (IEnumerable<DynamicVar>)
        [
            (DynamicVar) new DamageVar(8M, ValueProp.Move),
            (DynamicVar) new SoulHeatVar(0M)
        ];

    protected override bool MeetsHeatRequirement(int heat) => heat % 2 != 0;

    protected override async Task OnPlay(MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext, CardPlay play)
    {
        EclipseBlast card = this;
        if (await ResolveHeatRequirement())
        {
            ArgumentNullException.ThrowIfNull(play.Target, "cardPlay.Target");
            await DamageCmd.Attack(card.DynamicVars.Damage.BaseValue).FromCard((CardModel) card, play).Targeting(play.Target).WithHitFx("vfx/vfx_attack_slash").Execute(choiceContext);
        }
        else
        {
            await CreatureCmd.Damage(choiceContext, card.Owner.Creature, SelfDamage, new ValueProp(), (CardModel) card, null);
        }
    }

    public override bool HasTurnEndInHandEffect => true;

    protected override async Task OnTurnEndInHand(PlayerChoiceContext choiceContext)
    {
        EclipseBlast cardSource = this;
        await CreatureCmd.Damage(choiceContext, cardSource.Owner.Creature, SelfDamage, new ValueProp(), (CardModel) cardSource, null);
    }

    protected override void OnUpgrade() => this.DynamicVars.Damage.UpgradeValueBy(3M);
}
