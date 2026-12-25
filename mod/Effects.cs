using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace ArcaneAscension;

public sealed class ArcaneWorld : ModSystem
{
    public override void OnWorldUnload() => ArcFx.Reset();
}

// All positions are world coordinates until the final draw. Decorative passes
// can be rejected independently of AI, hit detection and the base sprite.
internal static class ArcFx
{
    const string Root = "ArcaneAscension/";
    const float Tau = 6.2831853f;
    static readonly Color[] Ink = {
        new Color(85, 208, 255), new Color(255, 118, 56), new Color(112, 244, 149),
        new Color(255, 214, 90), new Color(197, 135, 255), new Color(89, 255, 222)
    };
    static readonly Color[] Core = {
        new Color(199, 246, 255), new Color(255, 222, 125), new Color(234, 255, 145),
        new Color(255, 252, 202), new Color(255, 194, 246), new Color(221, 242, 255)
    };
    static readonly int[] Points = { 3, 5, 4, 6, 3, 4 };
    static readonly float[] Spin = { -.034f, .051f, .022f, -.018f, -.049f, .038f };
    static readonly Texture2D?[] Cache = new Texture2D?[20];
    static Texture2D Tex(int index, string file) => Cache[index] ??= ModContent.Request<Texture2D>(Root + file).Value;
    static Texture2D Seal(int k) => Cache[k] ?? Tex(k, "Art/Seal" + k);
    static Texture2D Rune(int k) => Cache[6+k] ?? Tex(6+k, "Rune" + k);
    static Texture2D Shard(int k) => Cache[12+k] ?? Tex(12+k, "Art/Wake" + k);
    static Texture2D Halo => Tex(18, "Halo");
    static Texture2D Glow => Tex(19, "Art/Glow");
    static SoundStyle[] Sounds(string stem, float mix)
    {
        var styles = new SoundStyle[6];
        for (int i = 0; i < styles.Length; i++)
            styles[i] = new SoundStyle(Root + "Sounds/" + stem + i) {
                Volume = mix, PitchVariance = .085f, MaxInstances = 2
            };
        return styles;
    }
    internal static readonly SoundStyle[] Cast = Sounds("Cast", .66f);
    static readonly SoundStyle[] Impact = Sounds("Hit", .48f);

