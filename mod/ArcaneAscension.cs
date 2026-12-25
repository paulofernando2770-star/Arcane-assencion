using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.DataStructures;
using Terraria.ModLoader;
using Terraria.GameContent;

namespace ArcaneAscension;

public sealed class ArcaneAscension : Mod { public override void Unload() => Grimoire.Clear();
}

public sealed class Atlas : ModItem
{
    internal static bool Cinema = true;
    public override void SetDefaults() {
        Item.width=32; Item.height=36; Item.rare=1;
        Item.useStyle=ItemUseStyleID.HoldUp;
        Item.useTime=Item.useAnimation=25;
    }
    public override void AddRecipes() => CreateRecipe().AddIngredient(ItemID.Wood,5)
        .AddTile(TileID.WorkBenches).Register();

    public override bool? UseItem(Player player) {
        if(player.whoAmI==Main.myPlayer) {
            Cinema=!Cinema;
            Main.NewText(Cinema ? "Arcane • Cinema" : "Arcane • Leve",Color.White);
        }
        return true;
    }
    public override void ModifyTooltips(List<TooltipLine> lines) {
        int n=0;
        void Say(string msg) => lines.Add(new TooltipLine(Mod,"Arcane"+(n++),msg));
        Say(Cinema ? "Efeitos • Cinema" : "Efeitos • Leve");
        if(NPC.downedMoonlord) {
            Say("Pós-Lua • Último Prisma");
            Say("Derrote o Senhor da Lua novamente.");
            Say("Armadura de Nebulosa na estação lunar.");
        } else if(NPC.downedAncientCultist) {
            Say("Pilares • Coroa do Vazio");
            Say("12 fragmentos de Nebulosa na estação lunar.");
            Say("Mantenha distância para a magia fazer a curva.");
        } else if(NPC.downedGolemBoss) {
            Say("Pós-Golem • procure a invasão marciana.");
            Say("Disco voador • Charged Blaster Cannon.");
            Say("Para grupos, leve o Sol de Vidro.");
        } else if(NPC.downedPlantBoss) {
            Say("Masmorra • Sol de Vidro");
            Say("8 ectoplasmas + 6 barras de clorofita");
            Say("Use uma bigorna de Hardmode.");
            Say("Cajado Espectral • Ragged Caster na Masmorra.");
        } else if(NPC.downedMechBossAny) {
            Say("Mecânicos • Meridiano");
            Say("10 barras sagradas + 6 almas de luz");
            Say("Use uma bigorna de Hardmode.");
            if(NPC.downedMechBoss1 && NPC.downedMechBoss2 && NPC.downedMechBoss3)
                Say("Use o Meridiano para abrir caminho até a Plantera.");
            else if(!NPC.downedMechBoss1) Say("Contra o Destruidor, alinhe os segmentos.");
            else Say("Use a Maré Astral contra alvos móveis.");
        } else if(Main.hardMode) {
            Say("Hardmode • Maré Astral");
            Say("12 fragmentos de cristal + 6 almas de luz");
            Say("Explore o Sagrado subterrâneo. Use uma bigorna comum.");
            Say("Procure o Emblema de Feiticeiro na Parede de Carne.");
        } else if(NPC.downedBoss3) {
            Say("Masmorra • Lua Cativa");
            Say("1 livro + 15 ossos + 3 estrelas caídas");
            Say("Use uma bigorna comum. A lua persegue alvos.");
            Say("Procure o Míssil Mágico nos baús dourados trancados.");
            Say("Flamelash • baús do Inferno com a chave sombria.");
        } else {
            Say("Início • Broto Celeste na bancada");
            Say("12 madeiras + 2 estrelas caídas");
            Say("Selva • Ferrão Real na bigorna comum");
            Say("6 esporos da selva + 4 ferrões");
            if(NPC.downedQueenBee) Say("A Abelha Rainha também pode dar a Arma de Abelhas.");
            else if(NPC.downedBoss2) Say("Procure meteorito para a arma e o conjunto espacial.");
            else Say("Crie cristais de mana com estrelas caídas.");
        }
    }
}

