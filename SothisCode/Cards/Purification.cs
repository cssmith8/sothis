using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Sothis.SothisCode.Cards.Vars;

namespace Sothis.SothisCode.Cards;

public class Purification : SothisCard
{
    public Purification() : base(1, CardType.Skill, CardRarity.Basic, Sothis.SothisCode.CustomTargetType.Anyone)
    {
    }
    
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        (IEnumerable<DynamicVar>)
        [
            (DynamicVar) new PurifyVar(6M),
            (DynamicVar) new BlockVar(6M, ValueProp.Move)
        ];
    
    protected override async Task OnPlay(MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext, CardPlay play)
    {
        Purification card = this;
        ArgumentNullException.ThrowIfNull(play.Target, "cardPlay.Target");
        if (play.Target.Side == CombatSide.Enemy)
        {
            await DamageCmd.Attack(card.DynamicVars._vars["Purify"].BaseValue).FromCard((CardModel) card, play).Targeting(play.Target).WithHitFx("vfx/vfx_attack_slash").Execute(choiceContext);
        }
        else
        {
            await CreatureCmd.GainBlock(play.Target, this.DynamicVars.Block, play);
        }
    }
    
    protected override void OnUpgrade()
    {
        this.DynamicVars._vars["Purify"].UpgradeValueBy(3M);
        this.DynamicVars._vars["Block"].UpgradeValueBy(3M);
    }
}