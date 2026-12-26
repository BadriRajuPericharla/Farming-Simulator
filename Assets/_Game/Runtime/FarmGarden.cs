using UnityEngine;

public sealed partial class ConnectedWorld
{
    Transform perimeter;
    readonly Transform[] neighbours = new Transform[3];
    static readonly string[] Names = { "Pip", "Mira", "Otis" };
    static readonly string[] Greetings = {
        "I bake beside the square. Can you spare some grain for today's loaves?",
        "I'm packing lunch baskets for market day. Let's fill one together.",
        "My crew is mending the west road. They'd love fresh produce."
    };
    Transform visitor => neighbours[data.sales % neighbours.Length];
    float gateAngle;
    BoxCollider gateCollider;

    void PrepareFarm()
    {
        foreach (Transform child in spawn.parent)
        {
            // The furrows sit on the walkable ground. Their decorative lips can snag feet.
            if(child.name=="Path" && child.position.x< -2 && child.position.x> -9 &&
               Mathf.Abs(child.position.z-5)<.1f && child.TryGetComponent<BoxCollider>(out var ridge))
                ridge.enabled=false;
            if (child.name=="Fence" || child.name=="Gate") child.gameObject.SetActive(false);
        }
        // Walk each edge in order. The next span supplies the previous end post.
        var beds = new GameObject("Kitchen garden").transform;
        Rails(beds,-8,1,-4,1);
        Rails(beds,-2,1,-2,9);
        Rails(beds,-2,9,-8,9);
        Rails(beds,-8,9,-8,1);
        Rails(beds,-4,1,-4,1,true);
        gate=Span("SwingGate",beds,new Vector3(-4,0,1),Vector3.right);
        gateCollider=gate.gameObject.AddComponent<BoxCollider>();
        CreateResidents();
        Expansion();
    }

    Transform Span(string asset,Transform parent,Vector3 start,Vector3 direction)
    {
        var t=Model(asset,start);
        var mesh=meshes[asset];
        Vector3 axis=mesh.bounds.center.x<0?Vector3.left:Vector3.right;
        t.rotation=Quaternion.FromToRotation(axis,direction);
        t.SetParent(parent,true);
        return t;
    }

    void Rails(Transform parent,int x,int z,int endX,int endZ,bool postOnly=false)
    {
        var start=new Vector3(x,0,z);
        if(postOnly)
        {
            var post=art.Shape(PrimitiveType.Cube,"CB8844",start+Vector3.up*.55f,new Vector3(.21f,1.1f,.21f));
            post.SetParent(parent,true);
            art.Shape(PrimitiveType.Cube,"F7BE70",start+Vector3.up*1.08f,new Vector3(.26f,.1f,.26f)).SetParent(parent,true);
            return;
        }
        var delta=new Vector3(endX-x,0,endZ-z);
        var direction=delta.normalized;
        for(int i=0;i<delta.magnitude;i+=2) Span("Rail",parent,start+direction*i,direction);
        var box=parent.gameObject.AddComponent<BoxCollider>();
        box.center=start+delta*.5f+Vector3.up*.55f;
        box.size=new Vector3(Mathf.Abs(delta.x)+.2f,1.1f,Mathf.Abs(delta.z)+.2f);
    }

    void Expansion()
    {
        if(perimeter){perimeter.gameObject.SetActive(false);Destroy(perimeter.gameObject);}
        perimeter=new GameObject("Homestead boundary").transform;
        int edge=data.expanded?30:14;
        int south=data.expanded?-20:-10;
        Rails(perimeter,4,22,edge,22);
        Rails(perimeter,edge,22,edge,south);
        Rails(perimeter,edge,south,-edge,south);
        Rails(perimeter,-edge,south,-edge,22);
        Rails(perimeter,-edge,22,-4,22);

        // A fenced lane keeps the town reachable from the smaller holding.
        Rails(perimeter,-4,22,-4,42);
        Rails(perimeter,4,42,4,22);
        Rails(perimeter,-4,42,-4,42,true);
    }

    void UpdateGarden()
    {
        bool near=Vector3.Distance(Feet,new Vector3(-3,0,1))<3;
        gateAngle=Mathf.MoveTowards(gateAngle,near?93:0,Time.deltaTime*185);
        gateCollider.enabled=!near && gateAngle<1;
        gate.rotation=Quaternion.Euler(0,gateAngle+(meshes["SwingGate"].bounds.center.x<0?180:0),0);
    }

    int NeighbourNear()
    {
        int index=-1;
        float best=2.75f;
        for(int i=0;i<neighbours.Length;i++)
        {
            float d=Vector3.Distance(Feet,neighbours[i].position);
            if(d<best){best=d;index=i;}
        }
        return index;
    }

    void Talk(int index)
    {
        if(neighbours[index]==visitor){Orders();return;}
        Open(Names[index],"Willow Lane");
        string[] advice={"Water each bed once to cut its remaining wait in half.",
            "Every second farm order earns a deed for your next parcel.",
            "Harvest three plots to earn a plank. Save ten for the new fence."};
        Label(panel,advice[index]+"\n"+visitor.name+(data.orderPosted?" is waiting at the farm.":" is heading to the farm."),0,28,638,142,24,Cocoa);
        cell=6;Option("Tasks",Tasks,true);Option("Orders",Orders);
    }

    void Tasks()
    {
        bool done=data.chapter>=FarmState.Goals.Length;
        Open(done?"A farm of your own":"Chapter "+(data.chapter+1)+"   /   "+FarmState.Goals.Length,
            done?"Willow Lane is open for business":"Willow Lane   •   "+FarmState.Goals[data.chapter]);
        Label(panel,done?"The town has a new supplier. Keep growing and filling orders.":
            FarmState.Tips[data.chapter]+"\n\nProgress   "+Mathf.Min(data.Progress,FarmState.Targets[data.chapter])+" / "+FarmState.Targets[data.chapter]+"     •     Reward   25 coins + 10 XP",
            0,29,645,150,22,Cocoa);
        cell=6;
        if(!done) Option("Claim reward",()=>{
            if(!data.Claim()){Notify("Finish this task first");return;}
            Burst(Feet,1);Tasks();Commit("Reward collected");
        },data.Ready);
        Option("Customer orders",Orders);Option("Farm",Farm);Option("Seeds",Seeds);Option("Track task",()=>GuideTo(0),true);
    }
}
