using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace ArcaneAscension;

// A discovery belongs to the character. Never persist a projectile ID or
// a modded item ID, as the loader assigns them again on each startup.
public sealed class Grimoire : ModPlayer
{
    internal static readonly int[] Goals = { 10, 8, 6, 9, 12, 6 };
    internal static readonly string[] Tests = {
        "Acerte no ar, subindo ou caindo.", "Acerte abaixo de meia mana.",
        "Acerte inimigos com magia.", "Acerte a 14 blocos ou mais.",
        "Acerte durante a noite.", "Alterne escolas em até 5 segundos."
    };
    // Keep the first pair available at spawn. Later rites require actual
    // world milestones. Previously learned spells follow the player.
    internal static string Gate(int i) => i switch {
        1 when !NPC.downedBoss1 && !Main.hardMode => "Vença o Olho de Cthulhu.",
        4 when !NPC.downedBoss3 && !Main.hardMode => "Derrote Esqueletron.",
        3 when !NPC.downedMechBossAny && !NPC.downedPlantBoss => "Vença um chefe mecânico.",
        5 when !NPC.downedPlantBoss => "Derrote Plantera.",
        _ => ""
    };
    internal static readonly string[] Hints = {
        "Pule sobre um inimigo e dispare para baixo.",
        "Gaste mana antes de mirar. Evite a poção por um instante.",
        "Faça o Broto e procure geleias durante o dia.",
        "Use uma plataforma alta e recue antes do disparo.",
        "Busque demônios oculares longe dos seus moradores.",
        "Troque entre Broto e uma varinha de fogo ou gelo."
    };
    internal static readonly string[] Arts = {
        "Maré Astral", "Sol de Vidro", "Ferrão Real", "Meridiano", "Lua Cativa", "Coroa do Vazio"
    };
    internal static readonly string[] Powers = {
        "Uma onda crescente varre uma coluna de inimigos.",
        "Uma faísca explode e atinge a área ao redor.",
        "Uma videira atravessa a fila e volta à raiz.",
        "Um raio corta a linha até a primeira parede.",
        "Uma meia-lua volta e pode acertar na volta.",
        "Um vórtice pulsa três vezes no mesmo lugar."
    };
    int[] marks = new int[6];
    int previous = -1, cooldown, memory, weave;
    internal int First { get; private set; } = -1;
    internal int Second { get; private set; } = -1;
    internal int Resonance { get; private set; }
    internal int Known { get; private set; }
    internal int Progress(int i) => marks[i];
    internal bool Learned(int i) => (uint)i < 6 && marks[i] >= Goals[i];
    internal bool Ready => Learned(First) && Learned(Second) && First != Second;
    internal int NextThread => weave % 2 == 0 ? First : Second;
    internal bool Confluence => weave == 3 && Known == 6;
    internal void Advance() => weave = (weave + 1) % 4;

    public override void Initialize()
    {
        marks = new int[6];
        Known = 0;
        First = Second = -1;
        ClearFight();
    }
    public override void SaveData(TagCompound tag)
    {
        tag["rites1"] = (int[])marks.Clone();
        tag["first1"] = First + 1;
        tag["second1"] = Second + 1;
    }
    public override void LoadData(TagCompound tag)
    {
        Initialize();
        var stored = tag.GetIntArray("rites1");
        for (int i = 0; i < Math.Min(6, stored.Length); i++) {
            marks[i] = Math.Clamp(stored[i], 0, Goals[i]);
            if (Learned(i)) Known++;
        }
        int a = tag.GetInt("first1") - 1, b = tag.GetInt("second1") - 1;
        if (Learned(a)) First = a;
        if (Learned(b) && b != First) Second = b;
        FillSlots();
    }
    void FillSlots()
    {
        for (int i = 0; i < 6; i++) {
            if (!Learned(i) || First == i || Second == i) continue;
            if (First < 0) First = i;
            else if (Second < 0) Second = i;
        }
        if (First < 0 && Second >= 0) { First = Second; Second = -1; }
    }
    internal bool Equip(int slot, int id)
    {
        if (!Learned(id) || (slot != 0 && slot != 1) || (slot == 1 && Known < 2)) return false;
        if (slot == 0) {
            if (Second == id) Second = First;
            First = id;
        } else {
            if (First == id) First = Second;
            Second = id;
        }
        weave = Resonance = 0;
        return true;
    }
    void ClearFight() { previous = -1; memory = weave = cooldown = Resonance = 0; }
    public override void UpdateDead() => ClearFight();
    public override void OnEnterWorld() => ClearFight();
    public override void PostUpdate()
    {
        if (cooldown > 0) cooldown--;
        if (memory > 0 && --memory == 0) { previous = -1; Resonance = 0; }
    }

    void Mark(int id)
    {
        if (Learned(id) || Gate(id).Length > 0 || ++marks[id] != Goals[id]) return;
        Known++;
        FillSlots();
        Main.NewText("Selo de " + Schools.Names[id] + " • " + Arts[id] +
            (Known == 2 ? " • Crie seu primeiro Tear!" : Known == 6 ? " • Confluência liberada!" : " • Veja o Atlas"),
            new Color(255, 221, 141));
    }

