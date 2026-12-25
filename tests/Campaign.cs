using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.GameContent.UI.Elements;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.UI;
using ArcaneAscension;

static class Campaign
{
    static void Check(bool ok,string reason) { if(!ok)throw new Exception(reason); }
    static void Move(Sigil s)
    {
        s.AI();
        if(s.ShouldUpdatePosition())s.Projectile.Center+=s.Projectile.velocity;
        Main.GameUpdateCount++;
    }
    static Sigil Start(Sigil s,int id,int speed=10)
    {
        s.Type=id;
        s.Projectile=new Projectile{type=id,owner=0,velocity=new Vector2(speed,0)};
        s.SetStaticDefaults();s.SetDefaults();
        return s;
    }
    public static void Run(AtlasSystem system,Player hero,Sigil[] shots,Atlas book)
    {
        // All primary frames are readable even on Leve with no decorative budget.
        var c=Color.White;
        var designs=new HashSet<string>();
        for(int i=0;i<8;i++){
            var s=Start(shots[i],i+1);
            Check(s.Projectile.localNPCHitCooldown switch{23=>i==2,18=>i==6,-1=>i!=2&&i!=6,_=>false},"local immunity");
            Check(s.Projectile.tileCollide==(i!=4),"tile / ray collision");
            Collision.Visible=false;
            for(int j=0;j<8;j++)Move(s);
            if(i==6)Check(s.Projectile.velocity.Y==0,"cannot seek through wall");
            Collision.Visible=true;
            DrawLog.Capture=new();
            Check(!s.PreDraw(hero,ref c)&&DrawLog.Capture.Count>0,"core absent");
            designs.Add((string)((object[])DrawLog.Capture.Last())[0]);
        }
        Check(designs.Count==8,"different base frames");
        var native=new HashSet<string>();
        for(int k=0;k<6;k++) {
            DrawLog.Capture=new(); Main.GameUpdateCount++;
            ArcFx.Wake(k,14,new Vector2(60,50),new Vector2(45,50));
            native.Add((string)((object[])DrawLog.Capture.First())[0]);
        }
        Check(native.Count==6,"six native school overlays");
        DrawLog.Capture=null;
        Projectile.Spawned.Clear();
        var bud=Start(shots[0],1);
        for(int j=0;j<16;j++)Move(bud);
        Check(Projectile.Spawned.Count==2 && Projectile.Spawned[0].velocity.Y*Projectile.Spawned[1].velocity.Y<0,"fan");
        bud=Start(shots[0],1);bud.Projectile.ai[1]=2;
        for(int j=0;j<17;j++)Move(bud);
        Check(Projectile.Spawned.Count==2,"no recursive branching");
        var thorn=Start(shots[1],2);
        for(int j=0;j<18;j++)Move(thorn);
        Check(thorn.Colliding(default,new Rectangle(78,-2,4,4))==true && thorn.Colliding(default,new Rectangle(78,44,4,4))==false,"thorn length");
        for(int j=0;j<7;j++)Move(thorn);
        Check(thorn.Projectile.velocity.X<0,"vine withdraws");
        var moon=Start(shots[2],3);
        for(int j=0;j<21;j++)Move(moon);
        hero.Center=new Vector2(0,100);
        Move(moon); Check(moon.Projectile.velocity.X<0&&moon.Projectile.velocity.Y>0,"return to new position");
        hero.Center=Vector2.Zero;
        var wave=Start(shots[3],4);
        for(int j=0;j<35;j++)Move(wave);
        int x=(int)wave.Projectile.Center.X;
        Check(wave.Colliding(default,new Rectangle(x,39,4,4))==true&&wave.Colliding(default,new Rectangle(x,60,4,4))==false,"wave crest");
        var ray=Start(shots[4],5);
        Collision.Wall=240;
        for(int j=0;j<7;j++){ Move(ray);Check(ray.CanDamage()==false,"warning is harmless"); }
        Collision.Wall=183;
        Move(ray);
        Check(ray.End.X>180&&ray.End.X<183&&ray.Colliding(default,new Rectangle(130,-2,4,4))==true&&ray.Colliding(default,new Rectangle(191,-2,4,4))==false,"beam respecting wall");
        for(int i=0;i<6;i++)Move(ray);
        Check(ray.CanDamage()==false,"beam end");
        Collision.Wall=float.PositiveInfinity;
        var sun=Start(shots[5],6);
        Move(sun);Check(sun.Projectile.velocity.Y>0,"solar gravity");
        Check(!sun.OnTileCollide(sun.Projectile.velocity),"surface detonation");
        for(int j=0;j<7;j++)Move(sun);
        Check(sun.Projectile.velocity==Vector2.Zero&&sun.Colliding(default,new Rectangle(55,2,4,4))==true,"nova radius");
        Collision.Visible=false;
        Check(sun.Colliding(default,new Rectangle(55,2,4,4))==false,"nova obstruction");
        Main.npc[0]=new NPC{active=true,Center=new Vector2(0,140)};
        var crown=Start(shots[6],7);
        Move(crown);Check(crown.Projectile.velocity.Y==0,"solid cover");
        Collision.Visible=true;
        for(int j=0;j<4;j++)Move(crown);
        Check(crown.Projectile.velocity.Y>0,"locks with visibility");
        crown.OnTileCollide(crown.Projectile.velocity);
        int pulses=0;bool prev=false;
        for(int i=0;i<49;i++){
            bool live=crown.CanDamage()!=false;
            if(live&&!prev)pulses++;
            prev=live;
            Move(crown);
        }
        Check(pulses==3,"three pulses");
        Main.npc[0].active=false;
        var oct=Start(shots[7],8);
        Projectile.Spawned.Clear();
        oct.Projectile.velocity=new Vector2(0,2);
        Check(!oct.OnTileCollide(new Vector2(5,2))&&oct.Projectile.velocity==new Vector2(-5,2),"bounce");
        Check(oct.OnTileCollide(new Vector2(-5,2))&&oct.Projectile.netUpdate&&Projectile.Spawned.Count==2,"one split");
        oct=Start(shots[7],8);oct.Projectile.owner=1;oct.Projectile.velocity=new Vector2(0,2);
        oct.OnTileCollide(new Vector2(5,2));Check(Projectile.Spawned.Count==2,"no remote copies");
        Console.WriteLine("OK 8 formas e mecânicas, obstrução, retorno, pulsos, ricochete e controle de cópias");

        var g=hero.GetModPlayer<Grimoire>();g.Initialize();
        var enemy=new NPC{active=true,Center=new Vector2(259,0)};
        var primary=new Projectile{owner=0,damage=40};
        var loom=new RainLoom(); loom.SetDefaults();
        g.LoadData(new TagCompound());
        Check(g.Known==0&&!g.Ready&&!loom.CanUseItem(hero),"old save");
        enemy.type=NPCID.TargetDummy;g.Strike(primary,enemy,0,45);
        Check(g.Progress(2)==0&&!g.Equip(0,4),"no dummies or locked marks");
        enemy.type=1;
        Main.hardMode=NPC.downedBoss1=NPC.downedBoss3=NPC.downedMechBossAny=NPC.downedPlantBoss=false;
        hero.velocity=Vector2.UnitY; Main.dayTime=false; hero.statMana=12;
        for(int n=0;n<15;n++){
            g.Strike(primary,enemy,n%2,15);
            for(int i=0;i<18;i++)g.PostUpdate();
        }
        Check(g.Known==2&&g.Learned(0)&&g.Learned(2)&&g.Ready,"starter pair only");
        NPC.downedBoss1=true;Check(Grimoire.Gate(1)==""&&Grimoire.Gate(4)!="","eye");
        NPC.downedBoss3=true;Check(Grimoire.Gate(4)==""&&Grimoire.Gate(3)!="","dungeon");
        Main.hardMode=true; NPC.downedMechBossAny=true;
        Check(Grimoire.Gate(3)==""&&Grimoire.Gate(5)!="","mechanical");
        NPC.downedPlantBoss=true;g.Initialize();
        hero.statMana=20;hero.velocity=new Vector2(0,2);Main.dayTime=false;
        Projectile.Spawned.Clear();
        for(int n=0;n<12;n++){
            for(int j=0;j<30;j++)g.Strike(primary,enemy,n%2,52);
            Check(g.Progress(2)==Math.Min(6,n+1),"single credit");
            for(int i=0;i<18;i++)g.PostUpdate();
        }
        Check(g.Known==6&&g.Ready&&Projectile.Spawned.Count>0&&Projectile.Spawned.All(p=>p.ai[1]==1),"echo mark");
        int before=g.Resonance;
        var echo=Start(shots[0],1);echo.Projectile.ai[1]=1;echo.OnHitNPC(enemy,new NPC.HitInfo(),90);
        Check(g.Resonance==before,"echo cannot charge itself");
        for(int i=0;i<300;i++)g.PostUpdate();
        Check(g.Resonance==0,"rest clears battle state");
        Check(g.Equip(0,3)&&g.Equip(1,0)&&g.Equip(0,0)&&g.First==0&&g.Second==3,"swap selected");
        TagCompound save=new();
        g.SaveData(save);
#if BUNNY_PORTABLE
        save=TagJson.Read(TagJson.Write(save));
#endif
        var copy=new Grimoire();
        copy.LoadData(save);
        Check(copy.Known==6&&copy.Ready&&copy.First==0&&copy.Second==3,"saved selection");
        copy.LoadData(new TagCompound {["rites1"]=new int[]{500,-8,1},["first1"]=44});
        Check(copy.Known==1&&copy.First==0&&!copy.Ready&&copy.Progress(1)==0,"malformed slots");
        int pairs=0;
        foreach(int a in Enumerable.Range(0,6))foreach(int b in Enumerable.Range(0,6)){
            if(a==b)continue;
            Check(g.Equip(0,a)&&g.Equip(1,b)&&g.Ready,"pair");
            Projectile.Spawned.Clear();
            for(int j=0;j<4;j++)Check(!loom.Shoot(hero,new(),Vector2.Zero,Vector2.UnitX,1,42,2),"suppression");
            int[] expected=new[]{a,b,a,b,a}.Select(Weaving.TypeFor).ToArray();
            Check(Projectile.Spawned.Select(p=>p.type).SequenceEqual(expected),"sequence with confluence");
            pairs++;
        }
        Check(pairs==30,"pair count");
        g.Equip(0,0);g.Equip(1,3);hero.velocity=Vector2.Zero;hero.statMana=100;Main.dayTime=true;
        Check(Recipe.All.Count==Workshop.Plans.Length,"craft list");
        for(int i=0;i<Workshop.Plans.Length;i++){
            var plan=Workshop.Plans[i];var recipe=Recipe.All[i];
            Check(plan.Parts.All(p=>recipe.Ingredients[p.Type]==p.Need)&&recipe.Gate==Workshop.GateFor(i)&&recipe.Station==plan.Tile,"craft details");
        }
        hero.inventory[0]=new Item{type=ItemID.Wood,stack=6};hero.inventory[52]=new Item{type=ItemID.Wood,stack=4};
        hero.inventory[58]=new Item{type=ItemID.Wood,stack=10};
        Check(Workshop.Plans[0].Parts[0].Count(hero)==10,"counts split stacks, no mouse slot");
        Console.WriteLine("OK 6 provas, 30 pares, eco, confluência, inventário, save prévio e persistência");
        Book(system,book,hero);
        g.Initialize();
    }

