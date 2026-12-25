using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ArcaneAscension;

internal static class Flow
{
    internal static Vector2 Unit(Vector2 v)
    {
        float sq = v.LengthSquared();
        return sq > .0001f ? v * (1f / MathF.Sqrt(sq)) : new Vector2(1, 0);
    }
    internal static Vector2 Turn(Vector2 v, float a)
    {
        float c = MathF.Cos(a), s = MathF.Sin(a);
        return new Vector2(c * v.X - s * v.Y, s * v.X + c * v.Y);
    }
    internal static Vector2 Side(Vector2 v) => new Vector2(-v.Y, v.X);
    internal static float Angle(Vector2 v) => MathF.Atan2(v.Y, v.X);
    internal static bool Clear(Vector2 a, Vector2 b) => Collision.CanHitLine(a, 1, 1, b, 1, 1);
    internal static float Reach(Vector2 start, Vector2 dir, float limit)
    {
        if (Clear(start, start + dir * limit)) return limit;
        float lo = 0, hi = limit;
        for (int i = 0; i < 9; i++) {
            float middle = (lo + hi) * .5f;
            if (Clear(start, start + dir * middle)) lo = middle;
            else hi = middle;
        }
        return lo;
    }
    internal static bool Through(Vector2 start, Vector2 end, float width, Rectangle box)
    {
        float point = 0;
        return Collision.CheckAABBvLineCollision(new Vector2(box.X, box.Y),
            new Vector2(box.Width, box.Height), start, end, width, ref point);
    }
    internal static bool Disk(Vector2 pos, float radius, Rectangle box)
    {
        Vector2 nearest = new Vector2(Math.Clamp(pos.X, box.X, box.X + box.Width),
            Math.Clamp(pos.Y, box.Y, box.Y + box.Height));
        return Vector2.DistanceSquared(pos, nearest) <= radius * radius && Clear(pos, nearest);
    }
}

// ai[0] is the projectile's phase (or number of bounces). ai[1] labels
// 0 primary, 1 echo, 2/3 lateral offspring. Only the owner creates children.
public abstract class Sigil : ModProjectile
{
    protected abstract int Kind { get; }
    static readonly int[] Pierce = { 1, 3, -1, 4, 5, -1, -1, 4 };
    static readonly int[] Duration = { 68, 40, 75, 58, 18, 50, 76, 82 };
    static readonly int[] Signs = { 2, 2, 4, 0, 3, 1, 4, 5 };
    int School => Signs[Kind];
    int age, lastHit = -100;
    Vector2 origin, axis, end;
    Vector2[]? trace;
    int Phase => (int)Projectile.ai[0];
    int Variant => (int)Projectile.ai[1];
    internal float Radius => Kind switch {
        3 => Math.Min(45, 11 + age * 1.35f),
        5 when Phase > 0 => Math.Min(68, 6 + Phase * 8),
        6 when Phase > 0 => 48 + (Phase - 1) % 19 * 1.2f,
        _ => 0
    };
    internal Vector2 End => end;
    internal int Age => age;
    public override void SetStaticDefaults()
    {
        if (Kind == 6) ProjectileID.Sets.CultistIsResistantTo[Type] = true;
    }
    public override void SetDefaults()
    {
        Projectile.width = Projectile.height = Kind == 2 ? 24 : Kind == 3 ? 16 : 12;
        Projectile.aiStyle = -1;
        Projectile.friendly = true;
        Projectile.tileCollide = Kind != 4;
        Projectile.DamageType = DamageClass.Magic;
        Projectile.timeLeft = Duration[Kind];
        Projectile.penetrate = Pierce[Kind];
        Projectile.usesLocalNPCImmunity = true;
        Projectile.localNPCHitCooldown = Kind == 2 ? 23 : Kind == 6 ? 18 : -1;
        age = 0;
        lastHit = -100;
        trace = null;
    }
    public override bool ShouldUpdatePosition() => Kind != 4;
    public override bool? CanDamage()
    {
        if (Kind == 4) return age >= 8 && age <= 13 && Vector2.DistanceSquared(origin, end) > 4;
        if (Kind == 6 && Phase != 0) return (Phase - 1) % 19 < 2;
        if (Kind == 5 && Phase > 9) return false;
        return null;
    }
    public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
    {
        if (Kind == 4) return CanDamage() == true && Flow.Through(origin, end, 11, targetHitbox);
        Vector2 mid = Projectile.Center;
        if (Kind == 1) return Flow.Through(origin, mid, 11, targetHitbox);
        if (Kind == 3) {
            Vector2 half = Flow.Side(axis) * Radius;
            return Flow.Through(mid - half, mid + half, 15, targetHitbox) && Flow.Disk(mid, Radius + 9, targetHitbox);
        }
        if (Kind is 5 or 6 && Phase > 0) return Flow.Disk(mid, Radius, targetHitbox);
        if (Kind == 7 && age > 0) return Flow.Through(mid - Projectile.velocity, mid, 11, targetHitbox);
        return null;
    }

