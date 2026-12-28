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
    public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.Wood, 12)
        .AddIngredient(ItemID.FallenStar, 2).AddTile(TileID.WorkBenches).Register();
}
public sealed class Thorn : Wand
{
    public override void SetDefaults() => Init<ThornStar>(2, 18, 7, 26, 12, 2);
    public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.JungleSpores, 7)
        .AddIngredient(ItemID.Stinger, 5).AddIngredient(ItemID.Moonglow)
        .AddTile(TileID.Anvils).Register();
}
public sealed class Lune : Wand
{
    public override void SetDefaults() => Init<LuneStar>(4, 28, 9, 27, 10, 3);
    public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.Book)
        .AddIngredient(ItemID.Bone, 18).AddIngredient(ItemID.FallenStar, 3)
        .AddCondition(Condition.DownedSkeletron).AddTile(TileID.Anvils).Register();
}
public sealed class Tide : Wand
{
    public override void SetDefaults() => Init<TideStar>(0, 40, 11, 22, 8, 4);
    public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.CrystalShard, 12)
        .AddIngredient(ItemID.SoulofLight, 7).AddIngredient(ItemID.Coral, 3)
        .AddCondition(Condition.Hardmode).AddTile(TileID.Anvils).Register();
}
public sealed class Meridian : Wand
{
    public override void SetDefaults() => Init<MeridianStar>(3, 55, 13, 21, 17, 5);
    public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.HallowedBar, 12)
        .AddIngredient(ItemID.SoulofLight, 8).AddCondition(Condition.DownedMechBossAny)
        .AddTile(TileID.MythrilAnvil).Register();
}
public sealed class Sun : Wand
{
    public override void SetDefaults() => Init<SunStar>(1, 74, 15, 19, 14, 8);
    public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.Ectoplasm, 9)
        .AddIngredient(ItemID.ChlorophyteBar, 7).AddIngredient(ItemID.Ruby, 2)
        .AddCondition(Condition.DownedPlantera).AddTile(TileID.MythrilAnvil).Register();
}
public sealed class Void : Wand
{
    public override void SetDefaults() => Init<VoidStar>(4, 106, 16, 16, 15, 10);
    public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.FragmentNebula, 16)
        .AddCondition(Condition.DownedCultist).AddTile(TileID.LunarCraftingStation).Register();
}
public sealed class Octave : Wand
{
    public override void SetDefaults() => Init<OctaveStar>(5, 148, 19, 15, 16, 11);
    public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.FragmentNebula, 18)
        .AddIngredient(ItemID.LunarBar, 10).AddIngredient(ItemID.Diamond, 3)
        .AddCondition(Condition.DownedMoonLord).AddTile(TileID.LunarCraftingStation).Register();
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
    public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.Lens, 2)
        .AddIngredient(ItemID.ManaCrystal).AddIngredient(ItemID.Moonglow, 2)
        .AddCondition(Condition.DownedEyeOfCthulhu).AddTile(TileID.Anvils).Register();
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
    public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.HallowedBar, 8)
        .AddIngredient(ItemID.SoulofNight, 5).AddIngredient(ItemID.SoulofLight, 5)
        .AddCondition(Condition.DownedMechBossAny).AddTile(TileID.MythrilAnvil).Register();
}

public sealed class SproutStar : Sigil { protected override int Kind => 0; }
public sealed class ThornStar : Sigil { protected override int Kind => 1; }
public sealed class LuneStar : Sigil { protected override int Kind => 2; }
public sealed class TideStar : Sigil { protected override int Kind => 3; }
public sealed class MeridianStar : Sigil { protected override int Kind => 4; }
public sealed class SunStar : Sigil { protected override int Kind => 5; }
public sealed class VoidStar : Sigil { protected override int Kind => 6; }
public sealed class OctaveStar : Sigil { protected override int Kind => 7; }

public abstract class Sigil : ModProjectile
{
    protected abstract int Kind { get; }
    static readonly int[] Pierce = { 1, 3, 1, 1, 5, 3, 2, 4 };
    static readonly float[] Turn = { 0, 0, .155f, .075f, 0, .055f, .17f, 0 };
    static readonly int[] Signs = { 2, 2, 4, 0, 3, 1, 4, 5 };
    int School => Signs[Kind];
    int age, target = -1, lastHit = -100;
    Vector2 origin;
    Vector2[]? tail;

