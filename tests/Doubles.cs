// Doubles for deterministic tests only. Never ship or reference from the mod.
// No engine implementation, renderer, game code or resources are distributed.
global using Vector2 = System.Numerics.Vector2;
using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace Microsoft.Xna.Framework.Graphics
{
    public readonly struct Color(int r,int g,int b) {
        public byte R => (byte)r;
        public byte G => (byte)g;
        public byte B => (byte)b;
        public static Color White => new(255,255,255);
        public static Color operator *(Color c,float x) => c;
    }
}
namespace Microsoft.Xna.Framework.Graphics
{
    public readonly struct Texture2D { public int Width => 16; public int Height => 16; }
    public enum SpriteEffects { None }
}
namespace Terraria.Audio
{
    public struct SoundStyle(string path) {
        public string SoundPath=path;
        public float Volume,PitchVariance;
        public int MaxInstances;
    }
    public static class SoundEngine {
        public static int Sounds;
        public static void PlaySound(in SoundStyle style,Vector2? position = null) => Sounds++;
    }
}
namespace Terraria.GameContent
{
    public sealed class Asset<T> where T:new() { public T Value = new(); }
    public static class TextureAssets {
        public static readonly Asset<Texture2D>[] Projectile = { new(), new() };
    }
}
namespace Terraria.DataStructures
{
    public class IEntitySource { public Item? Pointer; }
    public readonly struct EntitySource_ItemUse(Item? item) {
        public static bool Is(IEntitySource e) => e.Pointer != null;
        public Item Item => item!;
    }
    public class PlayerDrawLayers { public static object Head = new(); }
    public struct PlayerDrawSet {
        public Player drawPlayer;
        public Vector2 Center;
        public List<DrawData> DrawDataCache;
    }
    public struct DrawData {
        public DrawData(Texture2D tex,Vector2 center,object? box,Color c,float a,Vector2 origin,float s,SpriteEffects e,float z){}
    }
}
namespace Terraria
{
    public class Condition {
        public static readonly Condition DownedSkeletron=new(),DownedEyeOfCthulhu=new(),Hardmode=new(),
            DownedMechBossAny=new(),DownedPlantera=new(),DownedCultist=new(),DownedMoonLord=new();
    }
    public class Recipe {
        public static readonly List<Recipe> All = new();
        public Dictionary<int,int> Ingredients = new();
        public Condition? Gate;
        public int Station = -1;
        public Recipe AddIngredient(int id,int count=1){Ingredients.Add(id,count);return this;}
        public Recipe AddTile(int tile){Station=tile;return this;}
        public Recipe AddCondition(Condition condition){Gate=condition;return this;}
        public void Register() => All.Add(this);
    }
    public static class Main {
        public static Player LocalPlayer = new();
        public static int myPlayer=0,maxNPCs=2,screenWidth=825,screenHeight=276;
        public static NPC[] npc = { new(), new() };
        public static Vector2 screenPosition;
        public static bool hardMode,gameMenu,dedServ;
        public static uint GameUpdateCount;
        public static int Draws;
        public static void NewText(string t,Color c){}
        public static void EntitySpriteDraw(Texture2D tex,Vector2 at,object? box,Color c,float a,Vector2 origin,float scale,SpriteEffects effect,float depth) => Draws++;
    }
    public static class Lighting {
        public static int Added;
        public static void AddLight(Vector2 pos,float r,float g,float b) => Added++;
    }
    public class Dust {
        public static int Count;
        public bool noGravity;
        public static Dust NewDustPerfect(Vector2 pos,int type,Vector2? speed,int a,Color col,float size){Count++;return new();}
    }
    public class Player {
        public int whoAmI,itemAnimation,itemAnimationMax,direction=1,statMana,statManaMax2=100;
        public Item HeldItem = new();
        readonly Dictionary<Type,ModPlayer> players = new();
        public T GetModPlayer<T>() where T:ModPlayer,new(){
            if(!players.ContainsKey(typeof(T)))players[typeof(T)]=new T{Player=this};
            return (T)players[typeof(T)];
        }
    }
    public class Item {
        public static bool[] staff = new bool[9000];
        public int type,width,height,rare,useStyle,useTime,useAnimation,damage,mana;
        public bool IsNull,accessory,autoReuse,Magic = true;
        public ModItem? ModItem;
        public Audio.SoundStyle UseSound;
        public bool CountsAsClass(DamageClass cls) => Magic;
        public void DefaultToStaff(int type,float speed,int ticks,int cost){useTime=useAnimation=ticks;mana=cost;}
        public void SetWeaponValues(int power,float knockback,int crit){damage=power;}
    }
    public class Projectile {
        public int type,width,height,aiStyle,owner,timeLeft,penetrate,localNPCHitCooldown;
        public Vector2 Center,velocity;
        public float[] ai = new float[3];
        public bool netUpdate,friendly,hostile,tileCollide,usesLocalNPCImmunity;
        public DamageClass DamageType=DamageClass.Magic;
        public bool CountsAsClass(DamageClass cls) => DamageType==cls;
    }
    public static class Collision {
        public static bool Visible = true;
        public static bool CanHitLine(Vector2 a,int w,int h,Vector2 b,int w2,int h2) => Visible;
    }
    public class NPC {
        public struct HitInfo { public bool Crit; }
        public static bool downedMoonlord,downedAncientCultist,downedGolemBoss,downedPlantBoss,
            downedMechBossAny,downedMechBoss1,downedMechBoss2,downedMechBoss3,downedBoss3,downedQueenBee,downedBoss2,downedBoss1;
        public bool IsNull,active;
        public int width=12,height=12;
        public Vector2 position,Center;
        public bool CanBeChasedBy() => active;
    }
}
namespace Terraria.ModLoader.Config
{
#if !BUNNY_PORTABLE
    public enum ConfigScope { ServerSide, ClientSide }
    public enum ConfigSaveResult { Success, NeedsReload }
#endif
    public abstract class ModConfig {
        public abstract ConfigScope Mode {get;}
        public ModConfig Clone() => (ModConfig)MemberwiseClone();
        public ConfigSaveResult SaveChanges(ModConfig value){
            foreach(var f in value.GetType().GetFields())f.SetValue(this,f.GetValue(value));
            return ConfigSaveResult.Success;
        }
    }
}
namespace Terraria.ModLoader
{
    public class DamageClass { public static readonly DamageClass Magic = new(); }
#if !BUNNY_PORTABLE
    public struct StatModifier {
        public static StatModifier Default => new(){Value=1};
        public float ApplyTo(float damage) => Value*damage;
        public float Value;
        public static StatModifier operator *(StatModifier d,float f) => new(){Value=d.Value*f};
    }
#endif
    public static class ModContent {
        static class ConfigHolder<T> where T:class,new(){internal static T Instance=new();}
        public static T GetInstance<T>() where T:class,new() => ConfigHolder<T>.Instance;
        public static int ProjectileType<T>() where T:ModProjectile => 1;
        public static GameContent.Asset<T> Request<T>(string path) where T:new() => new();
    }
#if !BUNNY_PORTABLE
    public class TooltipLine {
        public string Text;
        public TooltipLine(Mod m,string name,string text){Text=text;}
    }
#endif
    public static class ModLoader {
        public static bool Split;
        public static bool TryGetMod(string id,out Mod value){value=new Mod();return Split&&id=="Split";}
    }
    public class Mod { public string Name => "ArcaneAscension"; public virtual void Unload(){} }
    public class ModSystem { public virtual void OnWorldUnload(){} }
    public class ModItem {
        public Mod Mod = new();
        public int Type=1;
        public Item Item=new();
        public Recipe CreateRecipe() => new();
        public virtual void SetStaticDefaults(){}
        public virtual void SetDefaults(){}
        public virtual void AddRecipes(){}
        public virtual bool? UseItem(Player player) => null;
        public virtual void ModifyTooltips(List<TooltipLine> t){}
        public virtual void UpdateAccessory(Player p,bool hideVisual){}
    }
    public class ModProjectile {
        public Projectile Projectile=new();
        public int Type=1;
        public virtual void SetStaticDefaults(){}
        public virtual void SetDefaults(){}
        public virtual void AI(){}
        public virtual bool PreDraw(Player player,ref Color light) => true;
        public virtual void OnKill(int t){}
        public virtual void OnHitNPC(NPC n,NPC.HitInfo h,int d){}
        public virtual bool OnTileCollide(Vector2 v) => true;
    }
    public class ModPlayer {
        public Player Player=new();
        public virtual void OnEnterWorld(){}
        public virtual void ResetEffects(){}
        public virtual void UpdateDead(){}
        public virtual void PostUpdate(){}
        public virtual void ModifyScreenPosition(){}
        public virtual void OnConsumeMana(Item i,int cost){}
        public virtual void ModifyManaCost(Item i,ref float r,ref float m){}
        public virtual void ModifyWeaponDamage(Item i,ref StatModifier d){}
    }
    public class GlobalItem {
        public Mod Mod=new();
        public virtual void ModifyManaCost(Item i,Player p,ref float r,ref float m){}
        public virtual void ModifyWeaponDamage(Item i,Player p,ref StatModifier d){}
        public virtual float UseSpeedMultiplier(Item i,Player p)=>1;
        public virtual void ModifyTooltips(Item i,List<TooltipLine> t){}
    }
    public class GlobalProjectile {
        public virtual bool InstancePerEntity=>false;
        public virtual bool AppliesToEntity(Projectile p,bool late)=>true;
        public virtual void OnSpawn(Projectile p,IEntitySource s){}
        public virtual void PostAI(Projectile p){}
        public virtual bool PreDraw(Projectile p,Player player,ref Color c)=>true;
        public virtual void OnKill(Projectile p,int t){}
        public virtual void OnHitNPC(Projectile p,NPC n,NPC.HitInfo h,int d){}
    }
    public abstract class PlayerDrawLayer {
        public class Position {}
        public class BeforeParent:Position{public BeforeParent(object o){}}
        public abstract Position GetDefaultPosition();
        public abstract bool GetDefaultVisibility(PlayerDrawSet info);
        protected abstract void Draw(ref PlayerDrawSet info);
        public void Render(ref PlayerDrawSet info) => Draw(ref info);
    }
}
namespace Terraria.ID
{
    public class ProjectileID {
        public const int Count=2000;
        public class Sets{ public static bool[] CultistIsResistantTo=new bool[9000]; }
    }
    public class TileID{ public const int WorkBenches=18, Anvils=16, MythrilAnvil=134, LunarCraftingStation=412; }
    public class DustID{ public const int TintableDustLighted=267; }
    public class ItemUseStyleID{ public const int HoldUp=4; }
}