internal static class Grimoire {
    internal readonly record struct Spell(int Dmg,int Speed,int Save,int School);
    static readonly Dictionary<int,Spell> Table=new();
    static void Group(int school,int dmg,int speed,int save,params int[] ids) {
        foreach(int id in ids) Table.Add(id,new Spell(dmg,speed,save,school));
    }
    static Grimoire() {
        // Each row specifies school, damage, use speed and mana saved in percent.
        Group(1,12,8,10,ItemID.WandofSparking);
        Group(4,10,7,10,ItemID.AmethystStaff);
        Group(3,10,7,10,ItemID.TopazStaff);
        Group(0,8,6,6,ItemID.SapphireStaff);
        Group(2,8,6,6,ItemID.EmeraldStaff,ItemID.Vilethorn);
        Group(1,6,5,5,ItemID.RubyStaff);
        Group(3,6,5,5,ItemID.DiamondStaff,ItemID.AmberStaff);
        Group(0,6,0,10,ItemID.MagicMissile);
        Group(1,5,0,10,ItemID.Flamelash);
        Group(0,4,4,5,ItemID.WaterBolt,ItemID.AquaScepter,ItemID.WeatherPain);
        Group(5,4,5,0,ItemID.SpaceGun);
        Group(4,7,5,6,ItemID.BookofSkulls);
        Group(4,3,0,4,ItemID.DemonScythe,ItemID.ZapinatorGray);
        Group(1,7,6,5,ItemID.FlowerofFire);
        Group(3,5,4,7,ItemID.BeeGun);
        Group(1,5,0,6,ItemID.CrimsonRod);
        Group(5,8,6,6,ItemID.LaserRifle,ItemID.MagicDagger);
        Group(0,8,5,6,ItemID.FrostStaff,ItemID.FlowerofFrost);
        Group(0,4,0,6,ItemID.NimbusRod);
        Group(2,6,4,6,ItemID.PoisonStaff,ItemID.CursedFlames);
        Group(3,2,0,4,ItemID.GoldenShower);
        Group(5,4,0,5,ItemID.CrystalStorm,ItemID.SkyFracture);
        Group(1,3,0,5,ItemID.MeteorStaff,ItemID.ZapinatorOrange);
        Group(4,6,4,6,ItemID.SpiritFlame,ItemID.UnholyTrident);
        Group(4,5,0,6,ItemID.MedusaHead,ItemID.RainbowRod);
        Group(2,5,0,6,ItemID.ClingerStaff,ItemID.VenomStaff);
        Group(2,7,5,6,ItemID.LeafBlower,ItemID.NettleBurst,ItemID.WaspGun);
        Group(0,5,3,5,ItemID.SpectreStaff,ItemID.BlizzardStaff);
        Group(4,6,4,5,ItemID.ShadowbeamStaff,ItemID.BatScepter);
        Group(1,5,3,6,ItemID.InfernoFork,ItemID.HeatRay);
        Group(5,4,0,5,ItemID.MagnetSphere,ItemID.RainbowGun);
        Group(2,5,3,5,ItemID.ToxicFlask);
        Group(5,4,0,5,ItemID.LaserMachinegun,ItemID.ChargedBlasterCannon);
        Group(0,2,0,3,ItemID.RazorbladeTyphoon);
        Group(4,2,0,3,ItemID.NebulaBlaze,ItemID.NebulaArcanum);
        Group(5,0,0,3,ItemID.LastPrism);
    }
    internal static bool Find(Item item,out Spell s) => Table.TryGetValue(item.type,out s);
    static readonly Color[] Colors={new Color(102,211,255),new Color(255,128,60),
        new Color(121,243,136),new Color(255,216,98),new Color(198,128,255),new Color(103,255,230)};
    internal static Color Tint(int school)=>Colors[school];
    internal static Texture2D Ring => ModContent.Request<Texture2D>("ArcaneAscension/Halo").Value;
    static readonly Texture2D?[] Glyphs=new Texture2D?[6];
    internal static Texture2D Glyph(int school) => Glyphs[school] ??= ModContent.Request<Texture2D>("ArcaneAscension/Rune"+school).Value;
    internal static void Clear() => Array.Clear(Glyphs,0,Glyphs.Length);
}
public sealed class ManaTuning : GlobalItem {
    public override void ModifyManaCost(Item item,Player player,ref float reduce,ref float mult) {
        if(Grimoire.Find(item,out var s)) mult*=1f-s.Save/100f;
    }
    public override void ModifyWeaponDamage(Item item,Player player,ref StatModifier damage) {
        if(Grimoire.Find(item,out var s)) damage*=1f+s.Dmg/100f;
    }
    public override float UseSpeedMultiplier(Item item,Player player) =>
        Grimoire.Find(item,out var s) ? 1f+s.Speed/100f : 1f;
    public override void ModifyTooltips(Item item,List<TooltipLine> tooltips) {
        if(!Grimoire.Find(item,out var s)) return;
        string bonus="Arcane";
        if(s.Dmg>0) bonus+=" • dano +"+s.Dmg+"%";
        if(s.Speed>0) bonus+=" • uso +"+s.Speed+"%";
        if(s.Save>0) bonus+=" • mana -"+s.Save+"%";
        tooltips.Add(new TooltipLine(Mod,"ArcaneStats",bonus));
    }
}

