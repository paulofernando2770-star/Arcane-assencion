using System;
using System.Collections.Generic;
using System.Linq;
using ArcaneAscension;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

void Assert(bool ok,string label){if(!ok)throw new InvalidOperationException(label);}
Player hero=Main.LocalPlayer;
var book=new Atlas();
var config=Preferencias.Current;
Assert(config.Qualidade==Perfil.Equilibrado,"default");
foreach(var p in new[]{Perfil.Cinematico,Perfil.Leve,Perfil.Equilibrado}) {
    book.UseItem(hero); Assert(config.Qualidade==p,"profile cycle");
}
book.UseItem(new Player{whoAmI=1});
Assert(config.Qualidade==Perfil.Equilibrado,"remote use");
void Chapter(string name) => Assert(Atlas.Read().Title.Contains(name),name);
Chapter("Broto");NPC.downedBoss1=true; Chapter("Ferrão"); NPC.downedBoss2=true;Chapter("Meteorito");
NPC.downedQueenBee=true; Chapter("Colmeia");NPC.downedBoss3=true; Chapter("Lua Cativa");
Main.hardMode=true;Chapter("Maré");NPC.downedMechBossAny=true;Chapter("Meridiano");
NPC.downedMechBoss1=NPC.downedMechBoss2=NPC.downedMechBoss3=true;
Assert(Atlas.Read().Next.Contains("bulbo"),"all mechs");
NPC.downedPlantBoss=true;Chapter("Sol");NPC.downedGolemBoss=true;Chapter("marciana");
NPC.downedAncientCultist=true;Chapter("Coroa");NPC.downedMoonlord=true;Chapter("Oitava");
Console.WriteLine("OK Atlas, 12 estados de progresso e 3 perfis");

var tune=new ManaTuning();
int known=0;
for(int id=1;id<ItemID.Count;id++){
    var it=new Item{type=id};
    if(!Schools.Find(it,out var s))continue;
    known++;
    Assert(s.Damage is >=0 and <=9 && s.Speed is >=0 and <=5 && s.Save is >=0 and <=8 && s.School is >=0 and <6,"curve");
    float f=.8f,r=0;
    var d=StatModifier.Default*1.25f;
    tune.ModifyManaCost(it,hero,ref r,ref f);
    tune.ModifyWeaponDamage(it,hero,ref d);
    Assert(Math.Abs(f-.8f*(1-s.Save*.01f))<.0001f && Math.Abs(d.ApplyTo(1)-1.25f*(1+s.Damage*.01f))<.0001f,"multiply existing buffs");
    Assert(Math.Abs(tune.UseSpeedMultiplier(it,hero)-(1+s.Speed*.01f))<.0001,"speed");
#if BUNNY_PORTABLE
    var mixed=new StatModifier(1.2f,1.1f,3f,4f);
    tune.ModifyWeaponDamage(it,hero,ref mixed);
    Assert(Math.Abs(mixed.ApplyTo(10)-(14*1.2f*1.1f*(1+s.Damage*.01f)+3f))<.0001f,"keep additive, flat, and base");
#endif
    it.Magic=false; Assert(!Schools.Find(it,out _),"converted weapon");
}
Assert(known==75,"75 weapons");
var magic=new Item{type=ItemID.WandofSparking};
var foreign=new Item{type=ItemID.Count+7};
ModLoader.Split=true;
var lines=new List<TooltipLine>();book.ModifyTooltips(lines);
Assert(lines.Any(t=>t.Text.Contains("Split")),"split indicator");
Assert(!Schools.Focused(foreign) && Schools.Visual(foreign)==-1,"foreign");
var wake=new SpellWake();
Assert(!wake.AppliesToEntity(new Projectile{type=ProjectileID.Count+1},true),"foreign projectile");
var rule=ModContent.GetInstance<Regras>();
rule.AjustarArmasOriginais=false;
Assert(tune.UseSpeedMultiplier(magic,hero)==1 && !Schools.Focused(magic),"tuning toggle");
rule.AjustarArmasOriginais=true;
config.EfeitosNasArmasOriginais=false;
Assert(Schools.Visual(magic)==-1 && Schools.Focused(magic),"independent visuals");
config.EfeitosNasArmasOriginais=true;
Console.WriteLine("OK 75 armas, composição de bônus, filtros e Split simulado");

