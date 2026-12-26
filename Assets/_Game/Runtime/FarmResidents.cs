using UnityEngine;

public sealed partial class ConnectedWorld
{
    const float WalkSeconds=34;
    readonly Resident[] walkers=new Resident[3];
    static readonly Vector3 MeetingPoint=new(2.55f,.055f,3.65f);
    static Vector3 Home(int i)=>new(i==1?-16.8f:16.8f,.055f,i==2?62:53);

    sealed class Resident
    {
        public Transform root,head,body;
        public Transform[] legs=new Transform[2],arms=new Transform[2];
        public Vector3 bodyBase,headBase;
        public float phase,blend;
        public void Pose(float travel,int index,bool waiting,Vector3 playerPosition,bool returning)
        {
            Vector3 next=Route(index,travel,returning);
            var delta=next-root.position;
            bool walking=delta.sqrMagnitude>.000001f;
            var face=walking?delta:waiting && (playerPosition-next).sqrMagnitude<36?
                playerPosition-next:new Vector3(-Mathf.Sign(next.x),0,-.6f);
            face.y=0;
            if(face.sqrMagnitude>.000001f)
                root.rotation=Quaternion.RotateTowards(root.rotation,Quaternion.LookRotation(face),Time.deltaTime*420);
            root.position=next;
            blend=Mathf.MoveTowards(blend,walking?1:0,Time.deltaTime*8);
            phase+=delta.magnitude*5.7f/root.localScale.x;
            float sway=Mathf.Sin(phase)*blend;
            float breath=Mathf.Sin(Time.time*2.4f+index*2)*(1-blend);
            float lift=.011f*breath+.035f*Mathf.Abs(sway);
            body.localPosition=bodyBase+Vector3.up*lift;
            head.localPosition=headBase+Vector3.up*lift;
            body.localRotation=Quaternion.Euler(3*blend,6*sway,2*sway);
            head.localRotation=Quaternion.Euler(2*breath,-3*sway+7*breath,-2*sway);
            for(int j=0;j<2;j++)
            {
                float side=j==0?1:-1;
                legs[j].localRotation=Quaternion.Euler(side*36*sway,0,0);
                arms[j].localRotation=Quaternion.Euler(-side*31*sway+4*breath,0,side*(5+2*breath));
            }
        }
    }
    static Vector3 Route(int index,float progress,bool returning)
    {
        var home=Home(index);
        var corner=new Vector3(1.65f,.055f,home.z);
        float first=Vector3.Distance(home,corner);
        float distance=progress*(first+Vector3.Distance(corner,MeetingPoint));
        var point=distance<first?Vector3.MoveTowards(home,corner,distance):
            Vector3.MoveTowards(corner,MeetingPoint,distance-first);
        // Keep people on opposite sides of the lane when passing.
        if(returning)point.x-=1.55f*Mathf.Clamp01(Mathf.Min(progress,1-progress)*8);
        return point;
    }
    float Travel(int index)
    {
        if(index==data.sales%3)return data.visitProgress;
        if(data.sales>0 && index==(data.sales-1)%3)return 1-data.visitProgress;
        return 0;
    }
    void CreateResidents()
    {
        for(int i=0;i<3;i++)
        {
            string name=Names[i];
            var root=Instantiate(Resources.Load<GameObject>("Homestead/"+name)).transform;
            root.name=name;
            root.position=Route(i,Travel(i),i!=data.sales%3);
            root.localScale=Vector3.one*(i==2?1.08f:i==1?.9f:1);
            root.rotation=Quaternion.Euler(0,-120,0);
            foreach(var r in root.GetComponentsInChildren<MeshRenderer>())r.sharedMaterial=village;
            neighbours[i]=root;
            var w=walkers[i]=new Resident{root=root,head=root.Find(name+"Head"),body=root.Find(name+"Body")};
            w.headBase=w.head.localPosition;
            w.bodyBase=w.body.localPosition;
            for(int j=0;j<2;j++)
            {
                w.arms[j]=root.Find(name+"Arm"+j);
                w.legs[j]=root.Find(name+"Leg"+j);
            }
        }
    }
    void WalkResidents()
    {
        data.visitProgress=Mathf.MoveTowards(data.visitProgress,1,Time.deltaTime/WalkSeconds);
        PoseResidents();
        if(data.PostOrder())
        {
            if(waitingForOrder && modal)Orders();
            Commit(visitor.name+" arrived • Bring 2 "+FarmState.Goods[data.requestedCrop]);
        }
        if(waitingForOrder && journeyLabel)
            journeyLabel.text=visitor.name+" is walking from town.\nMeet at the farm path in "+Mathf.CeilToInt((1-data.visitProgress)*WalkSeconds)+" seconds.";
    }
    void PoseResidents()
    {
        for(int i=0;i<walkers.Length;i++)
            walkers[i].Pose(Travel(i),i,i==data.sales%3 && data.visitProgress>=1,Feet,i!=data.sales%3);
    }
#if UNITY_EDITOR
    [UnityEditor.MenuItem("Tools/Farm/Check visits and trees")]
    static void CheckResidents()
    {
        var world=FindAnyObjectByType<ConnectedWorld>();
        if(!Application.isPlaying || !world || !world.player)
        {
            Debug.LogWarning("Play MainGame before checking visits.");
            return;
        }
        world.CheckCycle();
    }
    void CheckCycle()
    {
        // Exercise the live rig and positions against a throwaway state in one frame.
        var original=data;
        try
        {
            data=FarmState.NewFarm();
            for(int i=0;i<3;i++)
            {
                data.visitProgress=1;
                PoseResidents();
                if(!data.PostOrder() || Vector3.Distance(visitor.position,MeetingPoint)>.01f)
                    throw new System.Exception("Customer failed to arrive");
                var leaving=visitor;
                if(!data.Visitor().StartsWith("+"))throw new System.Exception("Missing payment");
                data.visitProgress=.5f;
                PoseResidents();
                if(leaving.position.z<20 || visitor.position.z<20 || Vector3.Distance(leaving.position,visitor.position)<1)
                    throw new System.Exception("Routes overlap");
                data.visitProgress=1;
                PoseResidents();
                if(Vector3.Distance(leaving.position,Home(i))>.01f)throw new System.Exception("Return failed");
            }
            foreach(bool fruit in new[]{true,false})
            {
                var tree=orchard.Find(t=>t.fruit==fruit && AvailableLand(t));
                if(tree==null || !data.Gather(tree.id,fruit,Now) || data.Gather(tree.id,fruit,Now))
                    throw new System.Exception("Tree harvest failed");
            }
            Debug.Log("Farm check passed • 3 arrivals, orders and returns • apples and timber");
        }
        finally
        {
            data=original;
            PoseResidents();
        }
    }
#endif
}
