using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;

namespace ArcaneAscension;

public sealed class Atlas : ModItem
{
    public override void SetDefaults()
    {
        Item.width = 32;
        Item.height = 36;
        Item.rare = 1;
        Item.useStyle = ItemUseStyleID.HoldUp;
        Item.useTime = Item.useAnimation = 25;
    }
    public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.Wood, 5)
        .AddTile(TileID.WorkBenches).Register();

    // One action for touch users. A changed preset survives a restart.
    public override bool? UseItem(Player player)
    {
        if (Main.dedServ || player.whoAmI != Main.myPlayer) return true;
        var current = Preferencias.Current;
        var next = (Preferencias)current.Clone();
        next.Qualidade = (Perfil)(((int)current.Qualidade + 1) % 3);
        if (current.SaveChanges(next) == ConfigSaveResult.Success)
            Main.NewText("Arcane • " + Label(next.Qualidade), new Color(153, 239, 255));
        return true;
    }
    static string Label(Perfil p) => p == Perfil.Cinematico ? "Cinematográfico" : p.ToString();

    internal readonly record struct Chapter(string Title, string Staff, string Armor, string Relic, string Next);
    internal static Chapter Read()
    {
        if (NPC.downedMoonlord)
            return new("VIII • Oitava", "18 frag. de Nebulosa + 10 barras de Luminita + 3 diamantes",
                "Nebulosa • fragmentos e Luminita no manipulador",
                "Emblema Celestial • Magneto Celestial + Emblema do Vingador",
                "Use o manipulador. Mire na parede para dobrar o tiro.");
        if (NPC.downedAncientCultist)
            return new("VII • Coroa do Vazio", "16 fragmentos de Nebulosa no Manipulador Antigo",
                "Espectral • ectoplasma e clorofita na bigorna avançada",
                "Pêndulo • barras sagradas e almas de luz e noite",
                "Derrube o pilar de Nebulosa e prepare a luta lunar.");
        if (NPC.downedGolemBoss)
            return new("VI • Invasão marciana", "Canhão de Explosão Carregado • disco voador marciano",
                "Espectral • use a máscara para dano ou o capuz para cura",
                "Emblema de Feiticeiro • Parede de Carne",
                "Procure uma sonda nas extremidades e deixe-a fugir.");
        if (NPC.downedPlantBoss)
            return new("VI • Sol de Vidro", "9 ectoplasmas + 7 barras de clorofita + 2 rubis",
                "Espectral • faça barras com ectoplasma na forja avançada",
                "Pêndulo • mantenha o ritmo ao atravessar grupos",
                "Use a bigorna avançada. Entre no Templo da Selva.");
        if (NPC.downedMechBossAny) {
            bool all = NPC.downedMechBoss1 && NPC.downedMechBoss2 && NPC.downedMechBoss3;
            string next = all ? "Quebre um bulbo na Selva subterrânea para chamar Plantera."
                : !NPC.downedMechBoss1 ? "Destruidor • alinhe a lança com os segmentos."
                : !NPC.downedMechBoss2 ? "Gêmeos • a Maré Astral acompanha as curvas."
                : "Esqueletron Alfa • abra espaço para esquivar dos braços.";
            return new("V • Meridiano", "12 barras sagradas + 8 almas de luz na bigorna avançada",
                "Sagrada • escolha o capacete de magia na bigorna avançada",
                "Pêndulo • 8 barras sagradas + 5 de luz + 5 de noite", next);
        }
        if (Main.hardMode)
            return new("IV • Maré Astral", "12 cristais + 7 almas de luz + 3 corais na bigorna",
                "Adamantita ou titânio • escolha a peça de cabeça de magia",
                "Emblema de Feiticeiro • Parede de Carne",
                "Explore o Sagrado subterrâneo. Vença um mecânico.");
        if (NPC.downedBoss3)
            return new("III • Lua Cativa", "1 livro + 18 ossos + 3 estrelas caídas na bigorna",
                "Selva • esporos, ferrões e cipós na bigorna",
                "Flor de Mana • Presente da Natureza + poção de mana na oficina do Goblin",
                "Busque a chave sombria e prepare a luta no Inferno.");
        if (NPC.downedQueenBee)
            return new("II • Colmeia", "Arma de Abelhas • possível recompensa da Abelha Rainha",
                "Selva • esporos, ferrões e cipós na bigorna",
                "Lente de Orvalho • após o Olho, use lentes e um cristal de mana",
                "Fale com o ancião ao anoitecer na entrada da Masmorra.");
        if (NPC.downedBoss2)
            return new("II • Meteorito", "Arma Espacial • 20 barras de meteorito na bigorna",
                "Meteoro • o conjunto torna a Arma Espacial gratuita",
                "Flor de Mana • presente da natureza e poção de mana",
                "Procure uma colmeia ou desafie Esqueletron à noite.");
        if (NPC.downedBoss1)
            return new("II • Ferrão Real", "7 esporos da selva + 5 ferrões + 1 Brilho da Lua na bigorna",
                "Selva • esporos, ferrões e cipós na bigorna",
                "Lente • 2 lentes + 1 cristal de mana + 2 Brilhos da Lua",
                "Vença o Devorador de Mundos ou o Cérebro de Cthulhu.");
        return new("I • Broto Celeste", "12 madeiras + 2 estrelas caídas na bancada",
            "Gemas • seda e gemas no tear para um robe",
            "Faixa de Regeneração • baús de ouro subterrâneos",
            "Aumente a mana com estrelas. Prepare o Olho de Cthulhu.");
    }

    public override void ModifyTooltips(List<TooltipLine> lines)
    {
        Chapter c = Read();
        int n = 0;
        void Say(string msg) => lines.Add(new TooltipLine(Mod, "Arcane" + n++, msg));
        Say(c.Title + "   ·   " + Label(Preferencias.Current.Qualidade));
        Say(c.Staff);
        Say(c.Armor);
        Say(c.Relic);
        Say("→ " + c.Next);
        if (!Main.dedServ && !Main.gameMenu) {
            var p = Main.LocalPlayer;
            var state = p.GetModPlayer<AstrolabePlayer>();
            if (state.Pendant) Say("Pêndulo equipado   ✦   " + state.Charge + " / 3");
            if (state.Lens) Say("Lente equipada   ✦   −12% de custo abaixo de meia mana");
            if (ModLoader.TryGetMod("Split", out _)) Say("Split ativo • ajustes de armas originais são opcionais");
        }
    }
}
