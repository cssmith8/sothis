using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Sothis.SothisCode.Cards.Vars;
using Sothis.SothisCode.Powers;

namespace Sothis.SothisCode.Cards.Rare;

public class SearingRitual : SothisCard
{
    public SearingRitual() : base(2, CardType.Skill, CardRarity.Rare, TargetType.AllEnemies) { }

    public override bool isChantingCard => true;
    public override IEnumerable<CardKeyword> CanonicalKeywords => [SothisKeywords.Chanting];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new ReliefVar(0M)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        var self = Owner.Creature;
        int chanting = self.GetPower<Chanting>()?.Amount ?? 0;
        if (chanting <= 0)
            return;

        await CreatureCmd.TriggerAnim(self, "Cast", Owner.Character.CastAnimDelay);
        await PowerCmd.Apply<ReliefEnemy>(choiceContext, CombatState!.HittableEnemies, chanting, self, this);
    }

    protected override void OnUpgrade() => AddKeyword(CardKeyword.Retain);
}
