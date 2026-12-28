using System;
using System.ComponentModel;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;

namespace ArcaneAscension;

public sealed class ArcaneAscension : Mod
{
    public override void Unload() => ArcFx.Reset();
}

public enum Perfil { Leve, Equilibrado, Cinematico }

public sealed class Preferencias : ModConfig
{
    public override ConfigScope Mode => ConfigScope.ClientSide;
    [DefaultValue(Perfil.Equilibrado)] public Perfil Qualidade = Perfil.Equilibrado;
    [DefaultValue(false)] public bool ReduzirFlashes;
    [DefaultValue(false)] public bool Tremor;
    [DefaultValue(true)] public bool SomDeImpacto = true;
    [DefaultValue(true)] public bool Luzes = true;
    [DefaultValue(true)] public bool EfeitosNasArmasOriginais = true;
    internal static Preferencias Current => ModContent.GetInstance<Preferencias>();
}

// The server owns gameplay. A client can mute its visuals independently.
public sealed class Regras : ModConfig
{
    public override ConfigScope Mode => ConfigScope.ServerSide;
    [DefaultValue(true)] public bool AjustarArmasOriginais = true;
}

// No stored world or save data. The pulse is built only on paid casts.
public sealed class AstrolabePlayer : ModPlayer
{
    internal bool Lens, Pendant;
    int charge, window, cooldown;
    int shake;
    internal int Charge => charge;
    public override void ResetEffects() { Lens = Pendant = false; }
    public override void OnEnterWorld() => Clear();
    public override void UpdateDead() => Clear();
    void Clear() { charge = window = cooldown = shake = 0; }

    public override void OnConsumeMana(Item item, int manaConsumed)
    {
        if (!Pendant || manaConsumed < 1 || cooldown > 0 || !Schools.Focused(item)) return;
        cooldown = 14;
        window = 150;
        if (charge < 3) charge++;
    }

    public override void PostUpdate()
    {
        if (cooldown > 0) cooldown--;
        if (!Pendant || window <= 0) charge = 0;
        else if (--window == 0) charge = 0;
        if (shake > 0) shake--;
    }

    public override void ModifyManaCost(Item item, ref float reduce, ref float mult)
    {
        if (Lens && Player.statMana < Player.statManaMax2 / 2 && Schools.Focused(item))
            mult *= .88f;
    }

    public override void ModifyWeaponDamage(Item item, ref StatModifier damage)
    {
        if (Pendant && charge > 0 && Schools.Focused(item)) damage *= 1f + .02f * charge;
    }

    internal void Impact() { if (shake == 0) shake = 5; }
    public override void ModifyScreenPosition()
    {
        if (shake == 0 || !Preferencias.Current.Tremor || Preferencias.Current.ReduzirFlashes ||
            Preferencias.Current.Qualidade == Perfil.Leve) return;
        // No accumulated camera offset or random calls to gameplay RNG.
        Main.screenPosition += new Vector2((shake % 2 == 0 ? -1 : 1) * shake * .35f, 0);
    }
}
