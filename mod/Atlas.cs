using System;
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
        Item.autoReuse = false;
    }
    public override void AddRecipes() => Workshop.Register(CreateRecipe(), 13);
    public override bool? UseItem(Player player)
    {
        if (!Main.dedServ && player.whoAmI == Main.myPlayer && !Main.gameMenu)
            ModContent.GetInstance<AtlasSystem>().Open();
        return true;
    }
    internal static string Label(Perfil p) => p == Perfil.Cinematico ? "Cinematográfico" : p.ToString();

    internal readonly record struct Chapter(string Title, int Recipe, string Goal, string Where,
        string Fight, string Armor, string Relic, string Extra);
    internal static readonly Chapter[] Route = {
        new("Broto Celeste",0,"Ganhe mana e prepare o Olho de Cthulhu.",
            "À noite, pegue 5 estrelas por Cristal de Mana.",
            "Faça duas fileiras de plataformas e atire de longe.",
            "Robe de gemas • seda e gemas no tear.",
            "Regeneração • baús de ouro no subsolo.",
            "Use 6 lentes num altar para criar o Olho Suspeito."),
        new("Ferrão Real",1,"Quebre o domínio do mal do seu mundo.",
            "Vá ao Carmim ou à Corrupção. Leve bombas.",
            "Quebre 3 corações ou orbes. Alinhe os inimigos.",
            "Selva • esporos, ferrões e cipós na bigorna.",
            "Lente de Orvalho • Forja, página 9.",
            "No Carmim, faça um teto alto para desviar do Cérebro."),
        new("Meteorito",10,"Desperte dois selos ou procure a Abelha Rainha.",
            "Escolha Provas e aprenda a combinar magias.",
            "Na colmeia, abra espaço antes de quebrar a larva.",
            "Meteoro • derreta o minério após a queda.",
            "Flor de Mana • Presente da Natureza e poção de mana.",
            "Com o conjunto de Meteoro, a Arma Espacial sai de graça."),
        new("Colmeia",1,"Derrote Esqueletron e abra a Masmorra.",
            "Fale com o ancião na entrada durante a noite.",
            "Priorize as mãos e mantenha distância do giro.",
            "Selva • procure cipós nos devoradores de homens.",
            "Escudo de Cobalto • baús da Masmorra após a vitória.",
            "A Arma de Abelhas pode vir da Rainha e busca os alvos."),
        new("Lua Cativa",2,"Desça ao Inferno e enfrente a Parede de Carne.",
            "Leve o boneco vodu do Guia até a lava do Inferno.",
            "Com o Guia vivo, prepare uma ponte antes do ritual.",
            "Selva • crie as três peças na bigorna.",
            "Botas de Hermes • baús de ouro no subsolo.",
            "Recue pela ponte e faça a Lua voltar pelos famintos."),
        new("Maré Astral",3,"Encontre o Sagrado e vença um mecânico.",
            "Quebre altares com o martelo da Parede de Carne.",
            "Comece pelo Destruidor. Varra as sondas com a onda.",
            "Titânio ou adamantita • peça de cabeça de magia.",
            "Emblema do Feiticeiro • Parede de Carne.",
            "No Sagrado subterrâneo, colha cristais e almas da luz."),
        new("Meridiano",4,"Derrote os três chefes mecânicos.",
            "Busque almas de Luz e Noite nas cavernas.",
            "Gêmeos exigem mobilidade. Alinhe o raio antes do tiro.",
            "Sagrada • escolha a peça de cabeça para magos.",
            "Pêndulo • use as barras sagradas na Forja, página 10.",
            "O verme mecânico pede barras, almas e pedaços podres ou vértebras."),
        new("Bulbos da Selva",11,"Encontre e derrote Plantera.",
            "Procure um bulbo rosa na Selva subterrânea.",
            "Abra uma arena ao redor dele antes de quebrá-lo.",
            "Clorofita • mine com o Drax ou a picareta de machado.",
            "Asas • almas do voo das serpes nas alturas.",
            "Fique dentro da Selva subterrânea para evitar a fúria."),
        new("Sol de Vidro",5,"Volte à Masmorra e explore o Templo.",
            "Cace espíritos da Masmorra para obter ectoplasma.",
            "Use a chave de Plantera. Coloque uma célula no altar.",
            "Espectral • ectoplasma e clorofita na forja.",
            "Magneto Celestial • mercador viajante.",
            "Use o capuz para cura ou a máscara para dano contra Golem."),
        new("O Cultista",5,"Vença o Cultista na entrada da Masmorra.",
            "Antes, siga uma sonda marciana na borda do mundo.",
            "Ataque o verdadeiro no ritual. Evite explosões nos clones.",
            "Espectral • alterne a máscara e o capuz.",
            "Emblema Celestial • Magneto e Emblema do Vingador.",
            "O disco marciano pode deixar um canhão para o mago."),
        new("Coroa do Vazio",6,"Derrube o pilar de Nebulosa antes do último.",
            "Mate os invasores perto do pilar para baixar o escudo.",
            "Crie a Coroa no Manipulador deixado pelo Cultista.",
            "Espectral • priorize dano durante a luta lunar.",
            "Emblema Celestial • use a oficina do Goblin.",
            "Prepare poções e uma rota longa antes de destruir o quarto pilar."),
        new("Oitava",7,"Forje a Oitava e domine os seis selos.",
            "Refine a Luminita do Senhor da Lua no Manipulador.",
            "Mire em uma parede próxima para dividir o raio.",
            "Nebulosa • fragmentos e barras de Luminita.",
            "Tear do Zênite • Forja, página 13.",
            "Para outro encontro, refaça os pilares ou use o Selo Celestial.")
    };
    internal static int Index()
    {
        if (NPC.downedMoonlord) return 11;
        if (NPC.downedAncientCultist) return 10;
        if (NPC.downedGolemBoss) return 9;
        if (NPC.downedPlantBoss) return 8;
        if (NPC.downedMechBoss1 && NPC.downedMechBoss2 && NPC.downedMechBoss3) return 7;
        if (NPC.downedMechBossAny) return 6;
        if (Main.hardMode) return 5;
        if (NPC.downedBoss3) return 4;
        if (NPC.downedQueenBee) return 3;
        if (NPC.downedBoss2) return 2;
        return NPC.downedBoss1 ? 1 : 0;
    }
    internal static Chapter Read(int page)
    {
        var c = Route[page];
        if (page == 6) c = c with { Goal = !NPC.downedMechBoss1 ? "Falta o Destruidor. Crie um verme mecânico." :
            !NPC.downedMechBoss2 ? "Faltam os Gêmeos. Crie um olho mecânico." :
            !NPC.downedMechBoss3 ? "Falta Esqueletron Alfa. Crie uma caveira mecânica." :
            "Os três mecânicos caíram. Procure um bulbo." };
        return c;
    }
    public override void ModifyTooltips(List<TooltipLine> lines)
    {
        if (Main.dedServ || Main.gameMenu) return;
        var g = Main.LocalPlayer.GetModPlayer<Grimoire>();
        lines.Add(new TooltipLine(Mod, "Chapter", Read(Index()).Goal));
        lines.Add(new TooltipLine(Mod, "Rites", "Selos " + g.Known + "/6   •   " + Weaving.Name(g.First) + " + " + Weaving.Name(g.Second)));
        if (ModLoader.TryGetMod("Split", out _)) lines.Add(new TooltipLine(Mod, "Split", "Split ativo • ajustes de armas originais opcionais"));
    }
}