Wand[] wands={new Sprout(),new Thorn(),new Lune(),new Tide(),new Meridian(),new Sun(),new ArcaneAscension.Void(),new Octave()};
float last=0;
foreach(Wand w in wands){
    w.Item.ModItem=w;
    w.SetStaticDefaults();w.SetDefaults();w.AddRecipes();
    float single=60f*w.Item.damage/w.Item.useTime;
    Assert(single>last && w.Item.mana>=4 && w.School==Schools.Visual(w.Item),"staff");
    last=single;
}
book.AddRecipes();new DewLens().AddRecipes();new Pendulum().AddRecipes();
Assert(Recipe.All.Count==11 && Recipe.All.All(r=>r.Station>=0&&r.Ingredients.Count>0&&r.Ingredients.Values.All(n=>n>0)),"recipes");
Assert(Recipe.All[7].Gate==Condition.DownedMoonLord,"post moon");
var state=hero.GetModPlayer<AstrolabePlayer>();
new DewLens().UpdateAccessory(hero,false);new Pendulum().UpdateAccessory(hero,false);
var wand=wands[0].Item;
float cost=1,red=0;
hero.statMana=50;state.ModifyManaCost(wand,ref red,ref cost);Assert(cost==1,"threshold");
hero.statMana=49;state.ModifyManaCost(wand,ref red,ref cost);Assert(cost==.88f,"low mana");
state.OnConsumeMana(wand,0);state.OnConsumeMana(foreign,20);Assert(state.Charge==0,"no free charges");
for(int i=0;i<4;i++){
    state.OnConsumeMana(wand,4);state.OnConsumeMana(wand,4);
    Assert(state.Charge==Math.Min(i+1,3),"charge throttle");
    for(int j=0;j<14;j++)state.PostUpdate();
}
var boost=StatModifier.Default;
state.ModifyWeaponDamage(wand,ref boost);Assert(Math.Abs(boost.ApplyTo(1)-1.06f)<.0001f,"charge limit");
for(int j=0;j<136;j++)state.PostUpdate();
Assert(state.Charge==0,"expiry");
Console.WriteLine("OK 11 receitas, 8 cajados, 2 acessórios e expiração");

Sigil[] shots={new SproutStar(),new ThornStar(),new LuneStar(),new TideStar(),new MeridianStar(),new SunStar(),new VoidStar(),new OctaveStar()};
var color=Color.White;
foreach(var shot in shots){
    shot.SetStaticDefaults();shot.SetDefaults();
    Assert(shot.Projectile.localNPCHitCooldown==-1 && shot.Projectile.tileCollide,"hit gates");
    shot.Projectile.velocity=new Vector2(8,0);
    Main.npc[0]=new NPC{Center=new Vector2(0,140),active=true};
    Collision.Visible=false;
    for(int i=0;i<8;i++)shot.AI();
    Assert(shot.Projectile.velocity.Y==0,"wall");
    Collision.Visible=true;shot.AI();
    bool curve=shot is LuneStar or TideStar or SunStar or VoidStar;
    Assert((shot.Projectile.velocity.Y>0)==curve,"targeting");
    int n=Main.Draws;Assert(!shot.PreDraw(hero,ref color)&&Main.Draws>n,"core always drawn");
}
var oct=shots[7];
oct.Projectile.velocity=new Vector2(0,2);
Assert(!oct.OnTileCollide(new Vector2(5,2)) && oct.Projectile.velocity==new Vector2(-5,2),"bounce");
Assert(oct.OnTileCollide(new Vector2(-5,2)) && oct.Projectile.netUpdate,"one bounce");
Console.WriteLine("OK 8 trajetórias, linha de visão, projéteis e reflexão única");

foreach(var (mode,draws,dust,lights) in new[]{(Perfil.Leve,18,2,0),(Perfil.Equilibrado,64,10,4),(Perfil.Cinematico,128,22,9)}){
    config.Qualidade=mode;ArcFx.Reset(); Main.GameUpdateCount++;
    Lighting.Added=Dust.Count=SoundEngine.Sounds=Main.Draws=0;
    var info=new PlayerDrawSet{drawPlayer=hero,DrawDataCache=new()};
    hero.itemAnimation=1;hero.itemAnimationMax=2;hero.HeldItem=wand;
    var layer=new Invocation();
    for(int j=0;j<250;j++){
        ArcFx.Hit(Vector2.Zero,j%6,true); ArcFx.Light(Vector2.Zero,j%6);
        if(layer.GetDefaultVisibility(info))layer.Render(ref info);
        ArcFx.Wake(j%6,10,new Vector2(8,5),new Vector2(1,1));
    }
    Assert(Main.Draws+info.DrawDataCache.Count==draws && Dust.Count<=dust && Lighting.Added==lights && SoundEngine.Sounds==1,"budget");
    Main.GameUpdateCount+=19;layer.Render(ref info);
    Assert(!ArcFx.Active,"pool expired");
}
config.ReduzirFlashes=true;config.Tremor=true;
ArcFx.Reset();Dust.Count=Lighting.Added=0;
ArcFx.Hit(Vector2.Zero,3,true);ArcFx.Light(Vector2.Zero,2);state.ModifyScreenPosition();
Assert(Dust.Count==0 && Lighting.Added==0 && Main.screenPosition==Vector2.Zero,"reduced flashes");
config.ReduzirFlashes=false;ArcFx.Reset();
hero.HeldItem=foreign;
var bolt=new Projectile{friendly=true,type=1};
wake.OnSpawn(bolt,new IEntitySource{Pointer=magic});
wake.PostAI(bolt);bolt.Center=new Vector2(5,2);wake.PostAI(bolt);
Main.Draws=0; Assert(wake.PreDraw(bolt,hero,ref color)&&Main.Draws>0,"spawn source independent of held item");
wake.OnSpawn(bolt,new IEntitySource{Pointer=foreign});
wake.PostAI(bolt);wake.PostAI(bolt);Main.Draws=0;
Assert(wake.PreDraw(bolt,hero,ref color)&&Main.Draws==0,"foreign origin");
Console.WriteLine("OK 750 solicitações de impacto, teto de luz e desenho, acessibilidade, autoria dos disparos");

#if BUNNY_PORTABLE
Console.WriteLine("OK StatModifier, TooltipLine, ConfigScope e ConfigSaveResult do checkout oficial");
#endif
