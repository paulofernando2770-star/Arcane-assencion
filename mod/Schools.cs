using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ArcaneAscension;

internal static class Schools
{
    internal readonly record struct Spell(int School, int Damage, int Speed, int Save);
    static readonly Dictionary<int, Spell> Book = new();
    internal static readonly string[] Names = { "Maré", "Brasa", "Bosque", "Aurora", "Eclipse", "Éter" };

    static void Row(int school, int damage, int speed, int save, params int[] ids)
    {
        foreach (int id in ids) Book.Add(id, new Spell(school, damage, speed, save));
    }

    static Schools()
    {
        // Damage, use speed and mana saved in percent. Leave channels, clouds,
        // beams, debuffs and remotely guided spells on their original clock.
        Row(1, 9, 5, 6, ItemID.WandofSparking);
        Row(0, 7, 4, 5, ItemID.WandofFrosting);
        Row(4, 8, 4, 8, ItemID.AmethystStaff);
        Row(3, 8, 4, 8, ItemID.TopazStaff);
        Row(0, 6, 3, 6, ItemID.SapphireStaff);
        Row(2, 6, 3, 6, ItemID.EmeraldStaff);
        Row(1, 5, 2, 5, ItemID.RubyStaff);
        Row(3, 4, 2, 5, ItemID.DiamondStaff, ItemID.AmberStaff);
        Row(5, 5, 2, 6, ItemID.ThunderStaff);
        Row(2, 4, 0, 5, ItemID.Vilethorn);
        Row(3, 3, 2, 6, ItemID.BeeGun);
        Row(1, 2, 0, 4, ItemID.CrimsonRod);
        Row(5, 3, 0, 0, ItemID.SpaceGun);
        Row(0, 4, 0, 7, ItemID.MagicMissile);
        Row(0, 3, 0, 5, ItemID.WaterBolt, ItemID.AquaScepter, ItemID.WeatherPain);
        Row(4, 5, 2, 6, ItemID.BookofSkulls);
        Row(4, 2, 0, 3, ItemID.DemonScythe, ItemID.ZapinatorGray);
        Row(1, 4, 0, 6, ItemID.Flamelash);
        Row(1, 6, 3, 5, ItemID.FlowerofFire);

        Row(5, 6, 3, 5, ItemID.LaserRifle, ItemID.MagicDagger);
        Row(0, 6, 3, 5, ItemID.FrostStaff, ItemID.FlowerofFrost);
        Row(0, 3, 0, 4, ItemID.NimbusRod, ItemID.CrystalSerpent);
        Row(0, 0, 0, 5, ItemID.IceRod);
        Row(2, 4, 2, 5, ItemID.PoisonStaff, ItemID.CursedFlames);
        Row(3, 1, 0, 3, ItemID.GoldenShower);
        Row(5, 3, 0, 4, ItemID.CrystalStorm, ItemID.SkyFracture, ItemID.MagicalHarp);
        Row(1, 2, 0, 4, ItemID.MeteorStaff, ItemID.ZapinatorOrange);
        Row(4, 4, 0, 5, ItemID.SpiritFlame, ItemID.UnholyTrident, ItemID.ShadowFlameHexDoll);
        Row(4, 3, 0, 4, ItemID.MedusaHead, ItemID.SharpTears);
        Row(4, 0, 0, 3, ItemID.SoulDrain);
        Row(3, 3, 0, 4, ItemID.RainbowRod, ItemID.CrystalVileShard);
        Row(2, 3, 0, 5, ItemID.ClingerStaff, ItemID.VenomStaff);
        Row(2, 5, 2, 5, ItemID.LeafBlower, ItemID.NettleBurst, ItemID.WaspGun);
        Row(0, 3, 0, 4, ItemID.SpectreStaff, ItemID.BlizzardStaff, ItemID.BookStaff);
        Row(4, 4, 2, 4, ItemID.ShadowbeamStaff, ItemID.BatScepter);
        Row(1, 3, 0, 4, ItemID.InfernoFork, ItemID.HeatRay);
        Row(5, 2, 0, 3, ItemID.MagnetSphere, ItemID.RainbowGun);
        Row(2, 4, 1, 4, ItemID.ToxicFlask);
        Row(3, 4, 0, 5, ItemID.StaffofEarth, ItemID.PrincessWeapon);
        Row(5, 2, 0, 4, ItemID.LaserMachinegun, ItemID.ChargedBlasterCannon);
        Row(2, 2, 0, 3, ItemID.Razorpine);
        Row(0, 1, 0, 3, ItemID.RazorbladeTyphoon, ItemID.BubbleGun);
        Row(1, 0, 0, 3, ItemID.ApprenticeStaffT3);
        Row(3, 1, 0, 3, ItemID.FairyQueenMagicItem, ItemID.SparkleGuitar);
        Row(4, 1, 0, 3, ItemID.NebulaBlaze, ItemID.NebulaArcanum);
        Row(5, 0, 0, 2, ItemID.LastPrism, ItemID.LunarFlareBook);
    }

    internal static bool Find(Item item, out Spell spell)
    {
        spell = default;
        return !item.IsNull && item.type > 0 && item.type < ItemID.Count &&
            Book.TryGetValue(item.type, out spell) && item.CountsAsClass(DamageClass.Magic);
    }
    internal static bool Focused(Item item) => !item.IsNull &&
        (item.ModItem is Wand || (ModContent.GetInstance<Regras>().AjustarArmasOriginais && Find(item, out _)));
    internal static int Visual(Item item)
    {
        if (item.IsNull) return -1;
        if (item.ModItem is Wand wand) return wand.School;
        return Preferencias.Current.EfeitosNasArmasOriginais && Find(item, out var s) ? s.School : -1;
    }
}

public sealed class ManaTuning : GlobalItem
{
    static bool Enabled => ModContent.GetInstance<Regras>().AjustarArmasOriginais;
    public override void ModifyManaCost(Item item, Player player, ref float reduce, ref float mult)
    {
        if (Enabled && Schools.Find(item, out var s)) mult *= 1f - s.Save * .01f;
    }
    public override void ModifyWeaponDamage(Item item, Player player, ref StatModifier damage)
    {
        if (Enabled && Schools.Find(item, out var s)) damage *= 1f + s.Damage * .01f;
    }
    public override float UseSpeedMultiplier(Item item, Player player) =>
        Enabled && Schools.Find(item, out var s) ? 1f + s.Speed * .01f : 1f;

    public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
    {
        if (!Schools.Find(item, out var s) || (!Enabled && !Preferencias.Current.EfeitosNasArmasOriginais)) return;
        string text = "✦ " + Schools.Names[s.School];
        if (Enabled) {
            if (s.Damage > 0) text += "  +" + s.Damage + "% dano";
            if (s.Speed > 0) text += "  +" + s.Speed + "% uso";
            if (s.Save > 0) text += "  −" + s.Save + "% mana";
        }
        tooltips.Add(new TooltipLine(Mod, "ArcaneStats", text));
    }
}
