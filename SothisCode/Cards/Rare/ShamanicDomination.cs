using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Sothis.SothisCode.Cards.Vars;

namespace Sothis.SothisCode.Cards.Rare;

public class ShamanicDomination : SothisCard
{
    public ShamanicDomination() : base(3, CardType.Skill, CardRarity.Rare, TargetType.AllEnemies) { }

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.Static(StaticHoverTip.Stun)];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new AfflictionVar(2M)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);
        foreach (var enemy in CombatState!.HittableEnemies)
            await CreatureCmd.Stun(enemy);
        await ApplyAfflictionToSelfAndEnemies(choiceContext, DynamicVars[AfflictionVar.Key].BaseValue);
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