    static void Book(AtlasSystem system,Atlas book,Player player)
    {
        book.UseItem(player);
        var layers=new List<GameInterfaceLayer>{new("Vanilla: Mouse Text",InterfaceScaleType.UI)};
        system.ModifyInterfaceLayers(layers);
        Check(layers[0].Name=="ArcaneAscension: Atlas","UI layer ordering");
        var ui=UserInterface.ActiveInstance;
        var pages=(AtlasPages)ui.CurrentState!;
        int count=0;
        foreach(var size in new[]{new Vector2(1024,512),new Vector2(825,276),new Vector2(1280,576)}) {
            Main.screenWidth=(int)size.X;Main.screenHeight=(int)size.Y;UIInput.ScreenSize=size;
            for(int i=0;i<5;i++) {
                pages.Go(i);
                for(int j=0;j<pages.Total;j++){
                    pages.Go(i,j);system.UpdateUI(default);layers[0].Draw();
                    var root=pages.Children.Single();
                    Check(pages.Tab==i&&pages.Page==j&&root.Children.OfType<UIText>().Any(t=>t.Text.Length>0),"navigation");
#if BUNNY_PORTABLE
                    ui.RegisterRegions();
                    var region=GUIInputRegionManager.Region;
                    Check(region.Width>size.X*.8 && region.Height>size.Y*.8,"touch registration");
                    foreach(var e in root.Children){
                        var d=e.GetDimensions();
                        Check(d.X>=0&&d.Y>=0&&d.X+d.Width<=size.X+1&&d.Y+d.Height<=size.Y+1,"outside screen");
                    }
#endif
                    count++;
                }
            }
        }
        Check(count==108,"36 pages across three displays");
        void Press(string label) {
            var root=pages.Children.Single();
            var button=root.Children.OfType<UIPanel>().Single(b=>b.Children.OfType<UIText>().Any(v=>v.Text.StartsWith(label,StringComparison.Ordinal)));
#if BUNNY_PORTABLE
            Vector2 pt=button.GetDimensions().Center();
            Check(pages.GetElementAt(pt)==button,"touch target "+label);
            UIInput.Events.Clear();
            UIInput.Events.Add(new(++UIInput.Sequence,true,false,(int)pt.X,(int)pt.Y));
            UIInput.Current=new(++UIInput.Sequence,false,false,(int)pt.X,(int)pt.Y);
            UIInput.Events.Add(UIInput.Current);
#else
            button.Press();
#endif
            system.UpdateUI(default);
        }
#if BUNNY_PORTABLE
        // Skip the official 200 ms opening debounce in the synthetic input test.
        typeof(UserInterface).GetField("clickDisabledUntil",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance)!.SetValue(ui,0L);
#endif
        Press("Jornada");Check(pages.Page==11,"late chapter");
        Press("Ver receita");Check(pages.Tab==1&&pages.Page==7,"recipe jump");
        Press("Avançar");Check(pages.Page==8,"next");
        Press("Provas");Press("Equipar I  •");Press("Tear");Press("Criar este");Check(pages.Tab==1&&pages.Page==12,"loom jump");
        Press("Opções");
        foreach(var profile in new[]{Perfil.Cinematico,Perfil.Leve,Perfil.Equilibrado}){
            Press("Perfil");Check(Preferencias.Current.Qualidade==profile,"profile tap");
        }
        Press("Fechar");Check(!system.Reading,"exit");
        book.UseItem(player);player.dead=true;system.UpdateUI(default);player.dead=false;
        Check(!system.Reading,"close on death");
        Console.WriteLine("OK 36 páginas em três tamanhos, botões, perfis e fechamento");
    }
}
