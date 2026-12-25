using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace ArcaneAscension;

public abstract class Wand : ModItem
{
    internal int School { get; private set; }
    public override void SetStaticDefaults() => Item.staff[Type] = true;
    protected void Init<T>(int school, int damage, int mana, int ticks, int speed, int rarity) where T : ModProjectile
    {
        School = school;
        Item.DefaultToStaff(ModContent.ProjectileType<T>(), speed, ticks, mana);
        Item.width = Item.height = 44;
        Item.autoReuse = true;
        Item.rare = rarity;
        Item.SetWeaponValues(damage, 3f, 0);
        Item.UseSound = ArcFx.Cast[school];
    }
}

public sealed class Sprout : Wand
{
    public override void SetDefaults() => Init<SproutStar>(2, 10, 4, 28, 7, 1);
    public override void AddRecipes() => Workshop.Register(CreateRecipe(), 0);
}
public sealed class Thorn : Wand
{
    public override void SetDefaults() => Init<ThornStar>(2, 18, 7, 26, 12, 2);
    public override void AddRecipes() => Workshop.Register(CreateRecipe(), 1);
}
public sealed class Lune : Wand
{
    public override void SetDefaults() => Init<LuneStar>(4, 23, 9, 27, 10, 3);
    public override void AddRecipes() => Workshop.Register(CreateRecipe(), 2);
}
public sealed class Tide : Wand
{
    public override void SetDefaults() => Init<TideStar>(0, 40, 11, 22, 9, 4);
    public override void AddRecipes() => Workshop.Register(CreateRecipe(), 3);
}
public sealed class Meridian : Wand
{
    public override void SetDefaults() => Init<MeridianStar>(3, 55, 13, 21, 17, 5);
    public override void AddRecipes() => Workshop.Register(CreateRecipe(), 4);
}
public sealed class Sun : Wand
{
    public override void SetDefaults() => Init<SunStar>(1, 74, 15, 19, 14, 8);
    public override void AddRecipes() => Workshop.Register(CreateRecipe(), 5);
}
public sealed class Void : Wand
{
    public override void SetDefaults() => Init<VoidStar>(4, 54, 16, 19, 15, 10);
    public override void AddRecipes() => Workshop.Register(CreateRecipe(), 6);
}
public sealed class Octave : Wand
{
    public override void SetDefaults() => Init<OctaveStar>(5, 148, 19, 15, 16, 11);
    public override void AddRecipes() => Workshop.Register(CreateRecipe(), 7);
}

public sealed class DewLens : ModItem
{
    public override void SetDefaults()
    {
        Item.width = Item.height = 28;
        Item.accessory = true;
        Item.rare = 2;
    }
    public override void UpdateAccessory(Player player, bool hideVisual) => player.GetModPlayer<AstrolabePlayer>().Lens = true;
    public override void AddRecipes() => Workshop.Register(CreateRecipe(), 8);
}
public sealed class Pendulum : ModItem
{
    public override void SetDefaults()
    {
        Item.width = Item.height = 32;
        Item.accessory = true;
        Item.rare = 5;
    }
    public override void UpdateAccessory(Player player, bool hideVisual) => player.GetModPlayer<AstrolabePlayer>().Pendant = true;
    public override void AddRecipes() => Workshop.Register(CreateRecipe(), 9);
}

public sealed class SproutStar : Sigil { protected override int Kind => 0; }
public sealed class ThornStar : Sigil { protected override int Kind => 1; }
public sealed class LuneStar : Sigil { protected override int Kind => 2; }
public sealed class TideStar : Sigil { protected override int Kind => 3; }
public sealed class MeridianStar : Sigil { protected override int Kind => 4; }
public sealed class SunStar : Sigil { protected override int Kind => 5; }
public sealed class VoidStar : Sigil { protected override int Kind => 6; }
public sealed class OctaveStar : Sigil { protected override int Kind => 7; }
