using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using Sothis.SothisCode.Cards.Vars;
using Sothis.SothisCode.Relics;
using Corruption = Sothis.SothisCode.Cards.Corruption;

namespace Sothis.SothisCode.Cards.Uncommon;

public class DuneSurfing : SothisCard
{
    public DuneSurfing() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        (IEnumerable<IHoverTip>)
        [
            (IHoverTip) HoverTipFactory.FromCard<Corruption>()
        ];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        (IEnumerable<DynamicVar>)
        [
            (DynamicVar) new SoulHeatVar(7M)
        ];

    protected override async Task OnPlay(MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext, CardPlay play)
    {
        DuneSurfing card = this;
        SoulHeat soulHeat = GetSoulHeat();
        int heat = await TryUseDistortion(soulHeat.Amount);
        if (heat >= card.DynamicVars[SoulHeatVar.Key].IntValue)
        {
            await CardPileCmd.Draw(choiceContext, 3M, card.Owner);
            await PlayerCmd.GainEnergy(2M, card.Owner);
            soulHeat.SetSoulHeat(0);
        }
        else
        {
            for (int i = 0; i < 2; i++)
            {
                CardModel corruption = card.CardScope!.CreateCard<Corruption>(card.Owner);
                await CardPileCmd.AddGeneratedCardToCombat(corruption, PileType.Draw, card.Owner);
            }
        }
    }

    public override bool HasTurnEndInHandEffect => true;

    protected override async Task OnTurnEndInHand(PlayerChoiceContext choiceContext)
    {
        DuneSurfing cardSource = this;
        // Distortion changes the result of playing the card, not whether it must autoplay.
        if (GetSoulHeat().Amount >= cardSource.DynamicVars[SoulHeatVar.Key].IntValue)
            return;
        await CardCmd.AutoPlay(choiceContext, cardSource, null);
    }

    protected override void OnUpgrade() => this.DynamicVars._vars["SoulHeat"].UpgradeValueBy(-2M);
}
