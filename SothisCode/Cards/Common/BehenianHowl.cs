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
            (DynamicVar) new SoulHeatVar(0M)
        ];

    protected override async Task OnPlay(MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext, CardPlay play)
    {
        BehenianHowl card = this;
        SoulHeat soulHeat = GetSoulHeat();
        int stacks = card.DynamicVars._vars["Stacks"].IntValue;
        int desired = soulHeat.Amount * stacks;

        // Cap Sands of Time at 50 stacks; ignore anything that would exceed it.
        int current = 0;
        foreach (PowerModel power in card.Owner.Creature.Powers)
        {
            if (power is SandsOfTime sandsOfTime)
            {
                current = sandsOfTime.Amount;
                break;
            }
        }
        int amount = Math.Min(desired, Math.Max(0, 50 - current));
        await CreatureCmd.TriggerAnim(card.Owner.Creature, "Cast", card.Owner.Character.CastAnimDelay);
        if (amount > 0)
        {
            await PowerCmd.Apply<SandsOfTime>(choiceContext, card.Owner.Creature, amount, card.Owner.Creature, (CardModel) card);
        }
    }

    protected override void OnUpgrade() => this.DynamicVars._vars["Stacks"].UpgradeValueBy(1M);
}