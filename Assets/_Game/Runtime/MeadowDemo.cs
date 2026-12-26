using UnityEngine;
using UnityEngine.InputSystem;

public sealed class MeadowDemo : MonoBehaviour
{
    [SerializeField] Shader lit;
    MeadowArt art;
    CharacterController player;
    Transform model, body, crop;
    readonly Transform[] joints = new Transform[4];
    Vector3 bed = new(0, 0, 1);
    ConnectedWorld worldView;
    float stride, speed, reach, growth;
    int harvested;
    bool planted;
    Vector2 stick;
    Vector2 tapDirection;
    float tapUntil; // Keep short taps visible even at a low frame rate.
    bool Nearby => Vector3.Distance(player.transform.position, bed) < 2.5f;

    void Start()
    {
        var world = new GameObject("Apple Meadow").transform;
        art = new MeadowArt(lit, world);
        worldView=GetComponent<ConnectedWorld>();
        if(!worldView)BuildFarm();
        player = new GameObject("Sprout").AddComponent<CharacterController>();
        player.height = 1.65f;
        player.radius = .38f;
        player.center = Vector3.up * .825f;
        player.minMoveDistance = 0;
        player.transform.position = worldView ? worldView.spawn.position : new Vector3(0,0,-1);
        model = new GameObject("Farmer").transform;
        model.SetParent(player.transform, false);
        model.localScale = Vector3.one * .52f;
        if(worldView)model.rotation=Quaternion.Euler(0,162,0);
        body = art.Part("Body", Vector3.zero, model);
        string[] names = { "LegA", "LegB", "ArmA", "ArmB" };
        for (int i=0; i<4; i++)
        {
            var joint = new GameObject(names[i]+" pivot").transform;
            joint.SetParent(model,false);
            joint.localPosition = Vector3.up * (i<2 ? .74f : 1.32f);
            art.Part(names[i], -joint.localPosition, joint);
            joints[i] = joint;
        }
        if(worldView)worldView.Begin(player,model,art);
        var cam = GetComponent<Camera>();
        cam.fieldOfView = 49;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(.53f,.83f,.98f);
        transform.rotation = Quaternion.Euler(25,0,0);
    }

    void BuildFarm()
    {
        var ground = art.Shape(PrimitiveType.Cube,"94C955",Vector3.down*.2f,new Vector3(80,.4f,80));
        ground.GetComponent<Collider>().enabled = true;
        art.Shape(PrimitiveType.Cube,"E9C482",new Vector3(0,0,4),new Vector3(17,.024f,2));
        string[] roofs = {"2E9791","DA593B","697EB9"};
        for(int i=0;i<3;i++)
        {
            int x=(i-1)*6;
            var cottage=art.Part("House",new Vector3(x,0,8),null,roofs[i]);
            var box=cottage.gameObject.AddComponent<BoxCollider>();
            box.center=Vector3.up*1.3f;
            box.size=new Vector3(4,2.6f,3.9f);
            art.Shape(PrimitiveType.Cube,"E9C482",new Vector3(x,0,5.7f),new Vector3(1.6f,.018f,1.7f));
        }
        foreach(int side in new[]{-1,1})
        {
            for(int j=0;j<6;j++)
            {
                var tree=art.Part("Tree",new Vector3(side*(9+j%2),0,j*3-5));
                tree.localScale=Vector3.one*(.86f+.11f*(j%3));
                var trunk=tree.gameObject.AddComponent<CapsuleCollider>();
                trunk.radius=.32f; trunk.height=3; trunk.center=Vector3.up*1.5f;
            }
            for(int j=0;j<3;j++)
                art.Part("Fence",new Vector3(side*5,0,2-j*2)).gameObject.AddComponent<BoxCollider>();
            for(int j=0;j<12;j++)
            {
                var pos=new Vector3(side*(5.5f+j%3),.04f,2-j*.42f);
                art.Shape(PrimitiveType.Sphere,j%2==0?"FFDD59":"FFF3D5",pos,Vector3.one*.23f);
            }
        }
        art.Shape(PrimitiveType.Cube,"91553C",bed,new Vector3(3,.13f,1.65f));
        BuildCrop();
    }

    void BuildCrop()
    {
        crop = new GameObject("Tomatoes").transform;
        crop.position=bed;
        for(int i=-1;i<=1;i++)
        {
            Vector3 p=bed+Vector3.right*i*.92f;
            art.Shape(PrimitiveType.Sphere,"448743",p+Vector3.up*.43f,new Vector3(.82f,.87f,.73f)).SetParent(crop);
            foreach(int sign in new[]{-1,1})
                art.Shape(PrimitiveType.Sphere,"FF482A",p+new Vector3(.19f*sign,.54f+.1f*sign,-.28f),Vector3.one*.32f).SetParent(crop);
        }
        crop.gameObject.SetActive(false);
    }

