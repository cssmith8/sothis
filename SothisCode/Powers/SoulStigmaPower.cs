using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Sothis.SothisCode.Extensions;

namespace Sothis.SothisCode.Powers;

public class SoulStigmaPower : SothisPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override string CustomPackedIconPath => "soul_stigma.png".PowerImagePath();
    public override string CustomBigIconPath => "soul_stigma.png".BigPowerImagePath();

    public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power,
        decimal amount, Creature? applier, CardModel? cardSource)
    {
        if (applier != Owner || amount <= 0 || power is not (Affliction or AfflictionAlly or AfflictionEnemy))
            return;
        if (Owner.Player == null || Owner.CombatState?.HittableEnemies is not { Count: > 0 } enemies)
            return;

        var target = Owner.Player.RunState.Rng.CombatTargets.NextItem(enemies);
        if (target == null)
            return;

        Flash();
        VfxCmd.PlayOnCreatureCenter(target, "vfx/vfx_attack_blunt");
        await CreatureCmd.Damage(choiceContext, target, Amount, ValueProp.Unpowered, Owner);
    }
}