    public override void SetStaticDefaults()
    {
        if (Turn[Kind] > 0) ProjectileID.Sets.CultistIsResistantTo[Type] = true;
    }
    public override void SetDefaults()
    {
        Projectile.width = Projectile.height = 12;
        Projectile.aiStyle = -1;
        Projectile.friendly = true;
        Projectile.tileCollide = true;
        Projectile.DamageType = DamageClass.Magic;
        Projectile.timeLeft = Kind == 7 ? 88 : 105;
        Projectile.penetrate = Pierce[Kind];
        Projectile.usesLocalNPCImmunity = true;
        Projectile.localNPCHitCooldown = -1;
        age = 0;
        target = -1;
        lastHit = -100;
        tail = null;
    }

    void Guide(Vector2 pos, float turn)
    {
        if (age % 8 == 0) {
            target = -1;
            float best = 440f * 440f;
            for (int i = 0; i < Main.maxNPCs; i++) {
                NPC n = Main.npc[i];
                if (n.IsNull || !n.active) continue;
                float d = Vector2.DistanceSquared(pos, n.Center);
                if (d >= best || !n.CanBeChasedBy()) continue;
                if (!Collision.CanHitLine(pos, 1, 1, n.position, n.width, n.height)) continue;
                target = i;
                best = d;
            }
        }
        if (target < 0) return;
        NPC victim = Main.npc[target];
        if (victim.IsNull || !victim.active || !victim.CanBeChasedBy()) { target = -1; return; }
        Vector2 aim = victim.Center - pos, v = Projectile.velocity;
        if (aim.LengthSquared() <= 1f || v.LengthSquared() < .01f) return;
        float delta = (float)(Math.Atan2(aim.Y, aim.X) - Math.Atan2(v.Y, v.X));
        float angle = Math.Clamp((float)Math.Atan2(Math.Sin(delta), Math.Cos(delta)), -turn, turn);
        float c = (float)Math.Cos(angle), s = (float)Math.Sin(angle);
        Projectile.velocity = new Vector2(v.X * c - v.Y * s, v.X * s + v.Y * c);
    }

    public override void AI()
    {
        Vector2 pos = Projectile.Center;
        if (age == 0) origin = pos;
        if (Turn[Kind] > 0) Guide(pos, Turn[Kind]);
        if (Kind == 0 && age < 20) Projectile.velocity *= 1.025f;
        if (Kind == 3 && age < 18) Projectile.velocity *= 1.035f;
        if (!Main.dedServ) {
            tail ??= new Vector2[10];
            tail[age % tail.Length] = pos;
            if (age % 2 == 0) ArcFx.Light(pos, School);
        }
        age++;
    }

    public override bool OnTileCollide(Vector2 oldVelocity)
    {
        if (Kind != 7 || Projectile.ai[0] > 0) return true;
        Vector2 v = Projectile.velocity;
        bool x = oldVelocity.X != v.X, y = oldVelocity.Y != v.Y;
        if (!x && !y) return true;
        Projectile.ai[0] = 1;
        Projectile.velocity = new Vector2(x ? -oldVelocity.X : oldVelocity.X, y ? -oldVelocity.Y : oldVelocity.Y);
        Projectile.netUpdate = true;
        ArcFx.Hit(Projectile.Center, School, false);
        lastHit = age;
        return false;
    }

    public override void OnHitNPC(NPC targetNPC, NPC.HitInfo hit, int damageDone)
    {
        if (damageDone < 1 || age - lastHit < 3) return;
        lastHit = age;
        ArcFx.Hit(Projectile.Center, School, Projectile.owner == Main.myPlayer && (hit.Crit || Kind == 7));
    }

    public override bool PreDraw(Player player, ref Color lightColor)
    {
        var sprite = Terraria.GameContent.TextureAssets.Projectile[Type].Value;
        Vector2 pivot = new Vector2(sprite.Width / 2f, sprite.Height / 2f);
        Vector2 pos = Projectile.Center - Main.screenPosition;
        if (tail != null) ArcFx.Comet(School, age, origin, tail, Projectile.Center, Projectile.velocity);
        Main.EntitySpriteDraw(sprite, pos, null, Color.White, age * .13f, pivot, 1f, Microsoft.Xna.Framework.Graphics.SpriteEffects.None, 0);
        return false;
    }
    public override void OnKill(int timeLeft)
    {
        if (age - lastHit > 3) ArcFx.Hit(Projectile.Center, School, false);
    }
}