    void Fork(float spread, float factor)
    {
        if (Variant != 0 || Main.dedServ || Projectile.owner != Main.myPlayer) return;
        for (int i = 0; i < 2; i++) {
            Vector2 v = Flow.Turn(Projectile.velocity, i == 0 ? spread : -spread);
            Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, v, Type,
                Math.Max(1, (int)(Projectile.damage * factor)), 0f, Projectile.owner, 0f, i + 2);
        }
    }
    void Bloom()
    {
        if (Phase > 0) return;
        Projectile.ai[0] = 1;
        Projectile.velocity = Vector2.Zero;
        Projectile.tileCollide = false;
        Projectile.timeLeft = Kind == 5 ? 14 : 49;
        Projectile.netUpdate = true;
        ArcFx.Hit(Projectile.Center, School, false);
        lastHit = age;
    }
    void Seek(Vector2 pos)
    {
        float best = 240 * 240;
        Vector2 to = Vector2.Zero;
        for (int i = 0; i < Main.maxNPCs; i++) {
            NPC enemy = Main.npc[i];
            if (enemy.IsNull || !enemy.active) continue;
            float d = Vector2.DistanceSquared(pos, enemy.Center);
            if (d >= best || !enemy.CanBeChasedBy() || !Flow.Clear(pos, enemy.Center)) continue;
            best = d;
            to = enemy.Center - pos;
        }
        if (best < 32 * 32) { Bloom(); return; }
        if (best < 240 * 240) {
            float diff = Flow.Angle(to) - Flow.Angle(Projectile.velocity);
            Projectile.velocity = Flow.Turn(Projectile.velocity,
                Math.Clamp(MathF.Atan2(MathF.Sin(diff), MathF.Cos(diff)), -.52f, .52f));
        }
    }
    public override void AI()
    {
        Vector2 pos = Projectile.Center;
        if (age == 0) {
            origin = pos;
            axis = Flow.Unit(Projectile.velocity);
            if (Variant >= 2) {
                Projectile.timeLeft = 27;
                Projectile.penetrate = 1;
            }
        }
        age++;
        switch (Kind) {
            case 0: // Bud opens into a fan. Two shoots curl in opposite directions.
                if (Variant >= 2) {
                    Projectile.velocity = Flow.Turn(Projectile.velocity, MathF.Sin(age * .28f) * (Variant == 2 ? .047f : -.047f));
                } else {
                    if (age <= 20) Projectile.velocity *= 1.025f;
                    if (age == 12) Fork(.31f, .46f);
                }
                break;
            case 1: // Thorn line stays rooted at the cast point, then retracts.
                if (age == 18) Projectile.velocity = Vector2.Zero;
                if (age >= 22 || Phase != 0) {
                    if (Vector2.DistanceSquared(origin, pos) <= 16 * 16) { Projectile.Kill(); return; }
                    Projectile.velocity = Flow.Unit(origin - pos) * 16;
                }
                break;
            case 2: // Crescent returns to a moving caster, not to a stored screen coordinate.
                if (age < 22 && Phase == 0)
                    Projectile.velocity = Flow.Turn(Projectile.velocity, .021f);
                else {
                    Vector2 home = origin;
                    if ((uint)Projectile.owner < Main.maxPlayers) {
                        Player p = Main.player[Projectile.owner];
                        if (p.active && !p.dead) home = p.Center;
                    }
                    if (Vector2.DistanceSquared(home, pos) < 17 * 17) { Projectile.Kill(); return; }
                    Projectile.velocity = Flow.Unit(home - pos) * 14;
                }
                break;
            case 3: // Wave front, not a single point.
                if (age < 22) Projectile.velocity *= 1.02f;
                break;
            case 4: // Warn first, then fire. Recheck obstruction at ignition.
                if (age == 1 || age == 8) end = origin + axis * Flow.Reach(origin, axis, 650);
                break;
            case 5: // Lobbed solar charge becomes a growing blast.
                if (Phase > 0) Projectile.ai[0]++;
                else if (age >= 32) Bloom();
                else Projectile.velocity += new Vector2(0, .23f);
                break;
            case 6: // Anchor a well on contact. Three separate pulses.
                if (Phase > 0) {
                    Projectile.ai[0]++;
                    if ((Phase - 1) % 19 == 0) ArcFx.Hit(pos, School, false);
                } else if (age >= 21) Bloom();
                else if (age % 4 == 1) Seek(pos);
                break;
            case 7:
                if (Variant >= 2) Projectile.velocity = Flow.Turn(Projectile.velocity, Variant == 2 ? .014f : -.014f);
                break;
        }
        if (Main.dedServ) return;
        if (Kind is 0 or 2 or 5 or 6 or 7) {
            trace ??= new Vector2[12];
            trace[(age - 1) % trace.Length] = pos;
        }
        if (age % 2 == 0) ArcFx.Light(pos, School);
    }

    public override bool OnTileCollide(Vector2 oldVelocity)
    {
        if (Kind is 5 or 6) { Bloom(); return false; }
        if (Kind is 1 or 2 && Phase == 0) {
            Projectile.ai[0] = 1;
            Projectile.velocity = Vector2.Zero;
            Projectile.netUpdate = true;
            return false;
        }
        if (Kind != 7 || Phase > 0 || Variant >= 2) return true;
        Vector2 v = Projectile.velocity;
        bool x = oldVelocity.X != v.X, y = oldVelocity.Y != v.Y;
        if (!x && !y) return true;
        Projectile.ai[0] = 1;
        Projectile.velocity = new Vector2(x ? -oldVelocity.X : oldVelocity.X, y ? -oldVelocity.Y : oldVelocity.Y);
        Projectile.netUpdate = true;
        Fork(.47f, .33f);
        ArcFx.Hit(Projectile.Center, School, false);
        lastHit = age;
        return false;
    }
    public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
    {
        if (damageDone <= 0) return;
        if (Variant == 0 && Projectile.owner == Main.myPlayer && !Main.dedServ)
            Main.LocalPlayer.GetModPlayer<Grimoire>().Strike(Projectile, target, School, damageDone);
        if (Kind is 5 or 6 && Phase == 0) { Bloom(); return; }
        if (age - lastHit < 3) return;
        lastHit = age;
        ArcFx.Hit(target.Center, School, Projectile.owner == Main.myPlayer && (hit.Crit || Kind == 7));
    }
    public override bool PreDraw(Player player, ref Color lightColor)
    {
        ArcFx.Spell(Kind, School, Variant, age, Phase, origin, axis, end, Radius, trace, Projectile.Center, Projectile.velocity);
        return false;
    }
    public override void OnKill(int timeLeft)
    {
        if (Kind != 4 && age - lastHit > 3) ArcFx.Hit(Projectile.Center, School, false);
    }
}
