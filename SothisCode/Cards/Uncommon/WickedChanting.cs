using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using Sothis.SothisCode.Cards.Vars;
using Sothis.SothisCode.Powers;

namespace Sothis.SothisCode.Cards.Uncommon;

public class WickedChanting : SothisCard
{
    public WickedChanting() : base(1, CardType.Skill, CardRarity.Uncommon, Sothis.SothisCode.CustomTargetType.Anyone)
    {
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        [CardKeyword.Retain];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new ChantingVar(0M), new AfflictionVar(0M)];

    protected override async Task OnPlay(MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext, CardPlay play)
    {
        WickedChanting card = this;
        ArgumentNullException.ThrowIfNull(play.Target, "cardPlay.Target");
        int affliction = play.Target.Powers
            .Where(power => power is AfflictionAlly or AfflictionEnemy or Powers.Affliction)
            .Sum(power => power.Amount);
        if (affliction > 0)
        {
            await PowerCmd.Apply<Chanting>(choiceContext, card.Owner.Creature, affliction, card.Owner.Creature, (CardModel) card);
        }
    }

    protected override void OnUpgrade() => this.EnergyCost.UpgradeBy(-1);
}
