using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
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

    private int Threshold => DynamicVars[SoulHeatVar.Key].IntValue;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        SoulHeat soulHeat = GetSoulHeat();
        int heat = await TryUseDistortion(soulHeat.Amount);
        if (heat >= Threshold)
        {
            await CardPileCmd.Draw(choiceContext, 3M, Owner);
            await PlayerCmd.GainEnergy(2M, Owner);
            soulHeat.SetSoulHeat(0);
        }
        else
        {
            for (int i = 0; i < 2; i++)
            {
                CardModel corruption = CardScope!.CreateCard<Corruption>(Owner);
                await CardPileCmd.AddGeneratedCardToCombat(corruption, PileType.Discard, Owner);
            }
        }
    }

    public override async Task AfterAutoPostPlayPhaseEntered(PlayerChoiceContext choiceContext, Player player)
    {
        // Distortion changes the result of playing the card, not whether it must autoplay.
        if (player == Owner && Pile?.Type == PileType.Hand && GetSoulHeat().Amount < Threshold)
            await CardCmd.AutoPlay(choiceContext, this, null);
    }

    protected override void OnUpgrade() => DynamicVars[SoulHeatVar.Key].UpgradeValueBy(-2M);
}