    struct Pulse { internal Vector2 Position; internal uint Born; internal int School; internal bool Strong, Live; }
    static readonly Pulse[] Pool = new Pulse[12];
    static int cursor, live, draw, particles, lights, bursts;
    static uint tick, soundTick, shakeTick;
    static bool soundPlayed, shook, initialized;
    internal static bool Active => live > 0;
    static Preferencias Pref => Preferencias.Current;
    static int Level => (int)Pref.Qualidade;
    static float Opacity => Pref.ReduzirFlashes ? .44f : 1f;
    static Vector2 Orbit(float angle) => new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle));
    static bool Visible(Vector2 p)
    {
        Vector2 q = p - Main.screenPosition;
        return q.X >= -80 && q.X <= Main.screenWidth + 80 && q.Y >= -80 && q.Y <= Main.screenHeight + 80;
    }
    internal static void Reset()
    {
        Array.Clear(Cache, 0, Cache.Length);
        Array.Clear(Pool, 0, Pool.Length);
        cursor = live = 0;
        initialized = soundPlayed = shook = false;
    }
    static void Begin()
    {
        uint now = Main.GameUpdateCount;
        if (initialized && now == tick) return;
        initialized = true;
        tick = now;
        int l = Level;
        draw = l == 0 ? 18 : l == 1 ? 64 : 128;
        particles = Pref.ReduzirFlashes ? 0 : l == 0 ? 2 : l == 1 ? 10 : 22;
        lights = l == 0 ? 0 : l == 1 ? 4 : 9;
        bursts = l == 0 ? 1 : l == 1 ? 2 : 4;
    }
    internal static void Light(Vector2 pos, int k)
    {
        if (Main.dedServ || !Pref.Luzes || Pref.ReduzirFlashes || !Visible(pos)) return;
        Begin();
        if (lights == 0) return;
        lights--;
        Color col = Ink[k];
        float f = Level == 2 ? .00165f : .0011f;
        Lighting.AddLight(pos, col.R * f, col.G * f, col.B * f);
    }
    internal static void Hit(Vector2 pos, int k, bool strong)
    {
        if (Main.dedServ || !Visible(pos)) return;
        Begin();
        if (bursts == 0) return;
        bursts--;
        if (Pref.SomDeImpacto && (!soundPlayed || unchecked(tick - soundTick) >= 7)) {
            SoundEngine.PlaySound(Impact[k], pos);
            soundTick = tick;
            soundPlayed = true;
        }
        if (strong && Pref.Tremor && !Pref.ReduzirFlashes && Level > 0 &&
            (!shook || unchecked(tick - shakeTick) >= 25)) {
            Main.LocalPlayer.GetModPlayer<AstrolabePlayer>().Impact();
            shakeTick = tick;
            shook = true;
        }
        if (!Pool[cursor].Live) live++;
        Pool[cursor] = new Pulse { Position = pos, School = k, Strong = strong, Born = tick, Live = true };
        cursor = (cursor + 1) % Pool.Length;
        int n = Math.Min(particles, Level == 2 ? Points[k] * 2 : Level == 1 ? 4 : 2);
        particles -= n;
        for (int i = 0; i < n; i++) {
            Vector2 vel = Orbit(Tau * i / n + k * .47f) * (i % 2 == 0 ? 2.8f : 1.45f);
            if (k == 1) vel.Y -= 1.25f;
            Dust d = Dust.NewDustPerfect(pos, DustID.TintableDustLighted, vel, 0, Ink[k], .87f);
            d.noGravity = true;
        }
    }

    static void Add(PlayerDrawSet info, Texture2D tex, Vector2 world, Color ink, float angle, float scale)
    {
        if (draw == 0) return;
        draw--;
        info.DrawDataCache.Add(new DrawData(tex, world - Main.screenPosition, null, ink * Opacity, angle,
            new Vector2(tex.Width * .5f, tex.Height * .5f), scale, SpriteEffects.None, 0));
    }
    internal static void Ripples(PlayerDrawSet info)
    {
        if (!Active) return;
        Begin();
        for (int j = 0; j < Pool.Length; j++) {
            ref Pulse p = ref Pool[j];
            if (!p.Live) continue;
            int k = p.School;
            float t = unchecked(tick - p.Born) / (p.Strong ? 17f : 12f);
            if (t >= 1f) { p.Live = false; live--; continue; }
            if (draw == 0 || !Visible(p.Position)) continue;
            float fade = 1 - t, size = (p.Strong ? 1.22f : 1) * (.24f + (1 - fade * fade) * .69f);
            Add(info, Level == 0 ? Halo : Seal(k), p.Position, Ink[k] * (.78f * fade), t * Spin[k] * 22, size);
            if (Level == 0) continue;
            if (!Pref.ReduzirFlashes) Add(info, Glow, p.Position, Core[k] * (.52f * fade * fade), 0, .95f + t);
            if (Level == 2) {
                for (int i = 0; i < Points[k] && draw > 0; i++) {
                    float a = Tau * i / Points[k] - .5f + Spin[k] * 14 * t;
                    Add(info, Shard(k), p.Position + Orbit(a) * (size * 39), Core[k] * fade, a, .55f + .4f * fade);
                }
            }
        }
    }
    internal static void Invoke(PlayerDrawSet info, Player player, int school)
    {
        Begin();
        if (draw == 0 || !Visible(info.Center)) return;
        float progress = 1 - Math.Clamp((float)player.itemAnimation / Math.Max(1, (int)player.itemAnimationMax), 0, 1);
        float rise = (float)Math.Sin(progress * Math.PI);
        float a = (tick % 3600) * Spin[school] * player.direction;
        float r = 23 + rise * 6;
        Vector2 center = info.Center;
        Color col = Ink[school];
        if (Level == 0) {
            Add(info, Rune(school), center + new Vector2(0, -29), col * .86f, 0, .8f);
            return;
        }
        Add(info, Seal(school), center, col * (.42f + .24f * rise), a, r / 32);
        if (Level == 2) Add(info, Halo, center, Core[school] * .46f, -a, (r + 6) / 30);
        int marks = Level == 2 ? Points[school] : 2;
        for (int i = 0; i < marks; i++) {
            float b = i * Tau / marks - a;
            Add(info, Rune(school), center + Orbit(b) * (r + 4), Core[school] * .78f, 0, .59f + rise * .21f);
        }
        if (player.whoAmI == Main.myPlayer) {
            int charge = player.GetModPlayer<AstrolabePlayer>().Charge;
            for (int i = 0; i < charge; i++)
                Add(info, Shard(3), center + new Vector2((i - 1) * 9, -40), Core[3], 1.57f, .5f);
        }
    }

    static void Sprite(Texture2D tex, Vector2 at, Color color, float rotation, float scale)
    {
        if (draw <= 0) return;
        draw--;
        Main.EntitySpriteDraw(tex, at - Main.screenPosition, null, color * Opacity, rotation,
            new Vector2(tex.Width * .5f, tex.Height * .5f), scale, SpriteEffects.None, 0);
    }
    static Vector2 Offset(int k, int index, int age, float angle)
    {
        float v = k switch {
            0 => 4 * (float)Math.Sin(.58f * index + age * .16f),
            1 => -index * .42f,
            2 => (index % 2 == 0 ? 1 : -1) * 2.4f,
            3 => 0,
            4 => 4 * (float)Math.Sin(index * .86f - age * .19f),
            _ => index % 3 == 0 ? 3 : -1
        };
        return k == 1 ? new Vector2(0, v) : Orbit(angle + 1.5708f) * v;
    }
    internal static void Comet(int k, int age, Vector2 origin, Vector2[] path, Vector2 pos, Vector2 velocity)
    {
        if (!Visible(pos) || age == 0) return;
        Begin();
        if (draw <= 0) return;
        int level = Level;
        float a = (float)Math.Atan2(velocity.Y, velocity.X);
        if (level > 0 && age < 15)
            Sprite(Seal(k), origin, Ink[k] * (.74f * (1f - age / 15f)), age * Spin[k], .27f + age * .04f);
        int n = Math.Min(age, level == 0 ? 2 : level == 1 ? 5 : 10);
        for (int i = 1; i <= n && draw > 0; i++) {
            Vector2 v = path[(age - i) % path.Length];
            float f = 1 - i / (n + 1f);
            Sprite(Shard(k), v + Offset(k, i, age, a), Ink[k] * (.12f + .72f * f), a, .39f + .72f * f);
            if (level == 2 && (k == 0 || k == 4) && i % 2 == 0)
                Sprite(Shard(k), v - Offset(k, i, age, a), Core[k] * (.46f * f), a, .61f * f);
        }
        if (level > 0 && !Pref.ReduzirFlashes) Sprite(Glow, pos, Ink[k] * .54f, 0, 1.3f);
        if (level == 2) Sprite(Rune(k), pos + Orbit(a + age * .19f) * 12, Core[k] * .8f, 0, .62f);
    }
    internal static void Wake(int k, int age, Vector2 last, Vector2 older)
    {
        if (Level == 0 || !Visible(last)) return;
        Vector2 diff = last - older;
        if (diff.LengthSquared() < 1 || diff.LengthSquared() > 4096) return;
        Begin();
        float a = (float)Math.Atan2(diff.Y, diff.X);
        int n = Level == 2 ? 4 : 2;
        for (int i = 1; i <= n && draw > 0; i++)
            Sprite(Shard(k), last - diff * (i * .6f) + Offset(k, i, age, a), Ink[k] * (.85f - .16f * i), a, 1 - .13f * i);
    }
}

