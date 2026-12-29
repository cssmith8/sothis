using BaseLib.Abstracts;
using Godot;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using Sothis.SothisCode.Cards;
using Sothis.SothisCode.Cards.Common;
using Sothis.SothisCode.Cards.Rare;
using Sothis.SothisCode.Cards.Uncommon;
using Conflagration = Sothis.SothisCode.Cards.Uncommon.Conflagration;
using Corruption = Sothis.SothisCode.Cards.Corruption;

namespace Sothis.SothisCode.Character;

public class SothisCardPool : CustomCardPoolModel
{
    public override string Title => Sothis.CharacterId; //This is not a display name.

    public override string BigEnergyIconPath => Sothis.BigEnergyIconPath;
    public override string TextEnergyIconPath => Sothis.TextEnergyIconPath;
    public override Color EnergyOutlineColor => Sothis.EnergyOutlineColor;


    /* These HSV values will determine the color of your card back.
    They are applied as a shader onto an already colored image,
    so it may take some experimentation to find a color you like.
    Generally they should be values between 0 and 1. */
    public override float H => 0.65f; //Hue; changes the color.
    public override float S => 1f; //Saturation
    public override float V => 0.8f; //Brightness

    //Alternatively, leave these values at 1 and provide a custom frame image.
    /*public override Texture2D CustomFrame(CustomCardModel card)
    {
        //This will attempt to load Sothis/images/cards/frame.png
        return PreloadManager.Cache.GetTexture2D("cards/frame.png".ImagePath());
    }*/
    
    protected override CardModel[] GenerateAllCards()
    {
        return
        [
            (CardModel)ModelDb.Card<Corruption>(),
            (CardModel)ModelDb.Card<Purification>(),
            
            (CardModel)ModelDb.Card<AstralCalling>(),
            (CardModel)ModelDb.Card<AuspiciousChanting>(),
            (CardModel)ModelDb.Card<BehenianHowl>(),
            (CardModel)ModelDb.Card<Chanting>(),
            (CardModel)ModelDb.Card<Concentration>(),
            (CardModel)ModelDb.Card<DistortionHieroglyph>(),
            (CardModel)ModelDb.Card<EclipseBlast>(),
            (CardModel)ModelDb.Card<EnemyChanting>(),
            (CardModel)ModelDb.Card<GlassDaggers>(),
            (CardModel)ModelDb.Card<LightShield>(),
            (CardModel)ModelDb.Card<MinorRelief>(),
            (CardModel)ModelDb.Card<Refresh>(),
            (CardModel)ModelDb.Card<Relief>(),
            (CardModel)ModelDb.Card<Sandshaping>(),
            (CardModel)ModelDb.Card<SandsOfTime>(),
            (CardModel)ModelDb.Card<Sandstorm>(),
            (CardModel)ModelDb.Card<ScorchingSands>(),
            (CardModel)ModelDb.Card<Timeless>(),
            (CardModel)ModelDb.Card<VoidSeek>(),
            
            (CardModel)ModelDb.Card<AreaAffliction>(),
            (CardModel)ModelDb.Card<BlazingChanting>(),
            (CardModel)ModelDb.Card<Conflagration>(),
            (CardModel)ModelDb.Card<DuneSurfing>(),
            (CardModel)ModelDb.Card<FireBreath>(),
            (CardModel)ModelDb.Card<GhastlyFire>(),
            (CardModel)ModelDb.Card<PurgingEruption>(),
            (CardModel)ModelDb.Card<RestoringFlames>(),
            (CardModel)ModelDb.Card<RewindChanting>(),
            (CardModel)ModelDb.Card<SelflessIgnite>(),
            (CardModel)ModelDb.Card<SolarLullaby>(),
            (CardModel)ModelDb.Card<Soulburn>(),
            (CardModel)ModelDb.Card<SoulIntensifier>(),
            (CardModel)ModelDb.Card<SoulStigma>(),
            (CardModel)ModelDb.Card<SpiritualBurst>(),
            (CardModel)ModelDb.Card<SunnyFlares>(),
            (CardModel)ModelDb.Card<SunRay>(),
            (CardModel)ModelDb.Card<WickedChanting>(),
            
            (CardModel)ModelDb.Card<AreaChanting>(),
            (CardModel)ModelDb.Card<BehenianHourglass>(),
            (CardModel)ModelDb.Card<BloodySolstice>(),
            (CardModel)ModelDb.Card<ChainedChanting>(),
            (CardModel)ModelDb.Card<FlammableChakram>(),
            (CardModel)ModelDb.Card<ForgeChanting>(),
            (CardModel)ModelDb.Card<HourglassMirage>(),
            (CardModel)ModelDb.Card<QuicksandDance>(),
            (CardModel)ModelDb.Card<RefreshingMantra>(),
            (CardModel)ModelDb.Card<SearingRitual>(),
            (CardModel)ModelDb.Card<ShamanicDomination>()
        ];
    }

    //Color of small card icons
    public override Color DeckEntryCardColor => new("1d2d86");

    public override bool IsColorless => false;
}