// A player layer keeps the cast attached to the character even for rain and beam spells.
public sealed class Invocation : PlayerDrawLayer {
    public override Position GetDefaultPosition()=>new BeforeParent(PlayerDrawLayers.Head);
    public override bool GetDefaultVisibility(PlayerDrawSet drawInfo) =>
        Atlas.Cinema && drawInfo.drawPlayer.itemAnimation>0 &&
        Grimoire.Find(drawInfo.drawPlayer.HeldItem,out _);
    protected override void Draw(ref PlayerDrawSet drawInfo) {
        Player p=drawInfo.drawPlayer;
        if(!Atlas.Cinema || p.itemAnimation<=0 || !Grimoire.Find(p.HeldItem,out var s)) return;
        float t=1f-Math.Clamp((float)p.itemAnimation/Math.Max(1,(int)p.itemAnimationMax),0f,1f);
        float pulse=(float)Math.Sin(t*Math.PI);
        float a=(float)(Main.GameUpdateCount%360)*MathHelper.PiOver4/15f;
        Vector2 center=drawInfo.Center-Main.screenPosition;
        Color ink=Grimoire.Tint(s.School);
        float radius=19+6*pulse;
        drawInfo.DrawDataCache.Add(new DrawData(Grimoire.Ring,center,null,ink*(.26f+.27f*pulse),
            a*p.direction,new Vector2(32,32),radius/30f,SpriteEffects.None,0));
        Texture2D rune=Grimoire.Glyph(s.School);
        for(int i=0;i<3;i++) {
            float b=i*2.094395f-a*p.direction;
            Vector2 pos=center+new Vector2((float)Math.Cos(b),(float)Math.Sin(b))*radius;
            drawInfo.DrawDataCache.Add(new DrawData(rune,pos,null,ink*(.55f+.4f*pulse),
                0f,new Vector2(8,8),.6f+.24f*pulse,SpriteEffects.None,0));
        }
    }
}

public sealed class SpellWake : GlobalProjectile {
    public override bool InstancePerEntity=>true;
    public override bool AppliesToEntity(Projectile entity,bool lateInstantiation) =>
        entity.type>0 && entity.type<ProjectileID.Count;
    int school=-1;
    Vector2 last,older;
    int age;
    static ulong frame;
    static int budget;
    static bool Spend(int cost) {
        ulong now=(ulong)Main.GameUpdateCount;
        if(frame!=now) { frame=now; budget=60; }
        if(budget<cost) return false;
        budget-=cost; return true;
    }
    public override void OnSpawn(Projectile projectile,IEntitySource source) {
        school=-1; age=0;
        if(Main.dedServ || !Atlas.Cinema || projectile.owner<0 || projectile.owner>=Main.maxPlayers || projectile.owner!=Main.myPlayer ||
           !projectile.friendly || projectile.hostile || !projectile.CountsAsClass(DamageClass.Magic)) return;
        if(Grimoire.Find(Main.player[projectile.owner].HeldItem,out var s)) {
            school=s.School;
            last=older=projectile.Center;
        }
    }
    public override void PostAI(Projectile projectile) {
        if(school<0 || !Atlas.Cinema) return;
        age++;
        older=last; last=projectile.Center;
        if(age%3==1 && Spend(1)) {
            Color col=Grimoire.Tint(school);
            Lighting.AddLight(last,col.R/980f,col.G/980f,col.B/980f);
        }
    }
    public override bool PreDraw(Projectile projectile,Player player,ref Color lightColor) {
        if(school<0 || !Atlas.Cinema || age<2) return true;
        Vector2 diff=last-older;
        float len=diff.LengthSquared();
        if(len<1 || len>4096 || !Spend(3)) return true;
        Texture2D glyph=Grimoire.Glyph(school);
        Color col=Grimoire.Tint(school);
        for(int i=1;i<=3;i++) {
            Vector2 loc=last-Main.screenPosition-diff*(i*.65f);
            Main.EntitySpriteDraw(glyph,loc,null,col*(.8f-.16f*i),age*.09f,
                new Vector2(8,8),.96f-i*.18f,SpriteEffects.None);
        }
        return true;
    }
    public override void OnKill(Projectile projectile,int timeLeft) {
        if(school<0 || !Atlas.Cinema || age<3 || !Spend(6)) return;
        for(int i=0;i<6;i++) {
            float a=i*1.047198f+school*.31f;
            Vector2 v=new Vector2((float)Math.Cos(a),(float)Math.Sin(a))*(i%2==0?2.7f:1.4f);
            Dust d=Dust.NewDustPerfect(projectile.Center,DustID.TintableDustLighted,v,0,Grimoire.Tint(school),.95f);
            d.noGravity=true;
        }
    }
}

