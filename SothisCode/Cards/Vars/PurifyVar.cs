using BaseLib.Extensions;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Sothis.SothisCode.Cards.Vars;

public class PurifyVar : DamageVar
{
    public const string Key = "Purify";

    public PurifyVar(decimal baseValue) : base(Key, baseValue, ValueProp.Move)
    {
        this.WithTooltip();
    }

    public override void UpdateCardPreview(CardModel card, CardPreviewMode previewMode, Creature? target, bool runGlobalHooks)
    {
        // Hovering an ally should leave the damage line at its untargeted value.
        base.UpdateCardPreview(card, previewMode, target?.Side == CombatSide.Enemy ? target : null, runGlobalHooks);
    }
}

public class PurifyBlockVar(decimal amount) : BlockVar(amount, ValueProp.Move)
{
    public override void UpdateCardPreview(CardModel card, CardPreviewMode previewMode, Creature? target, bool runGlobalHooks)
    {
        // BlockVar normally assumes the card owner is the recipient.
        if (runGlobalHooks && target is { Side: CombatSide.Player } && target != card.Owner.Creature)
        {
            base.UpdateCardPreview(card, previewMode, target, runGlobalHooks: false);
            PreviewValue = Hook.ModifyBlock(card.CombatState!, target, BaseValue, Props, card, null, out _);
            return;
        }
        base.UpdateCardPreview(card, previewMode, target, runGlobalHooks);
    }
}