public sealed class Invocation : PlayerDrawLayer
{
    public override Position GetDefaultPosition() => new BeforeParent(PlayerDrawLayers.Head);
    public override bool GetDefaultVisibility(PlayerDrawSet drawInfo)
    {
        Player p = drawInfo.drawPlayer;
        return (p.whoAmI == Main.myPlayer && ArcFx.Active) || (p.itemAnimation > 0 && Schools.Visual(p.HeldItem) >= 0);
    }
    protected override void Draw(ref PlayerDrawSet drawInfo)
    {
        Player p = drawInfo.drawPlayer;
        if (p.whoAmI == Main.myPlayer) ArcFx.Ripples(drawInfo);
        if (p.itemAnimation <= 0) return;
        int k = Schools.Visual(p.HeldItem);
        if (k >= 0) ArcFx.Invoke(drawInfo, p, k);
    }
}

public sealed class SpellWake : GlobalProjectile
{
    public override bool InstancePerEntity => true;
    public override bool AppliesToEntity(Projectile entity, bool lateInstantiation) =>
        entity.type > 0 && entity.type < ProjectileID.Count;
    int school = -1, age, lastHit;
    Vector2 last, older;
    public override void OnSpawn(Projectile projectile, IEntitySource source)
    {
        school = -1;
        age = 0;
        lastHit = -100;
        if (Main.dedServ || !Preferencias.Current.EfeitosNasArmasOriginais ||
            projectile.owner != Main.myPlayer || !projectile.friendly || projectile.hostile ||
            !projectile.CountsAsClass(DamageClass.Magic) || !EntitySource_ItemUse.Is(source)) return;
        Item item = new EntitySource_ItemUse(source.Pointer).Item;
        if (!Schools.Find(item, out var spell)) return;
        school = spell.School;
        last = older = projectile.Center;
    }
    bool Enabled => school >= 0 && Preferencias.Current.EfeitosNasArmasOriginais;
    public override void PostAI(Projectile projectile)
    {
        if (!Enabled) return;
        older = last;
        last = projectile.Center;
        if (++age % 3 == 1) ArcFx.Light(last, school);
    }
    public override bool PreDraw(Projectile projectile, Player player, ref Color lightColor)
    {
        if (Enabled && age >= 2) ArcFx.Wake(school, age, last, older);
        return true;
    }
    public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
    {
        if (!Enabled || damageDone < 1 || age - lastHit < 6) return;
        lastHit = age;
        ArcFx.Hit(projectile.Center, school, hit.Crit);
    }
    public override void OnKill(Projectile projectile, int timeLeft)
    {
        if (Enabled && age >= 3 && age - lastHit > 6) ArcFx.Hit(projectile.Center, school, false);
    }
}
