using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using Sothis.SothisCode.Cards.Vars;
using Sothis.SothisCode.Powers;
using Sothis.SothisCode.Relics;

namespace Sothis.SothisCode.Cards.Common;

public class BehenianHowl : SothisCard
{
    public BehenianHowl() : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        (IEnumerable<DynamicVar>)
        [
            (DynamicVar) new DynamicVar("Stacks", 2M),
            (DynamicVar) new SoulHeatVar(0M),
            (DynamicVar) new SandsOfTimeVar(0M)
        ];

    protected override async Task OnPlay(MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext, CardPlay play)
    {
        BehenianHowl card = this;
        SoulHeat soulHeat = GetSoulHeat();
        int stacks = card.DynamicVars._vars["Stacks"].IntValue;
        int amount = soulHeat.Amount * stacks;
        await CreatureCmd.TriggerAnim(card.Owner.Creature, "Cast", card.Owner.Character.CastAnimDelay);
        if (amount > 0)
        {
            await PowerCmd.Apply<SandsOfTime>(choiceContext, card.Owner.Creature, amount, card.Owner.Creature, (CardModel) card);
        }
    }

    protected override void OnUpgrade() => this.DynamicVars._vars["Stacks"].UpgradeValueBy(1M);
}