public abstract class Wand : ModItem {
    public override void SetStaticDefaults() { Item.staff[Type]=true; }
    protected void Init<T>(int damage,int mana,int ticks,int speed,int rarity) where T:ModProjectile {
        Item.DefaultToStaff(ModContent.ProjectileType<T>(),speed,ticks,mana);
        Item.width=Item.height=44; Item.autoReuse=true; Item.rare=rarity;
        Item.SetWeaponValues(damage,3); Item.UseSound=SoundID.Item20;
    }
}

public abstract class Sigil : ModProjectile {
    protected abstract int Kind { get; }
    static readonly int[] Pierce={1,3,1,1,5,3,2};
    static readonly float[] Turn={0,0,.16f,.08f,0,.055f,.21f};
    static readonly Color[] Ink={new Color(83,235,219),new Color(181,247,80),
        new Color(125,172,255),new Color(248,144,234),new Color(255,196,70),
        new Color(255,103,70),new Color(193,128,255)};
    public override void SetStaticDefaults() {
        if(Turn[Kind]>0) ProjectileID.Sets.CultistIsResistantTo[Type]=true;
    }
    int age;
    int target=-1;
    Vector2 origin;
    readonly Vector2[] tail=new Vector2[7];
    public override void SetDefaults() {
        Projectile.width=Projectile.height=12; Projectile.aiStyle=-1;
        Projectile.friendly=true; Projectile.tileCollide=true;
        Projectile.DamageType=DamageClass.Magic; Projectile.timeLeft=105;
        Projectile.penetrate=Pierce[Kind];
        Projectile.usesLocalNPCImmunity=true; Projectile.localNPCHitCooldown=-1;
    }
    public override void AI() {
        Vector2 pos=Projectile.Center;
        if(age==0) origin=pos;
        tail[age%7]=pos;
        float turn=Turn[Kind];
        if(turn>0) {
            if(age%8==0) {
                target=-1; float best=440*440;
                for(int i=0;i<Main.maxNPCs;i++) {
                    NPC npc=Main.npc[i];
                    if(npc.IsNull || !npc.active || !npc.CanBeChasedBy()) continue;
                    float d=Vector2.DistanceSquared(pos,npc.Center);
                    if(d<best && Collision.CanHitLine(pos,1,1,npc.position,npc.width,npc.height)) {
                        target=i; best=d;
                    }
                }
            }
            if(target>=0 && !Main.npc[target].IsNull && Main.npc[target].CanBeChasedBy()) {
                Vector2 diff=Main.npc[target].Center-pos;
                Vector2 v=Projectile.velocity;
                if(diff.LengthSquared()>1f && v.LengthSquared()>0.01f) {
                    float speed=v.Length();
                    float delta=(float)Math.Atan2(diff.Y, diff.X)-(float)Math.Atan2(v.Y,v.X);
                    float radians=Math.Clamp((float)Math.Atan2(Math.Sin(delta),Math.Cos(delta)),-turn,turn);
                    float cos=(float)Math.Cos(radians),sin=(float)Math.Sin(radians);
                    Vector2 steer=new Vector2(v.X*cos-v.Y*sin,v.X*sin+v.Y*cos);
                    if(steer.LengthSquared()>.01f) Projectile.velocity=Vector2.Normalize(steer)*speed;
                }
            }
        }
        if(Kind==0 && age<20) Projectile.velocity*=1.025f;
        if(Kind==3 && age<18) Projectile.velocity*=1.035f;
        age++;
        if(Atlas.Cinema) {
            Color col=Ink[Kind];
            Lighting.AddLight(pos,col.R/510f,col.G/510f,col.B/510f);
        }
    }
    public override bool PreDraw(Player player,ref Color lightColor) {
        Texture2D tex=TextureAssets.Projectile[Type].Value;
        Vector2 pivot=new Vector2(tex.Width/2f,tex.Height/2f);
        Color col=Ink[Kind];
        if(Atlas.Cinema) {
            if(age<16 && age>0) {
                Texture2D ring=ModContent.Request<Texture2D>("ArcaneAscension/Halo").Value;
                Main.EntitySpriteDraw(ring,origin-Main.screenPosition,null,col*(1-age/16f),
                    age*.08f,new Vector2(32,32),.48f+age*.055f,SpriteEffects.None);
            }
            for(int i=Math.Min(age,7);i>0;i--) {
                float f=1-i/8f;
                Main.EntitySpriteDraw(tex,tail[(age-i)%7]-Main.screenPosition,null,col*(f*.65f),
                    (age-i)*.13f,pivot,.3f+f*.65f,SpriteEffects.None);
            }
        }
        Main.EntitySpriteDraw(tex,Projectile.Center-Main.screenPosition,null,Color.White,
            age*.13f,pivot,1f,SpriteEffects.None);
        return false;
    }
    public override void OnKill(int timeLeft) {
        if(!Atlas.Cinema || Main.dedServ) return;
        for(int i=0;i<8;i++) {
            float a=MathHelper.PiOver4*i;
            Vector2 v=new Vector2((float)Math.Cos(a),(float)Math.Sin(a))*(i%2==0?3f:1.6f);
            Dust d=Dust.NewDustPerfect(Projectile.Center,DustID.TintableDustLighted,v,0,Ink[Kind],1.1f);
            d.noGravity=true;
        }
    }
}

