using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Sothis.SothisCode.Cards.Vars;

namespace Sothis.SothisCode.Cards.Uncommon;

public class SpiritualBurst : SothisCard
{
    public SpiritualBurst() : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AllEnemies) { }

    public override bool GainsBlock => true;
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new SoulHeatVar(5M),
        new BlockVar(6M, ValueProp.Move),
        new DamageVar(6M, ValueProp.Move),
        new HpLossVar(2M)
    ];

    private int Threshold => DynamicVars[SoulHeatVar.Key].IntValue;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        int heat = await TryUseDistortion(GetSoulHeat().Amount);
        if (heat < Threshold)
        {
            await CreatureCmd.Damage(choiceContext, Owner.Creature, DynamicVars.HpLoss.BaseValue,
                ValueProp.Unblockable | ValueProp.Unpowered | ValueProp.Move, this, play);
            return;
        }

        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, play)
            .TargetingAllOpponents(CombatState!)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
    }

    public override async Task AfterAutoPostPlayPhaseEntered(PlayerChoiceContext choiceContext, Player player)
    {
        if (player == Owner && Pile?.Type == PileType.Hand && GetSoulHeat().Amount < Threshold)
            await CardCmd.AutoPlay(choiceContext, this, null);
    }

    protected override void OnUpgrade() => DynamicVars[SoulHeatVar.Key].UpgradeValueBy(-2M);
}
