using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

public sealed partial class ConnectedWorld
{
    Transform hud;
    RectTransform panel;
    GameObject curtain;
    Text toast,levelLabel,coinsLabel,gemsLabel,orderLabel;
    RectTransform progress;
    Sprite wood,cream,green,dark;
    Font font;
    float toastUntil;
    int cell;
    bool modal;
    static readonly Color Cocoa=new Color32(76,40,25,255);

    void CreateHud()
    {
        hud=pad.parent;
        if(!EventSystem.current)
        {
            var events=new GameObject("Farm UI input",typeof(EventSystem));
            events.AddComponent<InputSystemUIInputModule>();
        }
        font=hint.font;
        wood=hud.Find("FarmLocation").GetComponent<Image>().sprite;
        cream=hud.Find("QuestPreview").GetComponent<Image>().sprite;
        green=hud.Find("DeliveryButton").GetComponent<Image>().sprite;
        dark=hud.Find("BagButton").GetComponent<Image>().sprite;
        levelLabel=hud.Find("PlayerProfile").GetComponentInChildren<Text>(true);
        progress=(RectTransform)hud.Find("PlayerProfile/Track/Fill");
        coinsLabel=hud.Find("CoinCounter/8,450").GetComponent<Text>();
        gemsLabel=hud.Find("GemCounter/120").GetComponent<Text>();
        orderLabel=hud.Find("OrderPreview/Visit the square").GetComponent<Text>();
        Bind("GearButton",Settings);
        Bind("BagButton",Bag);
        Bind("FarmButton",Farm);
        Bind("SproutButton",Seeds);
        Bind("PinButton",Map);
        Bind("WaterButton",Water);
        Bind("HandButton",Interact);
        Bind("RunButton",()=>{running=!running;Notify(running?"Running":"Walking");});
        Bind("TruckButton",Truck);
        Bind("OrdersButton",Orders);
        Bind("ShopButton",Shop);
        Bind("DeliveryButton",Delivery);
        Bind("CoinCounter",Shop);
        Bind("GemCounter",Materials);
        Bind("PlayerProfile",Materials);
        Bind("QuestPreview",Tasks);
        Bind("OrderPreview",Orders);
        toast=Label(hud,"",0,-131,580,47,22,Color.white);
        var bg=Surface(hud,"Notice",dark,0,-131,590,48);
        toast.transform.SetParent(bg,false);
        toast.rectTransform.anchoredPosition=Vector2.zero;
        bg.GetComponent<Image>().raycastTarget=false;
        toast=bg.GetComponentInChildren<Text>();
        popup=bg.gameObject;
        CreateGuide();
    }
    GameObject popup;
    void Bind(string name,Action call)
    {
        var t=hud.Find(name);
        var button=t.GetComponent<Button>()??t.gameObject.AddComponent<Button>();
        button.targetGraphic=t.GetComponent<Image>();
        if(button.targetGraphic) button.targetGraphic.raycastTarget=true;
        else foreach(var child in t.GetComponentsInChildren<Image>(true)) child.raycastTarget=true;
        button.onClick.AddListener(()=>call());
    }
    RectTransform Rect(Transform parent,string title,float x,float y,float w,float h)
    {
        var rect=new GameObject(title,typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent,false);
        rect.sizeDelta=new Vector2(w,h);rect.anchoredPosition=new Vector2(x,y);
        return rect;
    }
    RectTransform Surface(Transform parent,string name,Sprite sprite,float x,float y,float w,float h)
    {
        var rect=Rect(parent,name,x,y,w,h);
        var image=rect.gameObject.AddComponent<Image>();
        image.sprite=sprite;image.type=Image.Type.Sliced;image.pixelsPerUnitMultiplier=1.5f;
        return rect;
    }
    Text Label(Transform parent,string value,float x,float y,float w,float h,int size,Color color)
    {
        var text=Rect(parent,"Label",x,y,w,h).gameObject.AddComponent<Text>();
        text.font=font;text.fontSize=size;text.fontStyle=FontStyle.Bold;
        text.resizeTextForBestFit=true;text.resizeTextMinSize=15;text.resizeTextMaxSize=size;
        text.alignment=TextAnchor.MiddleCenter;text.color=color;text.text=value;text.raycastTarget=false;
        return text;
    }
    void ButtonAt(Transform parent,string value,float x,float y,float width,Action run,Sprite skin=null)
    {
        var r=Surface(parent,value,skin?skin:wood,x,y,width,60);
        var button=r.gameObject.AddComponent<Button>();
        button.targetGraphic=r.GetComponent<Image>();
        button.onClick.AddListener(()=>run());
        Label(r,value,0,0,width-19,51,22,Color.white).gameObject.AddComponent<Shadow>();
    }
    void Open(string title,string subtitle)
    {
        Close();modal=true;cell=0;
        var shade=Surface(hud,"Backdrop",null,0,0,4400,2400);
        shade.GetComponent<Image>().color=new Color(.08f,.06f,.03f,.54f);
        curtain=shade.gameObject;
        panel=Surface(shade,"Card",cream,0,5,748,566);
        Surface(panel,"Header",wood,0,236,746,94);
        Label(panel,title,0,235,545,63,34,Color.white).gameObject.AddComponent<Shadow>();
        ButtonAt(panel,"X",317,235,63,Close,dark);
        Label(panel,subtitle,0,151,694,70,22,Cocoa);
    }
    void Option(string title,Action run,bool primary=false)
    {
        ButtonAt(panel,title,cell%2==0?-175:175,79-72*(cell/2),335,run,primary?green:wood);
        cell++;
    }
    void Close()
    {
        if(curtain){curtain.SetActive(false);Destroy(curtain);}
        waitingForOrder=false;
        modal=false;dragging=orbiting=false;knob.anchoredPosition=Vector2.zero;
        if(map || placing)ExitOverview();
    }
    void Notify(string message)
    {
        if(!popup)return;
        popup.SetActive(true);popup.transform.SetAsLastSibling();
        toast.rectTransform.anchoredPosition=Vector2.zero;
        ((RectTransform)popup.transform).anchoredPosition=new Vector2(0,modal?-313:-164);
        toast.text=message;toastUntil=Time.unscaledTime+2.8f;
    }
    void Refresh()
    {
        levelLabel.text="Lv. "+data.Level;
        coinsLabel.text=data.coins.ToString();
        gemsLabel.text="0";
        float w=138*Mathf.Clamp01(data.Level==30?1:(data.xp%30)/30f);
        progress.sizeDelta=new Vector2(w,16);
        progress.anchoredPosition=new Vector2(w/2,0);
        count.text=data.chapter<FarmState.Goals.Length?FarmState.Goals[data.chapter]:"Farm complete";
        orderLabel.text=data.loaded?"Go to the shop":"Orders  •  "+data.deliveries;
        Tick();
    }