public sealed class Sprout : Wand {
    public override void SetDefaults() => Init<SproutStar>(11,4,26,7,1);
    public override void AddRecipes() => CreateRecipe()
        .AddIngredient(ItemID.Wood,12)
        .AddIngredient(ItemID.FallenStar,2)
        .AddTile(TileID.WorkBenches).Register();
}
public sealed class SproutStar : Sigil { protected override int Kind => 0; }

public sealed class Thorn : Wand {
    public override void SetDefaults() => Init<ThornStar>(20,7,25,12,2);
    public override void AddRecipes() => CreateRecipe()
        .AddIngredient(ItemID.JungleSpores,6)
        .AddIngredient(ItemID.Stinger,4)
        .AddTile(TileID.Anvils).Register();
}
public sealed class ThornStar : Sigil { protected override int Kind => 1; }

public sealed class Lune : Wand {
    public override void SetDefaults() => Init<LuneStar>(30,10,26,10,3);
    public override void AddRecipes() => CreateRecipe()
        .AddIngredient(ItemID.Book,1)
        .AddIngredient(ItemID.Bone,15)
        .AddIngredient(ItemID.FallenStar,3)
        .AddCondition(Condition.DownedSkeletron)
        .AddTile(TileID.Anvils).Register();
}
public sealed class LuneStar : Sigil { protected override int Kind => 2; }

public sealed class Tide : Wand {
    public override void SetDefaults() => Init<TideStar>(43,10,21,8,4);
    public override void AddRecipes() => CreateRecipe()
        .AddIngredient(ItemID.CrystalShard,12)
        .AddIngredient(ItemID.SoulofLight,6)
        .AddCondition(Condition.Hardmode)
        .AddTile(TileID.Anvils).Register();
}
public sealed class TideStar : Sigil { protected override int Kind => 3; }

public sealed class Meridian : Wand {
    public override void SetDefaults() => Init<MeridianStar>(58,12,19,17,5);
    public override void AddRecipes() => CreateRecipe()
        .AddIngredient(ItemID.HallowedBar,10)
        .AddIngredient(ItemID.SoulofLight,6)
        .AddCondition(Condition.DownedMechBossAny)
        .AddTile(TileID.MythrilAnvil).Register();
}
public sealed class MeridianStar : Sigil { protected override int Kind => 4; }

public sealed class Sun : Wand {
    public override void SetDefaults() => Init<SunStar>(79,13,18,14,8);
    public override void AddRecipes() => CreateRecipe()
        .AddIngredient(ItemID.Ectoplasm,8)
        .AddIngredient(ItemID.ChlorophyteBar,6)
        .AddCondition(Condition.DownedPlantera)
        .AddTile(TileID.MythrilAnvil).Register();
}
public sealed class SunStar : Sigil { protected override int Kind => 5; }

public sealed class Void : Wand {
    public override void SetDefaults() => Init<VoidStar>(114,14,14,15,10);
    public override void AddRecipes() => CreateRecipe()
        .AddIngredient(ItemID.FragmentNebula,12)
        .AddCondition(Condition.DownedCultist)
        .AddTile(TileID.LunarCraftingStation).Register();
}
public sealed class VoidStar : Sigil { protected override int Kind => 6; }
