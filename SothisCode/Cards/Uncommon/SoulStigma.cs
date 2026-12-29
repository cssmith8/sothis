using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Sothis.SothisCode.Cards.Vars;
using Sothis.SothisCode.Powers;

namespace Sothis.SothisCode.Cards.Uncommon;

public class SoulStigma : SothisCard
{
    public SoulStigma() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new AfflictionVar(0M), new PowerVar<SoulStigmaPower>(7M)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        var self = Owner.Creature;
        await CreatureCmd.TriggerAnim(self, "Cast", Owner.Character.CastAnimDelay);
        await PowerCmd.Apply<SoulStigmaPower>(choiceContext, self, DynamicVars[nameof(SoulStigmaPower)].BaseValue, self, this);
    }

    protected override void OnUpgrade() => DynamicVars[nameof(SoulStigmaPower)].UpgradeValueBy(2M);
}
