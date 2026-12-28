using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;

namespace ArcaneAscension;

internal static partial class ArcFx
{
    static readonly string[] Strips = {
        "Art/Bud", "Art/Vine", "Art/Lune", "Art/Tide", "Art/Ray",
        "Art/Ember", "Art/Well", "Art/Prism", "Art/Nova"
    };
    // The base frame communicates damage. It never competes with trails,
    // a particle or the previous player's draw calls for the effect budget.
    static void Frame(int index, int frame, Vector2 pos, float angle, float sx, float sy, float alpha = 1)
    {
        Texture2D sheet = Tex(20 + index, Strips[index]);
        int h = sheet.Height / 8;
        Rectangle part = new Rectangle(0, (frame & 7) * h, sheet.Width, h);
        Main.EntitySpriteDraw(sheet, pos - Main.screenPosition, part, Color.White * alpha, angle,
            new Vector2(sheet.Width * .5f, h * .5f), new Vector2(sx, sy), SpriteEffects.None, 0);
    }
    static void Ribbon(int index, Vector2 start, Vector2 end, int frame, float width, float light)
    {
        Vector2 v = end - start;
        float length = MathF.Sqrt(v.LengthSquared());
        if (length < 1) return;
        Frame(index, frame, (end + start) * .5f, Flow.Angle(v), length / (index == 4 ? 256 : 176), width, light);
    }

    internal static void Spell(int kind, int school, int variant, int age, int phase, Vector2 origin,
        Vector2 axis, Vector2 end, float radius, Vector2[]? trace, Vector2 pos, Vector2 velocity)
    {
        if (kind != 4 && !Visible(pos) && !(kind == 1 && Visible(origin))) return;
        Begin();
        bool calm = Pref.ReduzirFlashes;
        float alpha = calm ? .73f : 1f;
        float spin = age * .13f;
        float a = Flow.Angle(velocity);
        float scale = variant >= 2 ? .61f : variant == 1 ? .79f : 1;
        int frame = age / (calm ? 4 : 2);
        int level = Level;

        if (trace != null && age > 1 && level > 0 && !(phase > 0 && kind is 5 or 6)) {
            int steps = Math.Min(age - 1, level == 1 ? 4 : 10);
            for (int i = steps; i >= 1 && draw > 0; i--) {
                Vector2 earlier = trace[(age - 1 - i) % trace.Length];
                Vector2 next = trace[(age - i) % trace.Length];
                Vector2 v = next - earlier;
                float weight = (steps + 1 - i) / (steps + 1f);
                if (v.LengthSquared() < .1f) continue;
                float rot = Flow.Angle(v);
                if (kind == 2 && i % 3 == 0) {
                    draw--;
                    Frame(2, frame - i / 2, earlier, rot + 3.14f, .8f, .8f, .32f * weight * Opacity);
                } else if (kind == 7) {
                    for (int j = -1; j <= 1 && draw > 0; j++) {
                        Vector2 strand = earlier + Flow.Side(Flow.Unit(v)) * (j * (1.5f + .4f * i));
                        Sprite(Shard(3), strand, Ink[j < 0 ? 4 : j == 0 ? 5 : 3] * (.76f * weight), rot, 1.25f * scale);
                    }
                } else {
                    Vector2 offset = Offset(school, i, age, rot);
                    Sprite(Shard(school), earlier + offset, Ink[school] * (.72f * weight), rot, (.55f + weight) * scale);
                }
            }
        }
        if (level > 0 && !calm && draw > 0) {
            if (kind == 4 && age >= 8) Sprite(Glow, end, Ink[school] * .7f, 0, 1.7f);
            else if (kind != 1) Sprite(Glow, pos, Ink[school] * .52f, 0, phase != 0 && kind is 5 or 6 ? 3 : 1.45f);
        }
        switch (kind) {
            case 0: Frame(0, frame, pos, a, .77f * scale, .77f * scale, alpha); break;
            case 1:
                Ribbon(1, origin, pos, frame, .85f, alpha);
                break;
            case 2: Frame(2, frame, pos, a + MathF.PI, .82f * scale, .82f * scale, alpha); break;
            case 3:
                Frame(3, frame, pos, Flow.Angle(axis), .84f, radius / 45, alpha);
                if (level == 2 && draw > 0) {
                    draw--;
                    Frame(3, frame - 2, pos - axis * 14, Flow.Angle(axis), .72f, radius / 54, .37f * Opacity);
                }
                break;
            case 4:
                float thickness = age < 8 ? .12f : age <= 13 ? (calm ? .59f : 1f) : .45f;
                float power = age < 8 ? .54f : age <= 13 ? 1 : Math.Max(0, (18 - age) / 6f);
                Ribbon(4, origin, end, age, thickness, power * alpha);
                if (level > 0) Sprite(Seal(3), origin, Core[3] * power, -spin, age < 8 ? age * .06f : .47f);
                break;
            case 5:
                if (phase == 0) Frame(5, frame, pos, a, scale, scale, alpha);
                else {
                    float bloom = radius / 44f;
                    Frame(8, frame, pos, phase * .045f, bloom, bloom, alpha * Math.Min(1f, (15 - phase) * .18f));
                }
                break;
            case 6:
                float size = phase == 0 ? .35f * scale : radius / 47;
                float pulse = phase == 0 ? 1 : .88f - .23f * MathF.Sin((phase - 1) * .17f);
                Frame(6, frame, pos, -.31f + .15f * MathF.Sin(spin), size, size, alpha * Math.Min(1f, pulse));
                if (phase > 0 && level > 0) Sprite(Halo, pos, Core[4] * .6f, spin, 1.5f - .045f * ((phase-1)%19));
                break;
            case 7: Frame(7, frame, pos, a, scale, scale, alpha); break;
        }
    }
}
