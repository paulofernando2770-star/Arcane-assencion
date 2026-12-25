using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ArcaneAscension;

// One source of truth for ingredient counts, required stations, world
// conditions and the Atlas. Resolve modded ingredient IDs only after loading.
internal static class Workshop
{
    internal readonly record struct Part(int Id, int Need, string Name, string Where)
    {
        internal int Type => Id switch {
            -1 => ModContent.ItemType<RainLoom>(), -2 => ModContent.ItemType<DawnLoom>(), _ => Id
        };
        internal int Count(Player p)
        {
            int qty = 0, type = Type;
            var bag = p.inventory;
            for (int i = 0; i < Math.Min(58, bag.Length); i++) {
                var it = bag[i];
                if (!it.IsNull && it.type == type) qty += it.stack;
            }
            return qty;
        }
    }
    internal sealed record Plan(string Icon, string Title, string Move, int Tile, string Gate, params Part[] Parts)
    {
        internal string Station => Tile == TileID.Anvils ? "Bigorna de ferro ou chumbo" :
            Tile == TileID.WorkBenches ? "Bancada de trabalho" :
            Tile == TileID.MythrilAnvil ? "Bigorna de mithril ou oricalco" : "Manipulador Antigo";
    }
    internal static Condition? GateFor(int i) => i switch {
        2 => Condition.DownedSkeletron, 3 or 11 => Condition.Hardmode,
        4 or 9 => Condition.DownedMechBossAny, 5 => Condition.DownedPlantera,
        6 or 12 => Condition.DownedCultist, 7 => Condition.DownedMoonLord,
        8 => Condition.DownedEyeOfCthulhu, _ => null
    };
    internal static readonly Plan[] Plans = {
        new("Sprout", "Broto Celeste", "Recue para abrir o leque antes do impacto.", TileID.WorkBenches, "",
            new(ItemID.Wood,12,"Madeira","Corte árvores da floresta."),
            new(ItemID.FallenStar,2,"Estrela caída","Recolha à noite antes do amanhecer.")),
        new("Thorn","Ferrão Real","A videira perfura até três e recua.", TileID.Anvils, "",
            new(ItemID.JungleSpores,7,"Esporo da Selva","Luzes verdes na Selva subterrânea."),
            new(ItemID.Stinger,5,"Ferrão","Vespas e limos da Selva."),
            new(ItemID.Moonglow,1,"Brilho da Lua","Planta da Selva que floresce à noite.")),
        new("Lune","Lua Cativa","Mova-se para guiar o golpe de volta.", TileID.Anvils, "Derrote Esqueletron.",
            new(ItemID.Book,1,"Livro","Prateleiras da Masmorra."),
            new(ItemID.Bone,18,"Osso","Esqueletos da Masmorra."),
            new(ItemID.FallenStar,3,"Estrela caída","Recolha à noite na superfície.")),
        new("Tide","Maré Astral","A onda se alarga. Mire entre alvos.", TileID.Anvils,"Vença a Parede de Carne.",
            new(ItemID.CrystalShard,12,"Fragmento de cristal","Quebre cristais no Sagrado subterrâneo."),
            new(ItemID.SoulofLight,7,"Alma da Luz","Inimigos no Sagrado nas cavernas."),
            new(ItemID.Coral,3,"Coral","Procure no fundo do oceano.")),
        new("Meridian","Meridiano","O fio avisa. O raio atravessa até cinco.", TileID.MythrilAnvil,"Derrote um mecânico.",
            new(ItemID.HallowedBar,12,"Barra Sagrada","Derrote chefes mecânicos."),
            new(ItemID.SoulofLight,8,"Alma da Luz","Inimigos nas cavernas do Sagrado.")),
        new("Sun","Sol de Vidro","Lance por cima e detone no chão.", TileID.MythrilAnvil,"Derrote Plantera.",
            new(ItemID.Ectoplasm,9,"Ectoplasma","Espíritos da Masmorra após Plantera."),
            new(ItemID.ChlorophyteBar,7,"Barra de Clorofita","Minere na Selva. Use a forja avançada."),
            new(ItemID.Ruby,2,"Rubi","Veios de gemas nas cavernas.")),
        new("Void","Coroa do Vazio","Prenda a área com três pulsações.", TileID.LunarCraftingStation,"Vença o Cultista.",
            new Part(ItemID.FragmentNebula,16,"Fragmento de Nebulosa","Derrube o pilar de Nebulosa.")),
        new("Octave","Oitava","Use o ricochete para abrir três feixes.", TileID.LunarCraftingStation,"Vença o Senhor da Lua.",
            new(ItemID.FragmentNebula,18,"Fragmento de Nebulosa","Derrube o pilar de Nebulosa."),
            new(ItemID.LunarBar,10,"Barra de Luminita","Refine o minério do Senhor da Lua."),
            new(ItemID.Diamond,3,"Diamante","Veios de gemas nas cavernas.")),
        new("DewLens","Lente de Orvalho","Economize 12% se cair abaixo de meia mana.",TileID.Anvils,"Vença o Olho de Cthulhu.",
            new(ItemID.Lens,2,"Lente","Olhos demoníacos durante a noite."),
            new(ItemID.ManaCrystal,1,"Cristal de Mana","Combine cinco estrelas caídas."),
            new(ItemID.Moonglow,2,"Brilho da Lua","Erva da Selva. Floresce à noite.")),
        new("Pendulum","Pêndulo do Meridiano","Até 3 marcas de 2% de dano por 2,5 s.",TileID.MythrilAnvil,"Vença um mecânico.",
            new(ItemID.HallowedBar,8,"Barra Sagrada","Derrote um chefe mecânico."),
            new(ItemID.SoulofLight,5,"Alma da Luz","Cavernas do Sagrado."),
            new(ItemID.SoulofNight,5,"Alma da Noite","Cavernas do Carmim ou Corrupção.")),
        new("RainLoom","Tear da Chuva","Desperte dois selos para tecer.",TileID.Anvils,"",
            new(ItemID.Sapphire,3,"Safira","Garimpe veios azuis nas cavernas."),
            new(ItemID.FallenStar,4,"Estrela caída","Procure na superfície à noite."),
            new(ItemID.Wood,10,"Madeira","Corte árvores da floresta.")),
        new("DawnLoom","Tear da Alvorada","Melhoria do Tear para o Hardmode.",TileID.MythrilAnvil,"Vença a Parede de Carne.",
            new(-1,1,"Tear da Chuva","Veja a página anterior da Forja."),
            new(ItemID.CrystalShard,12,"Fragmento de cristal","Quebre cristais no Sagrado subterrâneo."),
            new(ItemID.SoulofNight,6,"Alma da Noite","Cavernas do Carmim ou Corrupção.")),
        new("ZenithLoom","Tear do Zênite","Domine seis selos e combine disparos.",TileID.LunarCraftingStation,"Vença o Cultista.",
            new(-2,1,"Tear da Alvorada","Veja a página anterior da Forja."),
            new(ItemID.FragmentNebula,14,"Fragmento de Nebulosa","Destrua o pilar de Nebulosa."),
            new(ItemID.FragmentStardust,6,"Fragmento de Poeira Estelar","Destrua o pilar de Poeira Estelar.")),
        new("Atlas","Atlas Arcano","Use na barra rápida para abrir o livro.",TileID.WorkBenches,"",
            new Part(ItemID.Wood,5,"Madeira","Corte árvores da floresta."))
    };
    internal static void Register(Recipe recipe, int index)
    {
        Plan plan = Plans[index];
        foreach (Part p in plan.Parts) recipe.AddIngredient(p.Type, p.Need);
        if (GateFor(index) is Condition gate) recipe.AddCondition(gate);
        recipe.AddTile(plan.Tile).Register();
    }
}
