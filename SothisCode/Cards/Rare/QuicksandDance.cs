using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using Sothis.SothisCode.Cards.Vars;
using Sothis.SothisCode.Powers;

namespace Sothis.SothisCode.Cards.Rare;

public class QuicksandDance : SothisCard
{
    public QuicksandDance() : base(2, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        (IEnumerable<DynamicVar>)
        [
            (DynamicVar) new SandsOfTimeVar(0M),
            (DynamicVar) new ChantingVar(3M)
        ];

    protected override async Task OnPlay(MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext, CardPlay play)
    {
        QuicksandDance card = this;
        int chanting = card.Owner.Creature.GetPower<Chanting>()?.Amount ?? 0;

        if (chanting > 0)
        {
            int current = card.Owner.Creature.GetPower<SandsOfTime>()?.Amount ?? 0;
            int amount = Math.Min(chanting, Math.Max(0, 50 - current));
            if (amount > 0)
            {
                await PowerCmd.Apply<SandsOfTime>(choiceContext, card.Owner.Creature, amount, card.Owner.Creature, (CardModel) card);
            }
        }

        await PowerCmd.Apply<Chanting>(choiceContext, card.Owner.Creature, card.DynamicVars["Chanting"].BaseValue, card.Owner.Creature, (CardModel) card);
    }

    protected override void OnUpgrade() => this.DynamicVars["Chanting"].UpgradeValueBy(2M);
}
