// Adapt only native handles. With -p:BunnySource the portable UI tree,
// input processing, tag conversions and layer order come from Bunny Loader.
using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.UI;
namespace Microsoft.Xna.Framework
{
    public readonly record struct Rectangle(int X,int Y,int Width,int Height);
    public struct GameTime {}
}
namespace Terraria.ModLoader.IO
{
#if BUNNY_PORTABLE
    interface TagSerializable {}
    static class TagSerializableIO {
        public static object Serialize(TagSerializable o)=>throw new NotSupportedException();
        public static object Deserialize(Type t,TagCompound c)=>throw new NotSupportedException();
    }
    static class ItemIO {
        public static object Save(Item i)=>throw new NotSupportedException();
        public static Item Load(TagCompound c)=>throw new NotSupportedException();
    }
#else
    public class TagCompound:Dictionary<string,object> {
        public int GetInt(string id)=>TryGetValue(id,out var v)?(int)v:0;
        public int[] GetIntArray(string id)=>TryGetValue(id,out var v)?(int[])v:Array.Empty<int>();
    }
#endif
}
namespace Terraria.ModLoader.Core
{
    static class ItemHooks { public static void Report(string msg,Exception e)=>throw new Exception(msg,e); }
}
namespace Terraria.UI
{
    public enum InterfaceScaleType { Game, UI }
    static class UIInput {
        public record struct Touch(int Sequence,bool Left,bool Right,int X,int Y);
        public record struct Saved();
        public static Vector2 ScreenSize=new(1024,512);
        public static int Sequence=0;
        public static Touch Current=default;
        public static List<Touch> Events=new();
        public static Saved Push(Touch t)=>new();
        public static void Pop(Saved c){}
        public static void Drawn(UserInterface ui){}
    }
    struct GUIInputRegionManager {
        public static GUIInputRegionManager Instance=>new();
        public bool IsNull=>false;
        public static Rectangle Region;
        public void RegisterInputRegion(Rectangle rect)=>Region=rect;
    }
#if !BUNNY_PORTABLE
    public class GameInterfaceLayer(string name,InterfaceScaleType type) {
        public string Name=name; public InterfaceScaleType ScaleType=type;
        public virtual bool Draw()=>true;
    }
    public class LegacyGameInterfaceLayer(string name,Func<bool> draw,InterfaceScaleType type):GameInterfaceLayer(name,type) {
        public override bool Draw()=>draw();
    }
    public record struct CalculatedStyle(float X,float Y,float Width,float Height);
    public struct StyleDimension {
        public float Pixels;
        public void Set(float v,float percent)=>Pixels=v;
    }
    public class UIState:UIElement {}
    public class UserInterface {
        public static UserInterface ActiveInstance=null!;
        public UIState? CurrentState;
        public UserInterface(){ActiveInstance=this;}
        public void SetState(UIState? state)=>CurrentState=state;
        public void Update(GameTime t){}
        public void Draw(SpriteBatch s,GameTime t){}
        public CalculatedStyle GetDimensions()=>new(0,0,UIInput.ScreenSize.X,UIInput.ScreenSize.Y);
    }
    public class UIElement {
        public StyleDimension Width,Height,Top,Left,MinWidth;
        public float HAlign,VAlign;
        public bool IgnoresMouseInteraction;
        public List<UIElement> Children=new();
        public void Append(UIElement e)=>Children.Add(e);
        public void SetPadding(float size){}
        public void RemoveAllChildren()=>Children.Clear();
        public event Action<object,UIElement>? OnLeftClick;
        public void Press()=>OnLeftClick?.Invoke(this,this);
        public virtual void Recalculate(){}
        public CalculatedStyle GetDimensions()=>new(Left.Pixels,Top.Pixels,Width.Pixels,Height.Pixels);
    }
#endif
}
namespace Terraria.GameContent.UI.Elements
{
    public class UIList:UIElement { public bool IsDragging; }
    public class UIPanel:UIElement { public Color BackgroundColor,BorderColor; }
    public class UIImage(Asset<Texture2D> t):UIElement {
        public bool AllowResizingDimensions,ScaleToFit;
        public string Name=t.Value.Name;
    }
    public class UIText(string text,float scale):UIElement {
        public Color TextColor;
        public string Text=text;
        public float Scale=scale,TextOriginX,TextOriginY;
        public bool DynamicallyScaleDownToWidth;
        public event Action? OnInternalTextChange;
        public override void Recalculate(){OnInternalTextChange?.Invoke();base.Recalculate();}
    }
}

static class DrawLog
{
    static readonly Dictionary<string,(int,int)> sizes=new();
    public static (int w,int h) Size(string path) {
        if(sizes.TryGetValue(path,out var pair))return pair;
        using var img=System.IO.File.OpenRead("mod/"+path+".png");
        Span<byte> buf=stackalloc byte[24];
        img.ReadExactly(buf);
        return sizes[path]=(System.Buffers.Binary.BinaryPrimitives.ReadInt32BigEndian(buf[16..]),
            System.Buffers.Binary.BinaryPrimitives.ReadInt32BigEndian(buf[20..]));
    }
    public static List<object>? Capture;
    public static void Draw(Texture2D tex,Vector2 at,Rectangle? box,Color c,float a,Vector2 origin,Vector2 scale){
        var part=box??new Rectangle(0,0,tex.Width,tex.Height);
        if(part.X<0 || part.Y<0 || part.Width<=0 || part.Height<=0 ||
            part.X+part.Width>tex.Width || part.Y+part.Height>tex.Height || !float.IsFinite(a+scale.X+scale.Y+at.X+at.Y))
            throw new Exception("Invalid frame "+tex.Name);
        Capture?.Add(new object[]{tex.Name,at.X,at.Y,part.Y,part.Width,part.Height,c.R,c.G,c.B,c.A,a,origin.X,origin.Y,scale.X,scale.Y});
    }
}
