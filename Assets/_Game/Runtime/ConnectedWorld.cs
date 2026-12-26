using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public sealed partial class ConnectedWorld : MonoBehaviour
{
    public Transform spawn, plot;
    public GameObject[] farmWidgets, townWidgets;
    public RectTransform pad, knob, hand;
    public Text hint, count;
    public float townStart;
    Camera view;
    CharacterController player;
    Transform farmer;
    MeadowArt art;
    FarmState data;
    bool dragging, inTown, running, map, driving;
    float yaw, distance=6.3f;
    double nextTick;
    Vector2 lastDrag;
    bool orbiting;
    long Now => DateTimeOffset.UtcNow.ToUnixTimeSeconds();
    string FileName => Path.Combine(Application.persistentDataPath,"homestead-v1.json");
    Vector3 Feet => player.transform.position;
    public bool Blocked => map || modal || placing;
    public float Speed => driving ? (usingTractor ? 6 : 10) : running ? 7 : 4;
    public Vector3 Direction(Vector2 input) => Blocked ? Vector3.zero :
        Quaternion.Euler(0,yaw,0)*new Vector3(input.x,0,input.y);

    void Awake()
    {
        view=GetComponent<Camera>();
        spawn.gameObject.SetActive(false);
        foreach(string path in new[]{FileName,FileName+".bak"})
        {
            if(!File.Exists(path))continue;
            try
            {
                var loaded=JsonUtility.FromJson<FarmState>(File.ReadAllText(path));
                if(loaded?.stock?.Length!=FarmState.Goods.Length || loaded.plots==null || loaded.plots.Count<6 || loaded.buildings==null)continue;
                loaded.RestoreCounters();
                data=loaded;break;
            }
            catch(Exception e){Debug.LogWarning(e.Message);}
        }
        data??=FarmState.NewFarm();
    }

    internal void Begin(CharacterController controller,Transform character,MeadowArt tools)
    {
        player=controller;farmer=character;art=tools;
        CreateWorld();
        CreateHud();
        Refresh();
        Notify("Tap the top guide to choose a destination");
    }
    bool Save()
    {
        if(data==null)return false;
        try
        {
            string path=FileName;
            File.WriteAllText(path+".tmp",JsonUtility.ToJson(data));
            if(File.Exists(path))File.Replace(path+".tmp",path,path+".bak");
            else File.Move(path+".tmp",path);
            return true;
        }
        catch(Exception e){Debug.LogWarning(e.Message);Notify("Could not save progress");return false;}
    }
    void OnApplicationPause(bool pause){if(pause && player)Save();}
    void OnApplicationQuit(){if(player)Save();}
    void Commit(string message)
    {
        Refresh();if(Save())Notify(message);
    }
    public Vector2 ReadStick(out bool action)
    {
        action=false;
        var k=Keyboard.current;
        if(k!=null && k.escapeKey.wasPressedThisFrame)Close();
        if(Blocked)return Vector2.zero;
        var pointer=Pointer.current;
        Vector2 move=Vector2.zero;
        if(pointer!=null)
        {
            Vector2 point=pointer.position.ReadValue();
            if(pointer.press.wasPressedThisFrame)
            {
                dragging=RectTransformUtility.RectangleContainsScreenPoint(pad,point,view);
                orbiting=point.x>Screen.width*.43f && point.x<Screen.width*.88f &&
                    point.y>Screen.height*.33f && point.y<Screen.height*.8f;
                lastDrag=point;
            }
            if(!pointer.press.isPressed)dragging=orbiting=false;
            if(dragging && RectTransformUtility.ScreenPointToLocalPointInRectangle(pad,point,view,out var local))
                move=Vector2.ClampMagnitude(local/60f,1);
            if(orbiting)yaw+=(point.x-lastDrag.x)*180/Screen.width;
            lastDrag=point;
        }
        if(Mouse.current!=null)distance=Mathf.Clamp(distance-Mouse.current.scroll.ReadValue().y*.003f,4,11);
        var screen=Touchscreen.current;
        if(screen!=null && screen.touches[0].press.isPressed && screen.touches[1].press.isPressed && !dragging)
        {
            var a=screen.touches[0];var b=screen.touches[1];
            var span=a.position.ReadValue()-b.position.ReadValue();
            distance=Mathf.Clamp(distance+((span-a.delta.ReadValue()+b.delta.ReadValue()).magnitude-span.magnitude)*.015f,4,11);
            orbiting=false;
        }
        knob.anchoredPosition=move*52f;
        return move;
    }

    public Vector3 ClampPosition(Vector3 position)
    {
        position.z=Mathf.Clamp(position.z,data.expanded?-19.4f:-9.4f,townStart+65);
        if(position.z<townStart)
        {
            float boundary=position.z>22?3.8f:data.expanded?29.8f:13.8f;
            position.x=Mathf.Clamp(position.x,-boundary,boundary);
            return position;
        }
        float limit=Mathf.Lerp(46,31,Mathf.InverseLerp(townStart-10,townStart,position.z));
        position.x=Mathf.Clamp(position.x,-limit,limit);
        return position;
    }
    public void Follow()
    {
        if(!player)return;
        UpdateGarden();
        WalkResidents();
        bool town=Feet.z>=townStart;
        if(town!=inTown)
        {
            foreach(var item in farmWidgets)item.SetActive(!town);
            foreach(var item in townWidgets)item.SetActive(town);
            inTown=town;
        }
        if(driving)
        {
            vehicle.position=Feet;
            vehicle.rotation=farmer.rotation*Quaternion.Euler(0,180,0);
        }
        if(Time.unscaledTimeAsDouble>=nextTick)
        {
            nextTick=Time.unscaledTimeAsDouble+.25;
            Tick();
        }
        if(map || placing)return;
        var focus=Feet+Vector3.up*(driving?1.65f:1);
        float angle=driving?25:18;
        float zoom=driving?distance+3:distance;
        while(angle<81 && Physics.Raycast(focus,Quaternion.Euler(angle,yaw,0)*Vector3.back,zoom))
            angle+=9;
        transform.rotation=Quaternion.Euler(angle,yaw,0);
        transform.position=focus+transform.rotation*Vector3.back*zoom;
    }
    FarmState.Plot Nearest()
    {
        FarmState.Plot best=null;
        float d=2.65f;
        foreach(var p in data.plots)
        {
            float length=Vector3.Distance(Feet,At(p));
            if(length<d){best=p;d=length;}
        }
        return best;
    }
    FarmState.Building NearbyBuilding()
    {
        FarmState.Building best=null;
        float d=3.1f;
        foreach(var b in data.buildings)
        {
            float length=Vector3.Distance(Feet,At(b));
            if(length<d){best=b;d=length;}
        }
        return best;
    }
    public void Interact()
    {
        if(Blocked)return;
        if(driving){if(inTown && data.loaded)Delivery();else Ride(false);return;}
        if((guideMode==2 || guideMode==3) && NearTree(out var guided)){CollectTree(guided);return;}
        var p=Nearest();
        if(p!=null){Tend(p);return;}
        if(NearTree(out var tree)){CollectTree(tree);return;}
        var b=NearbyBuilding();
        if(b!=null){Production(b);return;}
        int neighbour=NeighbourNear();
        if(neighbour>=0){Talk(neighbour);return;}
        if(vehicle && Vector3.Distance(Feet,vehicle.position)<4){Truck();return;}
        if(inTown)Shop();
        else Notify("Move closer to a plot, animal or building");
    }
    void Tend(FarmState.Plot p)
    {
        int old=p.seed;
        string message=data.Tend(p,Now);
        if(old!=p.seed)
        {
            Face(At(p));Burst(At(p),old<0?0:1);
            UpdatePlant(p);Commit(message);
        }
        else Notify(message);
    }
    void Face(Vector3 target)
    {
        var d=Feet-target;d.y=0;
        if(d.sqrMagnitude>.01f)farmer.rotation=Quaternion.LookRotation(d);
        GetComponent<MeadowDemo>().Reach();
    }
    void Water()
    {
        var p=Nearest();
        if(p==null || !data.Water(p,Now)){Notify("Water a growing plot once");return;}
        Face(At(p));Burst(At(p),2);Commit("Watered • remaining time halved");
    }
    void Tick()
    {
        foreach(var field in data.plots)UpdatePlant(field);
        var p=Nearest();
        var b=NearbyBuilding();
        if(driving)hint.text=usingTractor?"Tractor • hand to exit":"Drive to town";
        else if(p!=null)hint.text=p.seed<0?"Plant "+FarmState.Goods[data.selected]:p.Ripe(Now)?"Harvest "+FarmState.Goods[p.seed]:Remaining(p.ready)+(p.watered?"  watered":"  •  water");
        else if(b!=null)hint.text=FarmState.Structures[b.kind]+"  •  E";
        else if(NeighbourNear()>=0)hint.text="Talk to "+neighbours[NeighbourNear()].name;
        else hint.text=data.Ready?"Tap to claim reward":"Tap for tasks";
        if(popup && popup.activeSelf && Time.unscaledTime>toastUntil)popup.SetActive(false);
        UpdateGuide();
        TickWorld();
    }
    string Remaining(long end)
    {
        long t=Math.Max(0,end-Now);
        return t==0?"Ready":(t/60)+":"+(t%60).ToString("00");
    }
}
