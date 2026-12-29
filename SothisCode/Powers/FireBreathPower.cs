using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Sothis.SothisCode.Extensions;
using Sothis.SothisCode.Relics;

namespace Sothis.SothisCode.Powers;

public class FireBreathPower : SothisPower
{
    public const int Threshold = 10;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override string CustomPackedIconPath => "fire_breath.png".PowerImagePath();
    public override string CustomBigIconPath => "fire_breath.png".BigPowerImagePath();

    public override decimal ModifyDamageAdditive(Creature? target, decimal amount, ValueProp props,
        Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
    {
        if (dealer != Owner || target?.Side == Owner.Side)
            return 0M;
        // An untargeted attack preview has no creature yet. HP loss must not gain the bonus.
        if (target == null && !props.IsPoweredAttack())
            return 0M;
        return Owner.Player?.GetRelic<SoulHeat>()?.Amount >= Threshold ? Amount : 0M;
    }
}
