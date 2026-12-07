using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using Sothis.SothisCode.Cards.Vars;
using Sothis.SothisCode.Powers;
using Sothis.SothisCode.Relics;

namespace Sothis.SothisCode.Cards.Uncommon;

public class SoulIntensifier : SothisCard
{
    public SoulIntensifier() : base(1, CardType.Skill, CardRarity.Uncommon, Sothis.SothisCode.CustomTargetType.Anyone)
    {
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        (IEnumerable<DynamicVar>)
        [
            (DynamicVar) new ReliefVar(2M),
            (DynamicVar) new SoulHeatVar(7M)
        ];

    protected override async Task OnPlay(MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext, CardPlay play)
    {
        SoulIntensifier card = this;
        ArgumentNullException.ThrowIfNull(play.Target, "cardPlay.Target");

        SoulHeat soulHeat = GetSoulHeat();
        int heat = await TryUseDistortion(soulHeat.Amount);
        if (heat < card.DynamicVars._vars["SoulHeat"].IntValue)
            return;

        await CreatureCmd.TriggerAnim(card.Owner.Creature, "Cast", card.Owner.Character.CastAnimDelay);
        if (play.Target.Side == CombatSide.Enemy)
        {
            int relief = play.Target.GetPower<ReliefEnemy>()?.Amount ?? 0;
            if (relief > 0)
            {
                await PowerCmd.Apply<ReliefEnemy>(choiceContext, play.Target, relief, card.Owner.Creature, (CardModel) card);
            }
        }
        else
        {
            int relief = play.Target.GetPower<ReliefAlly>()?.Amount ?? 0;
            if (relief > 0)
            {
                await PowerCmd.Apply<ReliefAlly>(choiceContext, play.Target, relief, card.Owner.Creature, (CardModel) card);
            }
        }

        soulHeat.SetSoulHeat(0);
    }

    protected override void OnUpgrade() => this.DynamicVars._vars["SoulHeat"].UpgradeValueBy(-2M);
}
