using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Sothis.SothisCode.Cards.Vars;
using Sothis.SothisCode.Powers;

namespace Sothis.SothisCode.Cards.Uncommon;

public class FireBreath : SothisCard
{
    public FireBreath() : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self) { }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new SoulHeatVar(FireBreathPower.Threshold), new PowerVar<FireBreathPower>(2M)];

    // Heat gates the ongoing power, not the effect of playing this card.
    protected override bool ShouldGlowGoldInternal => false;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        var self = Owner.Creature;
        await CreatureCmd.TriggerAnim(self, "PowerUp", Owner.Character.PowerUpAnimDelay);
        await PowerCmd.Apply<FireBreathPower>(choiceContext, self, DynamicVars[nameof(FireBreathPower)].BaseValue, self, this);
    }

    protected override void OnUpgrade() => DynamicVars[nameof(FireBreathPower)].UpgradeValueBy(1M);
}
