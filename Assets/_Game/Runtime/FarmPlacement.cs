using UnityEngine;
using UnityEngine.InputSystem;

public sealed partial class ConnectedWorld
{
    bool placing;
    int kind,rotation;
    Transform ghost,marker;
    FarmState.Building moving;
    Vector3 candidate;
    GameObject overlay;
    bool oldFog;

    void Catalogue(int page)
    {
        Open("Build & decorate","Choose an item to place on the grid.   •   "+data.coins+" coins");
        for(int i=page*10;i<Mathf.Min(page*10+10,FarmState.Structures.Length);i++)
        {
            int id=i;
            string cost=data.Level<FarmState.Unlock[i]?"Lv "+FarmState.Unlock[i]:FarmState.Cost[i]+" coins";
            Option(FarmState.Structures[i]+"   •   "+cost,()=>Build(id));
        }
        cell=10;Option("Farm",Farm);Option(page==0?"More buildings":"Previous",()=>Catalogue(1-page),true);
    }
    void Build(int id,FarmState.Building existing=null)
    {
        if(inTown || driving){Notify("Return to the farm on foot");return;}
        if(data.Level<FarmState.Unlock[id]){Notify("Unlocks at level "+FarmState.Unlock[id]);return;}
        if(existing==null && data.coins<FarmState.Cost[id]){Notify("Not enough coins");return;}
        Close();placing=true;kind=id;moving=existing;rotation=existing?.rotation??0;
        candidate=existing==null?new Vector3(-6,.02f,-3):At(existing);
        if(existing!=null)stations[existing].gameObject.SetActive(false);
        ghost=id==14?art.Shape(PrimitiveType.Cube,"9F5E38",candidate,new Vector3(2,.14f,2)):
            Model(FarmState.Structures[id],candidate,id==1?.48f:1);
        marker=art.Shape(PrimitiveType.Cube,"81D346",candidate,new Vector3(3,.03f,3));
        CameraAbove(new Vector3(-6,0,0),23,59);
        var tools=Overlay();
        ButtonAt(tools,"Rotate",-228,-298,182,()=>rotation=(rotation+1)%4);
        ButtonAt(tools,"Place",0,-298,222,Place,green);
        ButtonAt(tools,"Cancel",223,-298,183,Close);
        ButtonAt(tools,"West",-335,298,159,()=>Center(-20));
        ButtonAt(tools,"Centre",0,298,170,()=>Center(0));
        ButtonAt(tools,"East",335,298,159,()=>Center(17));
        for(int i=-9;i<=9;i++)
        {
            var line=art.Shape(PrimitiveType.Cube,"BBD887",new Vector3(i*3,.012f,0),new Vector3(.035f,.01f,54));
            line.SetParent(gridRoot);
            line=art.Shape(PrimitiveType.Cube,"BBD887",new Vector3(0,.012f,i*3),new Vector3(54,.01f,.035f));
            line.SetParent(gridRoot);
        }
        Notify("Tap a grid cell • green means available");
    }
    Transform gridRoot;
    void Center(float x)=>transform.position=new Vector3(x,0,0)-transform.forward*70;
    void Update()
    {
        if(!placing)return;
        var p=Pointer.current;
        if(p!=null && p.press.wasPressedThisFrame)
        {
            Vector2 point=p.position.ReadValue();
            if(point.y>Screen.height*.16f && point.y<Screen.height*.84f)
            {
                Ray ray=view.ScreenPointToRay(point);
                if(new Plane(Vector3.up,0).Raycast(ray,out float d))
                {
                    Vector3 pos=ray.GetPoint(d);
                    candidate=new Vector3(Mathf.Round(pos.x/3)*3,.02f,Mathf.Round(pos.z/3)*3);
                }
            }
        }
        ghost.position=candidate;
        ghost.rotation=Quaternion.Euler(0,180+rotation*90,0);
        marker.position=candidate+Vector3.up*.025f;
        marker.GetComponent<Renderer>().sharedMaterial=art.Paint(Valid()?"81D346":"EE503D");
    }
    bool Valid()
    {
        float x=candidate.x,z=candidate.z;
        if(Mathf.Abs(x)>(data.expanded?27:12) || z<(data.expanded?-18:-8) || z>18 || Mathf.Abs(x)<4)return false;
        if(x>0 && x<15 && z>=-4)return false;
        if(x<0 && x>=-9 && z>=0 && z<=10)return false;
        if(Vector3.Distance(Feet,candidate)<2.4f)return false;
        foreach(var b in data.buildings)if(b!=moving && Vector3.Distance(At(b),candidate)<2.95f)return false;
        foreach(var f in data.plots)if(Vector3.Distance(At(f),candidate)<2.6f)return false;
        return !Physics.CheckBox(candidate+Vector3.up*1.52f,new Vector3(1.36f,1.29f,1.36f));
    }
    void Place()
    {
        if(!Valid()){Notify("Choose clear land away from the road");return;}
        if(moving==null)data.coins-=FarmState.Cost[kind];
        if(kind==14)
        {
            var field=new FarmState.Plot{x=candidate.x,z=candidate.z};
            data.plots.Add(field);MakeField(field);
        }
        else
        {
            var b=moving??new FarmState.Building{kind=kind};
            if(moving==null)
            {
                data.buildings.Add(b);
                if(kind==10)data.silo++;
            }
            else Destroy(stations[b].gameObject);
            b.x=candidate.x;b.z=candidate.z;b.rotation=rotation;
            MakeStation(b);moving=null;
        }
        Close();Burst(candidate,1);Commit("Placed "+FarmState.Structures[kind]);
    }
    void Expand()
    {
        Open("West & east parcels","Level 8   •   300 coins   •   3 deeds   •   10 planks");
        Label(panel,"You own "+data.coins+" coins, "+data.deeds+" deeds and "+data.boards+" planks.\nMove the fences out to open the west, east and south parcels.",0,25,643,140,23,Cocoa);
        cell=6;Option("Back",Farm);
        if(!data.expanded)Option("Unlock land",()=>{
            if(data.Level<8 || data.coins<300 || data.deeds<3 || data.boards<10){Notify("Requirements not met yet");return;}
            data.coins-=300;data.deeds-=3;data.boards-=10;data.expanded=true;
            Expansion();Close();Commit("Farm expanded");
        },true);
        else Label(panel,"Owned",166,-139,203,50,22,Cocoa);
    }
    void CameraAbove(Vector3 center,float scale,float tilt)
    {
        oldFog=RenderSettings.fog;RenderSettings.fog=false;
        view.orthographic=true;view.orthographicSize=scale;
        transform.rotation=Quaternion.Euler(tilt,0,0);
        transform.position=center-transform.forward*70;
    }
    RectTransform Overlay()
    {
        foreach(Transform t in hud)if(t.gameObject.activeSelf && t!=popup.transform){hidden.Add(t.gameObject);t.gameObject.SetActive(false);}
        var tools=Rect(hud,"Overview",0,0,1280,720);
        overlay=tools.gameObject;
        gridRoot=new GameObject("Build grid").transform;
        return tools;
    }
    readonly System.Collections.Generic.List<GameObject> hidden=new();
    void Map()=>Overview(true);
    void Overview(bool both)
    {
        Close();map=true;
        CameraAbove(new Vector3(0,0,both?35:0),both?57:25,55);
        var tools=Overlay();
        ButtonAt(tools,"Return",505,303,183,Close);
        ButtonAt(tools,both?"Farm view":"World map",-484,303,238,()=>Overview(!both));
        if(!both)ButtonAt(tools,"Build",0,-295,214,()=>Catalogue(0),green);
        else
        {
            ButtonAt(tools,"Town",213,189,178,Orders);
            ButtonAt(tools,"Farm",-202,-180,178,Farm);
        }
        Label(tools,"You",0,0,106,37,22,Color.white).gameObject.AddComponent<UnityEngine.UI.Shadow>();
        var dot=(RectTransform)tools.GetChild(tools.childCount-1);
        var pos=view.WorldToViewportPoint(Feet);
        var rect=(RectTransform)hud;
        dot.anchoredPosition=new Vector2((pos.x-.5f)*rect.rect.width,(pos.y-.5f)*rect.rect.height);
    }
    void ExitOverview()
    {
        if(moving!=null)stations[moving].gameObject.SetActive(true);
        moving=null;
        if(marker)Destroy(marker.gameObject);
        if(ghost)Destroy(ghost.gameObject);
        if(gridRoot)Destroy(gridRoot.gameObject);
        if(overlay){overlay.SetActive(false);Destroy(overlay);}
        foreach(var o in hidden)o.SetActive(true);
        hidden.Clear();
        RenderSettings.fog=oldFog;
        view.orthographic=false;map=placing=false;
    }
}
