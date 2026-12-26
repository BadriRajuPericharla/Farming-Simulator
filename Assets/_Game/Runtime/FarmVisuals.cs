using System.Collections.Generic;
using UnityEngine;

public sealed partial class ConnectedWorld
{
    Transform visitor, vehicle, truckModel, tractorModel, gate;
    bool usingTractor;
    Material village;
    readonly Dictionary<string,Mesh> meshes=new();
    readonly Dictionary<FarmState.Plot,Transform> plants=new();
    readonly Dictionary<FarmState.Building,Transform> stations=new();
    readonly ParticleSystem[] effects=new ParticleSystem[4];
    static Vector3 At(FarmState.Plot p)=>new(p.x,.13f,p.z);
    static Vector3 At(FarmState.Building b)=>new(b.x,.02f,b.z);
    static bool Animal(int k)=>k==1 || k==4 || k>=6 && k<=8;
    static readonly Vector3 Parking=new(9,.05f,1);
    static readonly Vector3 ShopDoor=new(6,.1f,75);
    Transform Model(string name,Vector3 position,float scale=1)
    {
        if(!meshes.TryGetValue(name,out var mesh))
        {
            if(name=="AppleTree" || name=="Fence" || name=="Flowers")
                mesh=spawn.parent.Find(name).GetComponent<MeshFilter>().sharedMesh;
            else
                mesh=Resources.Load<GameObject>("Homestead/"+name).GetComponentInChildren<MeshFilter>().sharedMesh;
            meshes[name]=mesh;
        }
        var obj=new GameObject(name);
        obj.transform.position=position;
        obj.transform.localScale=Vector3.one*scale;
        obj.AddComponent<MeshFilter>().sharedMesh=mesh;
        obj.AddComponent<MeshRenderer>().sharedMaterial=village;
        return obj.transform;
    }
    void CreateWorld()
    {
        village=spawn.parent.Find("Tree").GetComponent<MeshRenderer>().sharedMaterial;
        gate=spawn.parent.Find("Gate");
        gate.GetComponent<Collider>().enabled=false;
        visitor=Instantiate(spawn,new Vector3(2.65f,.09f,3.2f),Quaternion.identity);
        visitor.name="Farm visitor";
        visitor.localScale=Vector3.one*.44f;
        visitor.gameObject.SetActive(true);
        MakeEffects();
        foreach(var p in data.plots)MakeField(p);
        foreach(var b in data.buildings)MakeStation(b);
        if(data.truck)truckModel=Model("Truck",Parking);
        if(data.tractor)tractorModel=Model("Tractor",new Vector3(5,.05f,-3));
        if(data.expanded)Expansion();
    }
    void MakeField(FarmState.Plot p)
    {
        art.Shape(PrimitiveType.Cube,"834222",At(p)-Vector3.up*.045f,new Vector3(1.97f,.097f,1.88f));
        UpdatePlant(p);
    }
    void UpdatePlant(FarmState.Plot p)
    {
        plants.TryGetValue(p,out var plant);
        if(p.seed<0)
        {
            if(plant){Destroy(plant.gameObject);plants.Remove(p);}
            return;
        }
        if(!plant)
        {
            plant=new GameObject(FarmState.Goods[p.seed]+" patch").transform;
            plant.position=At(p);
            for(int i=0;i<4;i++)
            {
                var offset=new Vector3(i%2==0?-.43f:.43f,0,i<2?-.43f:.43f);
                Model(FarmState.Goods[p.seed],At(p)+offset).SetParent(plant,true);
            }
            plants.Add(p,plant);
        }
        float remaining=Mathf.Max(0,p.ready-Now)/(float)FarmState.Seconds[p.seed];
        plant.localScale=Vector3.one*(remaining==0?1:remaining<.34f?.76f:remaining<.7f?.49f:.23f);
    }
    void MakeStation(FarmState.Building b)
    {
        var t=Model(FarmState.Structures[b.kind],At(b),b.kind==1?.48f:1);
        t.rotation=Quaternion.Euler(0,180+b.rotation*90,0);
        if(b.kind!=13 && !Animal(b.kind))
        {
            var collider=t.gameObject.AddComponent<BoxCollider>();
            if(b.kind==11){collider.size=new Vector3(.6f,2,.6f);collider.center=Vector3.up;}
        }
        stations[b]=t;
    }
    void Expansion()
    {
        for(int i=0;i<8;i++)Model("Fence",new Vector3(-27+i*2,0,13));
    }
    void MakeEffects()
    {
        var shape=art.Shape(PrimitiveType.Sphere,"FFFFFF",Vector3.zero,Vector3.one);
        shape.gameObject.SetActive(false);
        string[] colors={"B6773E","FFCB30","59CEFF","F9DDAC"};
        for(int i=0;i<effects.Length;i++)
        {
            var ps=new GameObject(new[]{"Soil","Harvest sparkles","Water droplets","Foot dust"}[i]).AddComponent<ParticleSystem>();
            ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            var main=ps.main;main.loop=false;main.playOnAwake=false;main.maxParticles=48;
            main.simulationSpace=ParticleSystemSimulationSpace.World;
            main.startLifetime=new ParticleSystem.MinMaxCurve(.34f,.73f);
            main.startSpeed=new ParticleSystem.MinMaxCurve(.5f,i==3?.95f:3.15f);
            main.startSize=new ParticleSystem.MinMaxCurve(.035f,i==3?.115f:.097f);
            main.gravityModifier=i==3?0:.63f;
            var emission=ps.emission;emission.enabled=false;
            var cone=ps.shape;cone.shapeType=ParticleSystemShapeType.Cone;
            cone.radius=i==3?.14f:.56f;cone.angle=29;
            var size=ps.sizeOverLifetime;size.enabled=true;size.size=new ParticleSystem.MinMaxCurve(1,AnimationCurve.Linear(0,1,1,0));
            ps.transform.rotation=Quaternion.Euler(-90,0,0);
            var r=ps.GetComponent<ParticleSystemRenderer>();r.renderMode=ParticleSystemRenderMode.Mesh;
            r.mesh=shape.GetComponent<MeshFilter>().sharedMesh;
            r.sharedMaterial=art.Paint(colors[i]);
            effects[i]=ps;
        }
    }
    void Burst(Vector3 pos,int kind)
    {
        if(!data.particles)return;
        var ps=effects[kind];ps.transform.position=pos+Vector3.up*(kind==3?.09f:.48f);
        ps.Emit(kind==3?4:24);
    }
    void TickWorld()
    {
        if(player.velocity.sqrMagnitude>1 && !map && !placing)Burst(Feet,3);
        foreach(var pair in stations)
        {
            var b=pair.Key;
            if(Animal(b.kind))
            {
                float time=Time.time*.7f+b.x;
                pair.Value.position=At(b)+new Vector3(Mathf.Sin(time)*.56f,0,Mathf.Cos(time)*.53f);
                pair.Value.rotation=Quaternion.Euler(0,90+time*Mathf.Rad2Deg,0);
            }
            if(b.jobs.Count>0 && b.jobs[0].end<=Now && Time.frameCount%4==0)
                Burst(At(b)+Vector3.up*1.5f,1);
        }
        gate.localRotation=Quaternion.Euler(0,Vector3.Distance(Feet,gate.position)<2.8f?85:0,0);
        if(Vector3.Distance(Feet,visitor.position)<5)
        {
            var facing=Feet-visitor.position;facing.y=0;
            if(facing.sqrMagnitude>.001f)visitor.rotation=Quaternion.LookRotation(facing);
        }
    }
}
