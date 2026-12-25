using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent.UI.Elements;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;
using Terraria.UI;

namespace ArcaneAscension;

public sealed class AtlasSystem : ModSystem
{
    UserInterface? ui;
    AtlasPages? pages;
    GameTime clock;
    LegacyGameInterfaceLayer? layer;
    internal bool Reading => ui?.CurrentState != null;
    internal void Open()
    {
        if (Reading || Main.dedServ || Main.gameMenu) return;
        ui ??= new UserInterface();
        pages ??= new AtlasPages();
        pages.Start();
        ui.SetState(pages);
    }
    internal void Close() => ui?.SetState(null);
    public override void OnWorldUnload() => Close();
    public override void Unload() { pages = null; ui = null; layer = null; }
    public override void UpdateUI(GameTime gameTime)
    {
        if (!Reading) return;
        if (Main.gameMenu || Main.LocalPlayer.dead) { Close(); return; }
        clock = gameTime;
        ui!.Update(gameTime);
        if (pages!.Dismiss) { Close(); return; }
        var size = ui.GetDimensions();
        pages.Refresh(size.Width, size.Height);
    }
    public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
    {
        if (!Reading) return;
        int at = layers.FindIndex(l => l.Name == "Vanilla: Mouse Text");
        layer ??= new LegacyGameInterfaceLayer("ArcaneAscension: Atlas", DrawBook, InterfaceScaleType.UI);
        layers.Insert(at < 0 ? layers.Count : at, layer);
    }
    bool DrawBook()
    {
        if (Reading) ui!.Draw(Main.spriteBatch, clock);
        return true;
    }
}

// One interactive root registers the book's screen region with Bunny Loader.
// Only rebuild pages on navigation, changes in materials/progress, or resize.
internal sealed class AtlasPages : UIState
{
    internal static readonly string[] Tabs = { "Jornada", "Forja", "Provas", "Tear", "Opções" };
    static readonly Color Gold = new(255,211,125), Cream = new(255,243,209),
        Teal = new(114,241,217), Pale = new(190,209,235), Peach = new(255,166,135);
    static readonly Color Dark = new(17,20,43,251), Border = new(150,113,67),
        Edge = new(66,81,118), Plum = new(39,36,68), Active = new(26,80,89);
    float sx, sy, unit, lastW, lastH;
    int tab, page, signature, refreshTicks;
    bool dirty;
    UIElement book = null!;
    internal bool Dismiss { get; private set; }
    internal int Tab => tab;
    internal int Page => page;
    internal int Total => tab switch { 0 => Atlas.Route.Length, 1 => Workshop.Plans.Length, 2 => 6, 3 => 3, _ => 1 };
    static Grimoire Mage => Main.LocalPlayer.GetModPlayer<Grimoire>();

    internal void Start() { Dismiss = false; Go(0); }
    internal void Go(int section, int index = -1)
    {
        tab = section;
        if (index < 0) index = tab switch {
            0 => Atlas.Index(), 1 => Atlas.Route[Atlas.Index()].Recipe,
            2 => FirstTask(), 3 => NPC.downedAncientCultist ? 2 : Main.hardMode ? 1 : 0, _ => 0
        };
        page = (index + Total) % Total;
        dirty = true;
    }
    static int FirstTask()
    {
        if (!Mage.Learned(2)) return 2;
        for (int i = 0; i < 6; i++) if (!Mage.Learned(i) && Grimoire.Gate(i).Length == 0) return i;
        for (int i = 0; i < 6; i++) if (!Mage.Learned(i)) return i;
        return Mage.First;
    }
    int State()
    {
        int state = Atlas.Index() * 17 + Mage.Known;
        if (tab == 1) foreach (var part in Workshop.Plans[page].Parts)
            state = unchecked(state * 397 + part.Count(Main.LocalPlayer));
        if (tab == 2) state = state * 19 + Mage.Progress(page);
        return state;
    }
    internal void Refresh(float width, float height)
    {
        if (width <= 0 || height <= 0) return;
        if (!dirty && lastW == width && lastH == height && (++refreshTicks < 24 || signature == State())) {
            if (refreshTicks >= 24) refreshTicks = 0;
            return;
        }
        signature = State();
        dirty = false; refreshTicks = 0; lastW = width; lastH = height;
        sx = Math.Min(1.22f, width * .94f / 900);
        sy = Math.Min(1.22f, height * .94f / 462);
        unit = Math.Min(sx, sy);
        RemoveAllChildren();
        book = Panel(this,0,0,900,462,Dark,Border);
        book.HAlign = book.VAlign = .5f;
        Picture(book,"Atlas",22,14,31,33);
        Text(book,"ATLAS ARCANO",64,13,260,33,1.06f,Gold);
        Text(book,"Selos   " + Mage.Known + " / 6     •     " + Atlas.Label(Preferencias.Current.Qualidade),
            408,14,380,32,.88f,Pale,true);
        Button(805,9,80,43,"Fechar",() => Dismiss = true,false,true);
        for (int i = 0; i < Tabs.Length; i++) {
            int id = i;
            Button(18+i*174,57,168,44,Tabs[i],()=>Go(id),tab == id);
        }
        Panel(book,17,109,313,281,new Color(37,31,58),Border);
        Panel(book,337,109,546,281,new Color(22,30,51),Edge);
        switch (tab) {
            case 0: Journey(); break;
            case 1: Forge(); break;
            case 2: Trials(); break;
            case 3: LoomPage(); break;
            case 4: Settings(); break;
        }
        if (Total > 1) {
            Button(18,399,136,48,"<  Voltar",()=>Go(tab,(page+Total-1)%Total));
            Button(746,399,136,48,"Avançar  >",()=>Go(tab,(page+1)%Total));
        }
        Recalculate();
    }

