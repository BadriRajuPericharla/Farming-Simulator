using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
internal static class VillageHud
{
    const string Folder="Assets/_Game/UI/";
    static readonly Color Brown=new Color32(72,40,24,255);
    static readonly Vector2 TL=new(0,1), TR=new(1,1), BL=new(0,0), BR=new(1,0), Mid=new(.5f,.5f);
    static Font font;
    public static void Import()
    {
        font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        foreach(string file in Directory.GetFiles(Folder,"*.png"))
        {
            string path=file.Replace('\\','/');
            var t=(TextureImporter)AssetImporter.GetAtPath(path);
            if(t.textureType==TextureImporterType.Sprite)continue;
            t.textureType=TextureImporterType.Sprite;
            t.spriteImportMode=SpriteImportMode.Single;
            t.alphaIsTransparency=true;
            t.mipmapEnabled=false;
            t.textureCompression=TextureImporterCompression.Uncompressed;
            t.spriteBorder=new Vector4(30,30,30,30);
            t.SaveAndReimport();
        }
    }

    static RectTransform Rect(Transform parent,string name,Vector2 anchor,float x,float y,float w,float h)
    {
        var r=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();
        r.SetParent(parent,false);
        r.anchorMin=r.anchorMax=anchor;
        r.sizeDelta=new Vector2(w,h);
        r.anchoredPosition=new Vector2(x,y);
        return r;
    }
    static RectTransform Pic(Transform parent,string sprite,Vector2 a,float x,float y,float w,float h,bool panel=false)
    {
        var r=Rect(parent,sprite,a,x,y,w,h);
        var image=r.gameObject.AddComponent<Image>();
        image.sprite=AssetDatabase.LoadAssetAtPath<Sprite>(Folder+sprite+".png");
        if(!image.sprite)throw new Exception(sprite);
        image.raycastTarget=false;
        if(panel)
        {
            image.type=Image.Type.Sliced;
            image.pixelsPerUnitMultiplier=1.45f;
            var shadow=r.gameObject.AddComponent<Shadow>();
            shadow.effectDistance=new Vector2(0,-4);
            shadow.effectColor=new Color(0,0,0,.27f);
        }
        return r;
    }
    static void Label(Transform parent,string value,float x,float y,int size,bool dark=false,float width=220)
    {
        var r=Rect(parent,value,Mid,x,y,width,size*1.55f);
        var text=r.gameObject.AddComponent<Text>();
        text.font=font;text.fontStyle=FontStyle.Bold;text.fontSize=size;text.text=value;
        text.alignment=TextAnchor.MiddleCenter;text.raycastTarget=false;
        text.horizontalOverflow=HorizontalWrapMode.Overflow;
        text.color=dark?Brown:Color.white;
        if(!dark)
        {
            var outline=r.gameObject.AddComponent<Outline>();
            outline.effectDistance=new Vector2(1.8f,-1.8f);
            outline.effectColor=Brown;
        }
    }
    static void Control(RectTransform r)
    {
        var image=r.GetComponent<Image>();
        image.raycastTarget=true;
        var button=r.gameObject.AddComponent<Button>();
        button.targetGraphic=image;
        button.navigation=new Navigation{mode=Navigation.Mode.None};
    }
    static void Save(RectTransform r,string name)
    {
        r.name=name;
        var path=Folder+name+".prefab";
        if(!File.Exists(path))PrefabUtility.SaveAsPrefabAssetAndConnect(r.gameObject,path,InteractionMode.AutomatedAction);
        else
        {
            var parent=r.parent;
            Object.DestroyImmediate(r.gameObject);
            PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(path),parent);
        }
    }
    static void Icon(Transform p,string key,string caption,Vector2 a,float x,float y)
    {
        var r=Pic(p,"Dark",a,x,y,86,78,true);
        r.GetComponent<Image>().color=new Color(1,1,1,.77f);
        Control(r);
        Pic(r,key,Mid,0,caption==""?0:17,caption==""?59:69,caption==""?59:69);
        if(caption!="")Label(r,caption,0,-23,21);
        Save(r,key+"Button");
    }
    public static void Build(bool town,Camera camera)
    {
        var canvas=new GameObject("Landscape HUD",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster)).GetComponent<Canvas>();
        canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=1;
        var scaler=canvas.GetComponent<CanvasScaler>();
        scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution=new Vector2(1280,720);
        scaler.screenMatchMode=CanvasScaler.ScreenMatchMode.Expand;
        var p=Rect(canvas.transform,"Safe area",Mid,0,0,0,0);
        p.anchorMin=Vector2.zero;p.anchorMax=Vector2.one;
        p.gameObject.AddComponent<LandscapeInsets>();
        var profile=Rect(p,"Profile",TL,163,-63,280,100);
        Pic(profile,"Dark",Mid,14,0,235,67,true);
        Pic(profile,"Portrait",Mid,-88,0,109,109);
        Label(profile,"Lv. 1",-1,14,24);
        var track=Pic(profile,"Track",Mid,45,-14,144,23,true);
        Pic(track,"Fill",new Vector2(0,.5f),32,0,62,16,true);
        Save(profile,"PlayerProfile");
        for(int i=0;i<2;i++)
        {
            var counter=Pic(p,"Dark",TR,-474+201*i,-54,183,55,true);
            Pic(counter,i==0?"Coin":"Gem",Mid,-66,0,64,64);
            Label(counter,i==0?"8,450":"120",6,0,27);
            var plus=Pic(counter,"Go",Mid,72,0,46,46,true);
            Label(plus,"+",0,1,32);
            Save(counter,i==0?"CoinCounter":"GemCounter");
        }
        Icon(p,"Gear","",TR,-72,-60);
        var loc=Pic(p,"Wood",TL,171,-150,283,61,true);
        Pic(loc,town?"Farm":"Sprout",Mid,-108,0,54,54);
        Label(loc,town?"Town":"Farming Land",24,1,28);
        Save(loc,town?"TownLocation":"FarmLocation");
        var card=Pic(p,"Cream",TL,181,-247,304,111,true);
        Pic(card,town?"Orders":"Cup",Mid,-117,19,49,49);
        Label(card,town?"Customer order":"Main quest",23,21,23,true);
        Label(card,town?"Visit the square":"Explore your farm",0,-20,23,true);
        Save(card,town?"OrderPreview":"QuestPreview");
        var pad=Pic(p,"Stick",BL,130,125,185,185);
        pad.GetComponent<Image>().color=new Color(1,1,1,.56f);
        Pic(pad,"Knob",Mid,0,0,78,78);
        Save(pad,"MovementJoystick");
        Icon(p,"Pin","Map",TR,-72,-164);
        Icon(p,"Hand","",BR,-72,171);
        Icon(p,"Run","",BR,-72,70);
        if(!town)Icon(p,"Water","",BR,-72,272);
        Icon(p,"Bag","Bag",BR,-403,69);
        if(town)
        {
            Icon(p,"Orders","Orders",BR,-297,69);
            Icon(p,"Shop","Shop",BR,-191,69);
            var action=Pic(p,"Go",BR,-295,175,233,73,true);
            Pic(action,"Truck",Mid,-71,2,67,67);
            Label(action,"Deliver",28,0,30);
            Save(action,"DeliveryButton");
        }
        else
        {
            Icon(p,"Farm","Farm",BR,-297,69);
            Icon(p,"Sprout","Seeds",BR,-191,69);
        }
        // Prepared components for the separate map screen.
        for(int i=0;i<2;i++)
        {
            var info=Pic(p,"Cream",TL,188,-358-i*200,320,182,true);
            Pic(info,"Wood",Mid,0,59,320,64,true);
            Label(info,i==0?"Daily challenge":"7 day streak",26,58,26);
            Pic(info,i==0?"Cup":"Gift",Mid,-122,61,70,70);
            Label(info,i==0?"Complete 3 orders":"Day 3 of 7",0,0,23,true);
            var reward=Pic(info,"Reward",Mid,0,-51,194,57,true);
            Label(reward,i==0?"Go":"Rewards",0,0,24,true);
            Control(reward);
            PrefabUtility.SaveAsPrefabAsset(info.gameObject,Folder+(i==0?"DailyChallenge":"Streak")+".prefab");
            Object.DestroyImmediate(info.gameObject);
        }
        if(town)
        {
            var truck=Pic(p,"Dark",BR,-509,69,86,78,true);
            Control(truck);Pic(truck,"Truck",Mid,0,16,68,68);Label(truck,"Truck",0,-23,21);
            Save(truck,"TruckButton");
        }
    }
}
