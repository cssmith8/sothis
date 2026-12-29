using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Sothis.SothisCode.Cards.Vars;

namespace Sothis.SothisCode.Cards;

public class Purification : SothisCard
{
    public Purification() : base(1, CardType.Skill, CardRarity.Basic, Sothis.SothisCode.CustomTargetType.Anyone)
    {
    }
    
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new PurifyVar(6M), new PurifyBlockVar(6M)];
    
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target, "cardPlay.Target");
        if (play.Target.Side == CombatSide.Enemy)
        {
            await DamageCmd.Attack(DynamicVars[PurifyVar.Key].BaseValue)
                .FromCard(this, play)
                .Targeting(play.Target)
                .WithHitFx("vfx/vfx_attack_slash")
                .Execute(choiceContext);
        }
        else
        {
            await CreatureCmd.GainBlock(play.Target, DynamicVars.Block, play);
        }
    }
    
    protected override void OnUpgrade()
    {
        DynamicVars[PurifyVar.Key].UpgradeValueBy(3M);
        DynamicVars.Block.UpgradeValueBy(3M);
    }
}