    void Place(UIElement parent, UIElement child, float x,float y,float w,float h)
    {
        child.Left.Set(x*sx,0); child.Top.Set(y*sy,0);
        child.Width.Set(w*sx,0); child.Height.Set(h*sy,0);
        parent.Append(child);
    }
    UIPanel Panel(UIElement parent,float x,float y,float w,float h, Color fill, Color border)
    {
        var panel = new UIPanel { BackgroundColor = fill, BorderColor = border };
        panel.SetPadding(0);
        Place(parent,panel,x,y,w,h);
        return panel;
    }
    void Text(UIElement parent,string value,float x,float y,float w,float h,float scale,Color color,bool center=false)
    {
        var line = new UIText(value,scale*unit) {
            TextColor=color, TextOriginX=center?.5f:0, TextOriginY=.5f,
            DynamicallyScaleDownToWidth=true, IgnoresMouseInteraction=true
        };
        // Native text can set a wider minimum after each measurement.
        line.OnInternalTextChange += () => line.MinWidth.Set(0,0);
        Place(parent,line,x,y,w,h);
    }
    void Picture(UIElement parent,string icon,float x,float y,float w,float h)
    {
        var img = new UIImage(ModContent.Request<Texture2D>("ArcaneAscension/"+icon)) {
            AllowResizingDimensions=false, ScaleToFit=true, IgnoresMouseInteraction=true
        };
        Place(parent,img,x,y,w,h);
    }
    void Button(float x,float y,float w,float h,string label,Action clicked,bool chosen=false,bool close=false)
    {
        var panel = Panel(book,x,y,w,h,close?new Color(87,43,57):chosen?Active:Plum,chosen?Teal:close?Peach:Edge);
        Text(panel,label,6,0,w-12,h,.91f,chosen?Teal:close?Peach:Cream,true);
        panel.OnLeftClick += (_,_) => { clicked(); dirty = true; };
    }
    void Medallion(string icon,string title,string one,string two,string three)
    {
        Text(book,Tabs[tab].ToUpperInvariant() + (Total > 1 ? "    " + (page+1) + " / " + Total : ""),
            29,117,288,32,.82f,Gold,true);
        Picture(book,"Art/Seal"+(tab == 2 ? page : page%6),119,148,108,108);
        Picture(book,icon,145,174,56,56);
        Text(book,title,28,254,290,34,1.12f,Cream,true);
        Text(book,one,28,290,290,29,.85f,Teal,true);
        Text(book,two,28,321,290,27,.8f,Pale,true);
        Text(book,three,28,351,290,27,.8f,Pale,true);
    }
    void Line(int row,string s, Color c,float size=.89f) =>
        Text(book,s,356,118+31.9f*row,508,32,size,c);
    void Pair(int row,string key,string value) { Line(row,key,Gold,.82f); Line(row+1,value,Cream); }
    void Journey()
    {
        var c = Atlas.Read(page);
        var p = Workshop.Plans[c.Recipe];
        Medallion(p.Icon,c.Title,page==Atlas.Index() ? "Seu mundo agora" : page<Atlas.Index() ? "Etapa anterior" : "Próxima etapa",
            "Criação sugerida",p.Title);
        Pair(0,"OBJETIVO",c.Goal);
        Line(2,c.Where,Pale); Line(3,c.Fight,Pale);
        Line(4,"EQUIPAMENTO E TÁTICA",Gold,.82f);
        Line(5,c.Armor,Cream); Line(6,c.Relic,Cream); Line(7,c.Extra,Teal,.84f);
        Button(172,399,230,48,"Meu capítulo",()=>Go(0));
        Button(413,399,316,48,"Ver receita",()=>Go(1,c.Recipe),true);
    }
    void Forge()
    {
        var plan = Workshop.Plans[page];
        bool ready = Workshop.GateFor(page)?.IsMet() ?? true;
        bool stocked = true;
        for (int i=0;i<plan.Parts.Length;i++) {
            var part = plan.Parts[i];
            int have = part.Count(Main.LocalPlayer);
            if (have < part.Need) stocked = false;
            Line(2*i+1,part.Name + "     " + have + " / " + part.Need +
                (have >= part.Need ? "    OK" : have+1==part.Need ? "    Falta 1" : "    Faltam " + (part.Need-have)), have>=part.Need?Teal:Peach,.94f);
            Line(2*i+2,part.Where,Pale,.84f);
        }
        Medallion(plan.Icon,plan.Title,plan.Station,ready ? "Etapa liberada" : "Requisito do mundo",ready ?
            (stocked?"Ingredientes na mochila":"Busque os itens em falta") : plan.Gate);
        Line(0,"INGREDIENTES NA MOCHILA",Gold);
        Line(7,plan.Move,Cream);
        Button(172,399,230,48,"Acessórios",()=>Go(1,8));
        Button(413,399,316,48,"Receitas dos Teares",()=>Go(1,10),true);
    }
    void Trials()
    {
        var g = Mage;
        bool known = g.Learned(page);
        string gate = known ? "" : Grimoire.Gate(page);
        Medallion("Rune"+page,Schools.Names[page],known?"Selo desperto":gate.Length>0?"Prova bloqueada":"Prova em andamento",
            g.Progress(page)+" / "+Grimoire.Goals[page]+" acertos",
            g.First==page?"Vínculo I  •  Eco":g.Second==page?"Vínculo II  •  Tear":"Progresso salvo no personagem");
        Pair(0,"COMO DESPERTAR",Grimoire.Tests[page]);
        Line(2,Grimoire.Hints[page],Pale);
        Line(3,gate.Length>0?"Para começar, "+char.ToLowerInvariant(gate[0])+gate.Substring(1):"Use magias do Atlas contra inimigos. Intervalo de 0,3 s.",gate.Length>0?Peach:Pale,.82f);
        Pair(4,"ECO  •  "+Grimoire.Arts[page],Grimoire.Powers[page]);
        Line(6,"Quatro marcas disparam o vínculo I sem gastar mana.",Teal,.84f);
        Line(7,"Troque de escola em até 5 s para ganhar duas marcas.",Teal,.84f);
        if (known) {
            Button(172,399,273,48,"Equipar I  •  Eco",()=>g.Equip(0,page),g.First==page);
            if (g.Known>=2) Button(455,399,274,48,"Equipar II  •  Tear",()=>g.Equip(1,page),g.Second==page);
            else Button(455,399,274,48,"Próxima prova",()=>Go(2));
        } else {
            Button(172,399,557,48,"Ver meus vínculos",()=>Go(3),true);
        }
    }
    void LoomPage()
    {
        var g = Mage;
        var plan = Workshop.Plans[page+10];
        Medallion(plan.Icon,plan.Title,g.Ready ? "Magias entrelaçadas" : "Exige dois selos",
            "I   " + Weaving.Name(g.First),"II   "+Weaving.Name(g.Second));
        Pair(0,"O TEAR ALTERNA AS DUAS MAGIAS",g.Ready ? Grimoire.Arts[g.First]+"   /   "+Grimoire.Arts[g.Second] :
            "Finalize duas Provas. Comece por Bosque e Maré.");
        Line(2,"Escolha os vínculos nas Provas e crie o Tear na Forja.",Pale,.86f);
        Line(3,"O vínculo I também reage às armas do Atlas.",Pale);
        Pair(4,"CONFLUÊNCIA  •  " + g.Known + " / 6",g.Known==6 ?
            "No quarto disparo as duas magias saem juntas!" : "Desperte os seis selos para unir o quarto disparo.");
        Line(6,"Sugestão contra grupos: Maré e Aurora.",Teal);
        Line(7,"Contra chefes móveis: Eclipse e Brasa.",Teal);
        Button(172,399,230,48,"Vínculos",()=>Go(2,g.First),true);
        Button(413,399,316,48,"Criar este Tear",()=>Go(1,page+10));
    }
    static void Change(Action<Preferencias> edit)
    {
        var now = Preferencias.Current;
        var next = (Preferencias)now.Clone();
        edit(next);
        if (now.SaveChanges(next) != ConfigSaveResult.Success)
            Main.NewText("Confira as configurações do mod.",Peach);
    }
    void Settings()
    {
        var p = Preferencias.Current;
        Medallion("Atlas","Efeitos",Atlas.Label(p.Qualidade),"Os efeitos extras são limitados.","A magia principal fica visível.");
        Button(352,124,516,51,"Perfil  •  "+Atlas.Label(p.Qualidade),
            ()=>Change(q=>q.Qualidade=(Perfil)(((int)q.Qualidade+1)%3)),true);
        Button(352,182,253,52,"Reduzir flashes",()=>Change(q=>q.ReduzirFlashes=!q.ReduzirFlashes),p.ReduzirFlashes);
        Button(615,182,253,52,"Tremor",()=>Change(q=>q.Tremor=!q.Tremor),p.Tremor);
        Button(352,241,253,52,"Luzes",()=>Change(q=>q.Luzes=!q.Luzes),p.Luzes);
        Button(615,241,253,52,"Som de impacto",()=>Change(q=>q.SomDeImpacto=!q.SomDeImpacto),p.SomDeImpacto);
        Button(352,300,516,50,"Efeitos nas armas originais",()=>Change(q=>q.EfeitosNasArmasOriginais=!q.EfeitosNasArmasOriginais),p.EfeitosNasArmasOriginais);
        Line(7,"Verde indica ativo. Reduzir flashes anula tremor e luzes.",Pale,.8f);
        Button(270,399,360,48,"Retomar jornada",()=>Go(0));
    }
}