    Vector2 ReadMove()
    {
        Vector2 move=Vector2.zero;
        var k=Keyboard.current;
        if(k!=null)
        {
            if(k.wKey.isPressed || k.upArrowKey.isPressed) move.y++;
            if(k.sKey.isPressed || k.downArrowKey.isPressed) move.y--;
            if(k.aKey.isPressed || k.leftArrowKey.isPressed) move.x--;
            if(k.dKey.isPressed || k.rightArrowKey.isPressed) move.x++;
            if(k.eKey.wasPressedThisFrame) Interact();
        }
        if(worldView)
        {
            Vector2 drag=worldView.ReadStick(out bool action);
            if(action)Interact();
            return drag.sqrMagnitude>0 ? drag : Vector2.ClampMagnitude(move,1);
        }
        var pointer=Pointer.current;
        if(pointer!=null && pointer.press.isPressed)
        {
            Vector2 pos=pointer.position.ReadValue();
            if(pos.x<Screen.width*.45f)
                move=(pos-Vector2.one*Pad)/(.65f*Pad);
        }
        if(move == Vector2.zero && Time.time < tapUntil) move=tapDirection;
        return Vector2.ClampMagnitude(move,1);
    }

    void Update()
    {
        float dt=Time.deltaTime;
        stick=ReadMove();
        Vector3 direction=worldView ? worldView.Direction(stick) : new Vector3(stick.x,0,stick.y);
        Vector3 target=player.transform.position+direction*(dt*(worldView?worldView.Speed:4));
        if(worldView) target=worldView.ClampPosition(target);
        else
        {
            target.x=Mathf.Clamp(target.x,-8,8);
            target.z=Mathf.Clamp(target.z,-5,5.8f);
        }
        player.Move(target-player.transform.position+Vector3.down*(dt*2));
        if(direction.sqrMagnitude>.001f)
            model.rotation=Quaternion.RotateTowards(model.rotation,Quaternion.LookRotation(-direction),dt*620);
        speed=Mathf.MoveTowards(speed,new Vector2(player.velocity.x,player.velocity.z).magnitude/4,dt*8);
        stride+=dt*speed*11;
        reach=Mathf.Max(0,reach-dt*2);
        float bend=Mathf.Sin(reach*Mathf.PI);
        body.localPosition=Vector3.up*(Mathf.Sin(Time.time*3)*.016f+Mathf.Abs(Mathf.Sin(stride))*.09f*speed-bend*.13f);
        for(int i=0;i<4;i++)
        {
            float swing=Mathf.Sin(stride)*speed*(i==0 || i==3 ? 32 : -32);
            joints[i].localRotation=Quaternion.Euler(swing+(i>=2 ? 58*bend : 0),0,0);
        }
        if(planted)
        {
            growth=Mathf.Min(1,growth+dt/5);
            crop.localScale=Vector3.one*Mathf.Lerp(.2f,1,growth);
        }
    }

    void LateUpdate()
    {
        if(worldView)worldView.Follow();
        else transform.position=player.transform.position+new Vector3(0,5.1f,-7.4f);
    }

    void Interact()
    {
        if(worldView){worldView.Interact();return;}
        if(!Nearby || reach>0 || (planted && growth<1)) return;
        Vector3 toBed = bed - player.transform.position;
        toBed.y = 0;
        if(toBed.sqrMagnitude > .01f) model.rotation = Quaternion.LookRotation(-toBed);
        if(planted) harvested++;
        planted=!planted;
        growth=0;
        reach=1;
        crop.gameObject.SetActive(planted);
    }

    float Pad => Mathf.Min(Screen.height,Screen.width)*.17f;
    void OnGUI()
    {
        if(worldView || !player) return;
        float p=Pad;
        var input=Event.current;
        if(input.type==EventType.KeyDown && input.keyCode==KeyCode.E) Interact();
        if(input.type==EventType.MouseDown || input.type==EventType.MouseDrag)
        {
            Vector2 delta=new(input.mousePosition.x-p, Screen.height-input.mousePosition.y-p);
            if(delta.magnitude < p && delta.magnitude > .12f*p)
            {
                tapDirection=delta.normalized;
                tapUntil=Time.time+.16f;
            }
        }
        var style=new GUIStyle(GUI.skin.box){fontSize=Mathf.RoundToInt(p*.19f),alignment=TextAnchor.MiddleCenter};
        GUI.Box(new Rect(14,14,2.3f*p,.51f*p),"Harvests  "+harvested,style);
        GUI.Box(new Rect(.35f*p,Screen.height-1.65f*p,1.3f*p,1.3f*p),"",style);
        GUI.Box(new Rect((.84f+stick.x*.65f)*p,Screen.height-(1.16f+stick.y*.65f)*p,.32f*p,.32f*p),"");
        string action=!Nearby ? "Go to plot" : !planted ? "Plant" : growth<1 ? "Growing..." : "Harvest";
        if(Keyboard.current!=null) action+="  [E]";
        style.normal.background=GUI.skin.button.normal.background;
        if(GUI.Button(new Rect(Screen.width-2.35f*p,Screen.height-1.4f*p,2.17f*p,.78f*p),action,style))
            Interact();
    }

    public void Reach() => reach=1;
    void OnDestroy() => art?.Dispose();
}