    void Bag()
    {
        Open("Your bag","Apples  "+data.apples+"    Planks  "+data.boards+"    Silo  "+data.Used(true)+" / "+data.Capacity(true)+"     •     Barn  "+data.Used(false)+" / "+data.Capacity(false));
        for(int i=0;i<data.stock.Length;i++)
            Label(panel,FarmState.Goods[i]+"   "+data.stock[i],(i%3-1)*221,89-i/3*56,212,51,23,Cocoa);
        cell=10;Option("Storage upgrades",Storage);Option("Sell goods",Shop,true);
    }
    void Storage()
    {
        Open("Storage","Each upgrade adds 20 spaces.   •   "+data.coins+" coins");
        Option("Silo  +20   /   40 coins",()=>Upgrade(true));
        Option("Barn  +20   /   40 coins",()=>Upgrade(false));
        Option("View stock",Bag);
        Option("Build a silo",()=>Build(10));
    }
    void Upgrade(bool crops)
    {
        if(data.coins<40){Notify("Need 40 coins");return;}
        data.coins-=40;if(crops)data.silo++;else data.barn++;
        Storage();Commit("Storage increased");
    }
    void Materials()
    {
        Open("Farm progress","Level "+data.Level+"   •   "+data.xp+" XP   •   "+data.deeds+" deeds   •   "+data.boards+" planks");
        Label(panel,"Earn XP by harvesting, selling and delivering.\nEvery 3 harvests earn a plank. Every 2 visitors earn a deed.\nGems have no purchases in this version.",0,35,666,160,21,Cocoa);
        cell=6;Option("Land expansion",Expand);Option("Customer requests",Orders,true);
    }
    void Settings()
    {
        Open("Settings","Progress saves automatically on this device.");
        Option("Particles: "+(data.particles?"On":"Off"),()=>{data.particles=!data.particles;Settings();Commit("Effects updated");});
        Option("Reset camera",()=>{yaw=0;distance=6.3f;Close();});
        Option("Save now",()=>{Close();if(Save())Notify("Farm saved");},true);
        Option("Controls",()=>{
            Open("Controls","Move with the joystick or WASD. Use E or the hand to interact.");
            Label(panel,"Swipe the right side to turn. Pinch or scroll to zoom.\nTap Run to switch speed. Use Farm to place buildings.\nVisit the farm gate to plant and the shop to deliver.",0,15,677,200,22,Cocoa);
            cell=8;Option("Back",Settings);
        });
    }
    void Seeds()
    {
        Open("Seeds","Choose a crop, then use the hand beside a field. Water once to halve the time left.");
        for(int i=0;i<5;i++)
        {
            int id=i;
            Option(FarmState.Goods[id]+"  x"+data.stock[id]+"   •   "+(data.Level<FarmState.CropLevel[id]?"Lv "+FarmState.CropLevel[id]:FarmState.Seconds[id]/60+" min"),
                ()=>{if(data.Level<FarmState.CropLevel[id]){Notify("Reach level "+FarmState.CropLevel[id]);return;}
                    data.selected=id;Close();Commit("Selected "+FarmState.Goods[id]);},data.selected==id);
        }
        Option("Buy seeds",Shop);
        Option("Plant nearby",()=>Batch(false));Option("Harvest nearby",()=>Batch(true));
    }
    void Batch(bool harvest)
    {
        if(data.Level<3){Notify("Area tools unlock at level 3");return;}
        int changed=0;
        foreach(var p in data.plots)
        {
            if(Vector3.Distance(At(p),Feet)>(usingTractor && driving?14:4.2f))continue;
            if(harvest?!p.Ripe(Now):p.seed>=0)continue;
            int before=p.seed;data.Tend(p,Now);
            if(before!=p.seed){changed++;Burst(At(p),harvest?1:0);}
        }
        Close();Commit(changed+" plots updated");
    }
    void Farm()
    {
        Open("Homestead","Level "+data.Level+"   •   "+data.coins+" coins   •   "+data.plots.Count+" plots");
        Option("Build & decorate",()=>Catalogue(0),true);Option("Manage buildings",()=>Buildings(0));
        Option("Seeds",Seeds);Option("Storage",Storage);
        Option("Expand land",Expand);Option("Vehicles",Truck);
        Option("Customer orders",Orders,true);Option("Farm shop",Shop);
        Option("Farm overview",()=>Overview(false));Option("World map",Map);Option("Tasks",Tasks,true);Option("Directions",Directions);
    }
}
