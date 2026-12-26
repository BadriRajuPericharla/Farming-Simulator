using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class ConnectedWorld
{
    sealed class OrchardTree
    {
        public string id;
        public bool fruit;
        public Transform trunk;
    }
    readonly List<OrchardTree> orchard=new();
    Text instruction;
    int guideMode;
    static readonly Vector3 GardenEntry=new(-3,0,1);

    void RegisterTrees()
    {
        foreach(Transform t in spawn.parent)
        {
            if(t.name!="Tree" && t.name!="AppleTree")continue;
            Vector3 at=t.position;
            if(Mathf.Abs(at.x)>29 || at.z< -19 || at.z>21)continue;
            orchard.Add(new OrchardTree{trunk=t,fruit=t.name=="AppleTree",
                id="grove/"+Mathf.RoundToInt(at.x*100)+"/"+Mathf.RoundToInt(at.z*100)});
        }
    }
    bool AvailableLand(OrchardTree tree)
    {
        var p=tree.trunk.position;
        return data.expanded || (Mathf.Abs(p.x)<14 && p.z> -10);
    }
    bool NearTree(out OrchardTree result)
    {
        result=null;
        float best=2.75f;
        foreach(var tree in orchard)
        {
            if(!AvailableLand(tree))continue;
            if((guideMode==2 || guideMode==3) && (tree.fruit!=(guideMode==2) || data.TreeReady(tree.id)>Now))continue;
            float d=Vector3.Distance(Feet,tree.trunk.position);
            if(d<best){result=tree;best=d;}
        }
        return result!=null;
    }
    void CollectTree(OrchardTree tree)
    {
        long now=Now;
        if(!data.Gather(tree.id,tree.fruit,now))
        {
            Notify("Gather again in "+Remaining(data.TreeReady(tree.id)));
            return;
        }
        var point=tree.trunk.position;
        Face(point);Burst(point+Vector3.up,tree.fruit?1:0);
        guideMode=0;
        Commit(tree.fruit?"+3 apples • sell at the shop":"+1 plank • save for expansion");
    }

    void CreateGuide()
    {
        var strip=Surface(hud,"Directions",dark,0,210,548,83);
        var button=strip.gameObject.AddComponent<Button>();
        button.targetGraphic=strip.GetComponent<Image>();
        button.onClick.AddListener(Directions);
        instruction=Label(strip,"",0,0,514,70,23,Color.white);
        instruction.gameObject.AddComponent<Shadow>();
    }
    void Directions()
    {
        Open("Where to?","Choose a destination. Directions update as you turn.");
        Option("Current task",()=>GuideTo(0),true);
        Option("Farm customer",()=>GuideTo(1));
        Option("Pick apples",()=>GuideTo(2));
        Option("Gather planks",()=>GuideTo(3));
        Option("Truck parking",()=>GuideTo(4));
        Option("Town shop",()=>GuideTo(5));
        Option("Garden gate",()=>GuideTo(6));
        Option("Task rewards",Tasks);
        Option("Orders",Orders);
        Option("Farm supplies",Shop);
    }
    void GuideTo(int mode)
    {
        guideMode=mode;Close();UpdateGuide();
    }
    static bool InGarden(Vector3 p)=>p.x< -2 && p.x> -8 && p.z>1 && p.z<9;
    Vector3 GardenWaypoint(Vector3 target)
    {
        if(InGarden(Feet) && !InGarden(target))return new Vector3(-3,0,.2f);
        if(InGarden(target) && !InGarden(Feet))
        {
            if(Feet.z>1 && Feet.x>=-2)return new Vector3(-1,0,.25f);
            if(Feet.z>1 && Feet.x<=-8)return new Vector3(-9,0,.25f);
            if(Feet.z>=9)return new Vector3(-.8f,0,10);
            if(Mathf.Abs(Feet.x+3)>.65f)return new Vector3(-3,0,.25f);
            return new Vector3(-3,0,2);
        }
        if(target.z>9 && target.x< -2 && Feet.z<9.6f && Feet.x>=-2)
            return new Vector3(-.75f,0,10.5f);
        if(target.z<1 && Feet.z>9 && Feet.x< -2 && Feet.x> -8)
            return new Vector3(-.8f,0,10);
        return target;
    }
    string Towards(Vector3 destination,string goal,string arrival,float range=2.5f)
    {
        var target=destination;
        if(Feet.z>22 && destination.z<22)target=new Vector3(0,0,20);
        if(Feet.z<22 && destination.z>22)target=new Vector3(0,0,23);
        if(Feet.z>42 && target.z<=20)target=new Vector3(0,0,40);
        if(destination.z>42 && Feet.z>22 && Feet.z<40)target=new Vector3(0,0,42);
        var direct=target;
        target=GardenWaypoint(target);
        var delta=target-Feet;delta.y=0;
        if(target==destination && delta.magnitude<range)return goal+"\n"+arrival;
        float angle=Mathf.DeltaAngle(yaw,Mathf.Atan2(delta.x,delta.z)*Mathf.Rad2Deg);
        string direction=Mathf.Abs(angle)>145?"Behind you":Mathf.Abs(angle)<23?"Straight ahead":
            angle>0?(angle>70?"Right":"Ahead right"):(angle< -70?"Left":"Ahead left");
        return goal+"\n"+direction+"   •   "+Mathf.CeilToInt(delta.magnitude)+" m"+(target!=direct?" via fence":target==destination?"":" to road");
    }
    string TreeGuide(bool fruit)
    {
        OrchardTree target=null;
        float distance=float.MaxValue;
        long earliest=long.MaxValue;
        foreach(var tree in orchard)
        {
            if(tree.fruit!=fruit || !AvailableLand(tree))continue;
            long ready=data.TreeReady(tree.id);
            earliest=System.Math.Min(ready,earliest);
            if(ready>Now)continue;
            float d=Vector3.Distance(Feet,tree.trunk.position);
            if(d<distance){distance=d;target=tree;}
        }
        if(target==null)return earliest==long.MaxValue?"No trees in reach":"Trees regrow in "+Remaining(earliest);
        return Towards(target.trunk.position,fruit?"Apple tree":"Timber tree","Tap hand or E to gather",2.7f);
    }
    string BuyerGuide()
    {
        if(!data.orderPosted)return Towards(MeetingPoint,"Meet "+visitor.name+" at the farm",
            "Arriving in "+Mathf.CeilToInt((1-data.visitProgress)*WalkSeconds)+"s");
        int item=data.requestedCrop;
        string need=visitor.name+" needs 2 "+FarmState.Goods[item];
        if(data.stock[item]<2)return need+"\nUse Seeds or buy from the coin shop";
        return Towards(MeetingPoint,need,"Hand or Orders • Serve "+visitor.name);
    }
    string FieldGuide()
    {
        int stage=data.chapter;
        FarmState.Plot best=null;
        float nearest=float.MaxValue;
        foreach(var p in data.plots)
        {
            if(stage==0 && p.seed>=0 || stage==1 && (p.seed<0 || p.watered || p.Ripe(Now)))continue;
            float d=Vector3.Distance(Feet,At(p));
            if(stage>=2 && (p.seed<0 || !p.Ripe(Now)))d+=p.seed<0?200:100;
            if(d<nearest){best=p;nearest=d;}
        }
        if(best==null)
        {
            best=data.plots.Find(p=>p.seed<0)??data.plots.Find(p=>p.Ripe(Now))??data.plots[0];
        }
        bool outside=!InGarden(Feet);
        if(outside && Vector3.Distance(Feet,GardenEntry)>2 && data.plots.IndexOf(best)<6)
            return Towards(new Vector3(-3,0,2),"Enter the garden gate","Walk through the open gate",1);
        string action=best.seed<0?"Plant "+FarmState.Goods[data.selected]:best.Ripe(Now)?"Harvest "+FarmState.Goods[best.seed]:
            best.watered?"Growing • "+Remaining(best.ready):"Water this bed";
        return Towards(At(best),action,best.seed>=0 && !best.Ripe(Now)?
            (best.watered?"Wait or gather apples":"Tap the watering can"):"Tap hand or E",1.45f);
    }
    string TaskGuide()
    {
        if(data.Ready)return "Task complete • "+FarmState.Goals[data.chapter]+"\nTap the task card to claim";
        switch(data.chapter)
        {
            case 0:case 1:case 2:case 4:return FieldGuide();
            case 3:return BuyerGuide();
            case 5:return "Farm > Build & decorate\nPlace a feed mill on a green cell";
            case 6:
                var station=data.buildings.Find(b=>data.Product(b.kind)>=0);
                if(station==null)return "Farm > Build a feed mill";
                return Towards(At(station),FarmState.Structures[station.kind],
                    station.jobs.Count==0?"Hand • start a job":"Hand • collect in "+Remaining(station.jobs[0].end));
            case 7:return data.Level<5 || data.coins<100?"Earn 100 coins and reach level 5\nHarvest or serve farm customers":"Farm > Vehicles > Buy truck";
            case 8:return data.loaded && driving && !usingTractor?Towards(ShopDoor,"Deliver to the town shop","Tap Deliver",5):
                Towards(Parking,data.loaded?"Drive the loaded truck":"Load 4 "+FarmState.Goods[data.Request(true)],"Farm > Vehicles",3.5f);
            case 9:return "Farm > Expand land • Lv 8, 300 coins\n"+data.deeds+"/3 deeds   "+data.boards+"/10 planks";
            default:return BuyerGuide();
        }
    }
    void UpdateGuide()
    {
        instruction.text=guideMode switch {
            1=>BuyerGuide(),2=>TreeGuide(true),3=>TreeGuide(false),
            4=>Towards(Parking,"Truck parking","Farm > Vehicles"),
            5=>Towards(ShopDoor,"Town shop",data.loaded?"Tap Deliver":"Tap Shop",5),
            6=>Towards(new Vector3(-3,0,2),"Garden gate","Walk in and tap the hand"),
            _=>TaskGuide()
        };
        if(!driving && Nearest()==null && NearTree(out var tree))
            hint.text=data.TreeReady(tree.id)>Now?Remaining(data.TreeReady(tree.id)):tree.fruit?"Pick apples • E":"Gather plank • E";
    }
}