    // Called only by primary spells and directly attributed vanilla magic.
    // A reflected volley, piercing many targets or a rapid channel cannot
    // complete the trials in one frame. An echo never generates another echo.
    internal void Strike(Projectile shot, NPC target, int school, int damageDone)
    {
        if (Main.dedServ || shot.owner != Main.myPlayer || cooldown > 0 || damageDone <= 0 ||
            target.friendly || target.lifeMax <= 5 || target.type == NPCID.TargetDummy || Player.dead) return;
        cooldown = 18;
        Vector2 delta = target.Center - Player.Center;
        bool swap = previous >= 0 && previous != school;
        if (Known < 6) {
            Mark(2);
            if (Math.Abs(Player.velocity.Y) > .6f) Mark(0);
            if (Player.statMana * 2 < Player.statManaMax2) Mark(1);
            if (delta.LengthSquared() >= 224f * 224f) Mark(3);
            if (!Main.dayTime) Mark(4);
            if (swap) Mark(5);
        }
        previous = school;
        memory = 300;
        if (!Learned(First)) return;
        Resonance += swap ? 2 : 1;
        if (Resonance < 4) return;
        Resonance = 0;
        Vector2 dir = Flow.Unit(delta);
        int damage = Math.Max(1, (int)(Math.Min(shot.damage, damageDone) * .38f * Weaving.Weight(First)));
        Projectile.NewProjectile(shot.GetSource_FromThis(), Player.Center, dir * Weaving.Speed(First),
            Weaving.TypeFor(First), damage, 0f, shot.owner, 0f, 1f);
    }
}

internal static class Weaving
{
    internal static int TypeFor(int school) => school switch {
        0 => ModContent.ProjectileType<TideStar>(), 1 => ModContent.ProjectileType<SunStar>(),
        2 => ModContent.ProjectileType<ThornStar>(), 3 => ModContent.ProjectileType<MeridianStar>(),
        4 => ModContent.ProjectileType<LuneStar>(), _ => ModContent.ProjectileType<VoidStar>()
    };
    internal static float Speed(int school) => school switch {
        0 => 9, 1 => 14, 2 => 13, 3 => 17, 4 => 11, _ => 14
    };
    internal static float Weight(int school) => school switch { 4 => .68f, 5 => .48f, _ => 1f };
    internal static string Name(int i) => i < 0 ? "vazio" : Schools.Names[i];
}

// The three looms reuse the six actual spells. Level and mana are fixed at
// crafting time, so taking a trained character to a new world does not
// automatically hand a starter weapon endgame stats.
public abstract class Loom : Wand
{
    public override bool CanUseItem(Player player)
    {
        if (player.whoAmI != Main.myPlayer) return true;
        if (player.GetModPlayer<Grimoire>().Ready) return true;
        if (player.releaseUseItem) Main.NewText("Complete duas provas no Atlas para tecer.", new Color(255, 211, 139));
        return false;
    }
    public override void ModifyTooltips(List<TooltipLine> lines)
    {
        if (Main.dedServ || Main.gameMenu) return;
        var g = Main.LocalPlayer.GetModPlayer<Grimoire>();
        string s = !g.Ready ? "Desperte dois selos nas Provas do Atlas." :
            Weaving.Name(g.First) + " + " + Weaving.Name(g.Second) + "   •   " +
            (g.Confluence ? "Confluência" : "A seguir: " + Grimoire.Arts[g.NextThread]);
        lines.Add(new TooltipLine(Mod, "Thread", s));
    }
    public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position,
        Vector2 velocity, int type, int damage, float knockback)
    {
        if (Main.dedServ || player.whoAmI != Main.myPlayer) return false;
        var g = player.GetModPlayer<Grimoire>();
        if (!g.Ready) return false;
        Vector2 dir = Flow.Unit(velocity);
        void Cast(int id, float scale) => Projectile.NewProjectile(source, position, dir * Weaving.Speed(id),
            Weaving.TypeFor(id), Math.Max(1, (int)(damage * scale * Weaving.Weight(id))), knockback, player.whoAmI);
        if (g.Confluence) { Cast(g.Second, .64f); Cast(g.First, .64f); }
        else Cast(g.NextThread, 1f);
        g.Advance();
        return false;
    }
}
public sealed class RainLoom : Loom
{
    public override void SetDefaults() => Init<SproutStar>(0, 22, 8, 29, 12, 2);
    public override void AddRecipes() => Workshop.Register(CreateRecipe(), 10);
}
public sealed class DawnLoom : Loom
{
    public override void SetDefaults() => Init<SproutStar>(3, 54, 12, 22, 12, 5);
    public override void AddRecipes() => Workshop.Register(CreateRecipe(), 11);
}
public sealed class ZenithLoom : Loom
{
    public override void SetDefaults() => Init<SproutStar>(5, 118, 17, 17, 12, 10);
    public override void AddRecipes() => Workshop.Register(CreateRecipe(), 12);
}
