using BaseLib.Abstracts;
using BaseLib.Utils.NodeFactories;
using Sothis.SothisCode.Extensions;
using Godot;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Relics;
using Sothis.SothisCode.Cards;
using Sothis.SothisCode.Relics;
using Corruption = Sothis.SothisCode.Cards.Corruption;

namespace Sothis.SothisCode.Character;

public class Sothis : PlaceholderCharacterModel
{
    public override string PlaceholderID => "regent";
    
    public const string CharacterId = "Sothis";

    public static readonly Color Color = new("ffffff");

    public override Color NameColor => Color;

    internal const string BigEnergyIconPath = MainFile.ResPath + "/images/charui/big_energy.png";
    internal const string TextEnergyIconPath = MainFile.ResPath + "/images/charui/text_energy.png";
    public override string CustomEnergyCounterPath => MainFile.ResPath + "/scenes/energy_counter.tscn";

    // Vanilla characters override this with an opaque color. The base CharacterModel default is
    // almost transparent (#0000000D), which makes the energy number's outline invisible.
    public override Color EnergyLabelOutlineColor => Colors.Black;

    public override CharacterGender Gender => CharacterGender.Masculine;
    public override int StartingHp => 67;

    public override IEnumerable<CardModel> StartingDeck =>
    [
        ModelDb.Card<Purification>(),
        ModelDb.Card<Purification>(),
        ModelDb.Card<Purification>(),
        ModelDb.Card<Sandshaping>(),
        ModelDb.Card<Corruption>(),
        ModelDb.Card<Corruption>(),
        ModelDb.Card<MinorRelief>(),
        ModelDb.Card<MinorRelief>(),
        ModelDb.Card<GlassDaggers>(),
    ];

    public override IReadOnlyList<RelicModel> StartingRelics =>
    [
        ModelDb.Relic<SoulHeat>()
    ];

    public override CardPoolModel CardPool => ModelDb.CardPool<SothisCardPool>();
    public override RelicPoolModel RelicPool => ModelDb.RelicPool<SothisRelicPool>();
    public override PotionPoolModel PotionPool => ModelDb.PotionPool<SothisPotionPool>();

    /*  PlaceholderCharacterModel will utilize placeholder basegame assets for most of your character assets until you
        override all the other methods that define those assets.
        These are just some of the simplest assets, given some placeholders to differentiate your character with.
        You don't have to, but you're suggested to rename these images. */
    public override Control CustomIcon
    {
        get
        {
            var icon = NodeFactory<Control>.CreateFromResource(CustomIconTexturePath);
            icon.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
            return icon;
        }
    }

    public override string CustomIconTexturePath => "character_icon_char_name.png".CharacterUiPath();
    public override string CustomCharacterSelectIconPath => "char_select_char_name.png".CharacterUiPath();
    public override string CustomCharacterSelectLockedIconPath => "char_select_char_name_locked.png".CharacterUiPath();
    public override string CustomMapMarkerPath => "map_marker_char_name.png".CharacterUiPath();
}
