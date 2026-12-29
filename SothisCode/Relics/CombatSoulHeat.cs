using BaseLib.Abstracts;
using BaseLib.BaseLibScenes;
using BaseLib.Patches.UI;
using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;

namespace Sothis.SothisCode.Relics;

// BaseLib scopes this resource and its counter to one PlayerCombatState.
public sealed class CombatSoulHeat : BasicCustomResource
{
    private SoulHeat? _heat;

    public CombatSoulHeat() : base("SOTHIS-SOUL_HEAT") { }

    public override string TexturePath => SoulHeat.IconFor(Amount);
    public override bool ShouldShowDisplay() => _heat != null;

    public override void RegisterResourceVisuals<T>()
    {
        ExtraCombatUi.RegisterCombatUiElement((ui, player, _) =>
        {
            if (player.PlayerCombatState is not { } state || player.GetRelic<SoulHeat>() != null)
                return null;

            var resource = CustomResources<CombatSoulHeat>.Get(state);
            // BaseLib takes a single texture. Keep the wrapper local to this player's display.
            var icon = new AtlasTexture { Atlas = GD.Load<Texture2D>(resource.TexturePath) };
            var display = NAdditionalResourceDisplay.Create<CombatSoulHeat>(player, resource, icon);
            display.DisplayAmountChanged += (_, amount) =>
            {
                string path = SoulHeat.IconFor(amount);
                if (icon.Atlas.ResourcePath != path)
                    icon.Atlas = GD.Load<Texture2D>(path);
            };
            ui.AddChild(display);
            return display;
        }, ExtraCombatUi.CombatUiPositioning.AroundEnergy);
    }

    public static SoulHeat For(Player player)
    {
        if (player.GetRelic<SoulHeat>() is { } relic)
            return relic;

        var resource = CustomResources<CombatSoulHeat>.Get(player.PlayerCombatState!);
        if (resource._heat != null)
            return resource._heat;

        // Reuse the relic's gain/reset hooks without adding anything to the player's inventory.
        var heat = (SoulHeat)ModelDb.Relic<SoulHeat>().ToMutable();
        heat.Owner = player;
        resource._heat = heat;
        heat.DisplayAmountChanged += () => resource.Amount = heat.Amount;
        return heat;
    }

    // Previews must not activate combat mechanics on just the client viewing a card.
    public static int AmountFor(Player? player)
    {
        if (player?.GetRelic<SoulHeat>() is { } relic)
            return relic.Amount;
        return player?.PlayerCombatState is { } state ? CustomResources<CombatSoulHeat>.Get(state).Amount : 0;
    }

    public static IEnumerable<AbstractModel> ActiveHooks(CombatState combat)
    {
        foreach (var player in combat.Players)
        {
            if (player.IsActiveForHooks && player.PlayerCombatState is { } state &&
                CustomResources<CombatSoulHeat>.Get(state)._heat is { } heat && player.GetRelic<SoulHeat>() == null)
                yield return heat;
        }
    }
}
