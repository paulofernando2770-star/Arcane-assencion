// Capture the actual mod's draw commands, not a recording of Terraria.
// Native surfaces, clock, tiles and the launch positions are simulated.
#if BUNNY_PORTABLE
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ModLoader;
using Terraria.GameContent.UI.Elements;
using Terraria.UI;
using ArcaneAscension;
static class Preview
{
    static object Pixel(Color c)=>new int[]{c.R,c.G,c.B,c.A};
    static object Element(UIElement e)
    {
        var d=e.GetDimensions();
        object? data=e switch {
            UIText t => new object[]{"text",t.Text,t.Scale,t.TextOriginX,Pixel(t.TextColor)},
            UIImage im=>new object[]{"image",im.Name},
            UIPanel panel=>new object[]{"panel",Pixel(panel.BackgroundColor),Pixel(panel.BorderColor)},
            _=>null
        };
        return new object?[]{new[]{d.X,d.Y,d.Width,d.Height},data,e.Children.Select(Element).ToArray()};
    }
    internal static void Capture(string dir)
    {
        Directory.CreateDirectory(dir);
        Main.screenWidth=1080;Main.screenHeight=552;
        UIInput.ScreenSize=new Vector2(1080,552);
        var screen=ModContent.GetInstance<AtlasSystem>();screen.Open();
        var pages=(AtlasPages)UserInterface.ActiveInstance.CurrentState!;
        var g=Main.LocalPlayer.GetModPlayer<Grimoire>();
        g.LoadData(new Terraria.ModLoader.IO.TagCompound {["rites1"]=new int[]{10,2,6,9,4,2},["first1"]=1,["second1"]=4});
        Main.LocalPlayer.inventory[1]=new Item{type=Terraria.ID.ItemID.Sapphire,stack=2};
        Main.LocalPlayer.inventory[2]=new Item{type=Terraria.ID.ItemID.FallenStar,stack=4};
        foreach(var (tab,index) in new[]{(0,11),(1,10),(2,0),(3,1),(4,0)}) {
            pages.Go(tab,index);screen.UpdateUI(default);
            File.WriteAllText(Path.Combine(dir,"page"+tab+".json"),JsonSerializer.Serialize(Element(pages)));
        }
        screen.Close();
        Main.LocalPlayer.Center=new Vector2(35,92);
        Main.screenWidth=380;Main.screenHeight=180;
        Preferencias.Current.Qualidade=Perfil.Cinematico;
        Preferencias.Current.SomDeImpacto=false;
        int[] periods={36,36,48,36,24,48,72,36};
        int[] speed={7,13,10,9,17,14,15,16};
        var data=new List<object>();
        for(int id=0;id<8;id++){
            Sigil Create()=>id switch{0=>new SproutStar(),1=>new ThornStar(),2=>new LuneStar(),
                3=>new TideStar(),4=>new MeridianStar(),5=>new SunStar(),6=>new VoidStar(),_=>new OctaveStar()};
            List<Sigil> active=new();
            var frames=new List<object>();
            for(int f=0;f<periods[id];f++){
                Main.GameUpdateCount++;
                Collision.Wall=id==4?325:float.PositiveInfinity;
                if(f==0) {
                    ArcFx.Reset();
                    Sigil spell=Create();spell.SetDefaults();spell.Type=id+1;
                    spell.Projectile.Center=Main.LocalPlayer.Center;
                    spell.Projectile.velocity=new Vector2(speed[id],id==5?-1.7f:id==2?-2f:0);
                    active.Add(spell);
                }
                DrawLog.Capture=new();
                Projectile.Spawned.Clear();
                foreach(Sigil s in active) {
                    var p=s.Projectile;
                    s.AI();
                    if(s.ShouldUpdatePosition())p.Center+=p.velocity;
                    if((id==7&&p.Center.X>=323)||(id==5&&p.Center.X>=255)||(id==6&&p.Center.X>=235)) {
                        var v=p.velocity;
                        p.velocity=new Vector2(0,v.Y);
                        if(p.tileCollide && s.OnTileCollide(v))p.Kill();
                    }
                    Color color=Color.White;
                    if(!p.killed)s.PreDraw(Main.LocalPlayer, ref color);
                    if(--p.timeLeft<=0)p.Kill();
                }
                active.RemoveAll(s=>s.Projectile.killed);
                foreach(var child in Projectile.Spawned) {
                    var s=Create();s.Projectile=child;s.SetDefaults();s.Type=id+1;active.Add(s);
                }
                frames.Add(DrawLog.Capture);
            }
            data.Add(frames);
        }
        File.WriteAllText(Path.Combine(dir,"commands.json"),JsonSerializer.Serialize(data));
        Console.WriteLine("OK comandos gráficos do mod em "+dir);
    }
}
#endif
