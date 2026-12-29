using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using Sothis.SothisCode.Character;
using Sothis.SothisCode.Extensions;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using Sothis.SothisCode.Cards.Uncommon;
using Sothis.SothisCode.Powers;
using Sothis.SothisCode.Relics;

namespace Sothis.SothisCode.Cards;

[Pool(typeof(SothisCardPool))]
public abstract class SothisCard(int cost, CardType type, CardRarity rarity, TargetType target) :
    CustomCardModel(cost, type, rarity, target)
{
    protected SoulHeat GetSoulHeat()
    {
        foreach (RelicModel relic in this.Owner.Relics)
        {
            if (relic is not SoulHeat soulHeat) continue;
            return soulHeat;
        }
        return new SoulHeat();
    }

    protected async Task<int> TryUseDistortion(int heat)
    {
        foreach (PowerModel power in this.Owner.Creature.Powers)
        {
            if (power is not Distortion distortion) continue;
            await PowerCmd.Decrement((PowerModel) distortion);
            return 10;
        }
        return heat;
    }
    
    protected bool PlayerHasDistortion()
    {
        foreach (PowerModel power in this.Owner.Creature.Powers)
        {
            if (power is not Distortion distortion) continue;
            return true;
        }
        return false;
    }

    protected async Task GainSandsOfTime(PlayerChoiceContext choiceContext, int amount)
    {
        var self = Owner.Creature;
        int current = self.GetPower<SandsOfTime>()?.Amount ?? 0;
        int gain = Math.Min(amount, SandsOfTime.MaxStacks - current);
        if (gain > 0)
            await PowerCmd.Apply<SandsOfTime>(choiceContext, self, gain, self, this);
    }

    protected async Task ApplyAfflictionToSelfAndEnemies(PlayerChoiceContext choiceContext, decimal amount)
    {
        var self = Owner.Creature;
        await PowerCmd.Apply<AfflictionAlly>(choiceContext, self, amount, self, this);
        // Soul Stigma can kill an enemy while these applications resolve.
        foreach (var enemy in CombatState!.HittableEnemies.ToArray())
        {
            if (enemy.IsAlive)
                await PowerCmd.Apply<AfflictionEnemy>(choiceContext, enemy, amount, self, this);
        }
    }
    
    public virtual bool isChantingCard => false;

    public override async Task AfterCardPlayed(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (!isChantingCard) return;
        if (cardPlay.Card != this) return;
        if (Owner?.Creature == null) return;
        await PowerCmd.Apply<Chanting>(choiceContext, Owner.Creature, 1, Owner.Creature, (CardModel) this);
    }

    //Image size:
    //Normal art: 1000x760
    //Full art: 606x852
    public override string CustomPortraitPath
    {
        get
        {
            var path = $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigCardImagePath();
            return ResourceLoader.Exists(path) ? path : "card.png".BigCardImagePath();
        }
    }
    
    public override string PortraitPath
    {
        get
        {
            var path = $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".CardImagePath();
            return ResourceLoader.Exists(path) ? path : "card.png".CardImagePath();
        }
    }
    
    public override string BetaPortraitPath
    {
        get
        {
            var path = $"beta/{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".CardImagePath();
            return ResourceLoader.Exists(path) ? path : "card.png".CardImagePath();
        }
    }
}
