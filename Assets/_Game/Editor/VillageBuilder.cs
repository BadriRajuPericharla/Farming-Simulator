using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using Object=UnityEngine.Object;

[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
public static class VillageBuilder
{
    const string Root="Assets/_Game/";
    const string Kit=Root+"Art/Models/Village/";
    const string Library=Root+"Prefabs/Village/";
    const string Mats=Root+"Art/Materials/";
    static readonly Dictionary<string,GameObject> assets=new();
    static System.Random random;
    static Material palette;
    static Transform layout;
    static float yaw;
    static Material Paint(string hex)
    {
        string path=Mats+"Hue"+hex+".mat";
        var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(mat)return mat;
        if(!ColorUtility.TryParseHtmlString("#"+hex,out var color))throw new Exception(hex);
        mat=new Material(Shader.Find("Universal Render Pipeline/Lit")){color=color};
        mat.SetFloat("_Smoothness",.09f);
        AssetDatabase.CreateAsset(mat,path);
        return mat;
    }

    static void Prepare()
    {
        assets.Clear();
        if(!AssetDatabase.IsValidFolder(Library.TrimEnd('/')))AssetDatabase.CreateFolder(Root+"Prefabs","Village");
        palette=AssetDatabase.LoadAssetAtPath<Material>(Mats+"Village.mat");
        if(!palette)
        {
            palette=new Material(Shader.Find("Universal Render Pipeline/Lit"));
            palette.SetFloat("_Smoothness",.12f);
            palette.SetTexture("_BaseMap",AssetDatabase.LoadAssetAtPath<Texture2D>(Kit+"Palette.png"));
            AssetDatabase.CreateAsset(palette,Mats+"Village.mat");
        }
        var sprout=AssetDatabase.LoadAssetAtPath<GameObject>(Root+"Art/Models/Resources/MeadowKit.fbx");
        var farmer=new GameObject("Sprout");
        foreach(var part in sprout.GetComponentsInChildren<MeshRenderer>())
        {
            if(!new[]{"Body","LegA","LegB","ArmA","ArmB"}.Contains(part.name))continue;
            var o=new GameObject(part.name);
            o.transform.SetParent(farmer.transform,false);
            var mesh=part.GetComponent<MeshFilter>().sharedMesh;
            if(part.name=="LegA")yaw=mesh.bounds.center.z<0?0:180;
            o.AddComponent<MeshFilter>().sharedMesh=mesh;
            o.AddComponent<MeshRenderer>().sharedMaterials=part.sharedMaterials.Select(m=>Paint(m.name.Split('.')[0])).ToArray();
        }
        Store(farmer);
        foreach(var file in Directory.GetFiles(Kit,"*.fbx"))
        {
            string key=Path.GetFileNameWithoutExtension(file);
            var mesh=AssetDatabase.LoadAllAssetsAtPath(Kit+key+".fbx").OfType<Mesh>().Single();
            if(mesh.vertexCount==0 || mesh.subMeshCount!=1)throw new Exception(key+" mesh");
            var obj=new GameObject(key);
            obj.AddComponent<MeshFilter>().sharedMesh=mesh;
            obj.AddComponent<MeshRenderer>().sharedMaterial=palette;
            if(key=="Tree"||key=="AppleTree"||key=="Lamp"||key=="Fountain")
            {
                var col=obj.AddComponent<CapsuleCollider>();
                col.radius=key=="Fountain"?2.18f:key=="Lamp"?.2f:.34f;
                col.height=key=="Fountain"?4.36f:3;
                col.center=Vector3.up*(key=="Fountain"?0:1.5f);
            }
            else if(!new[]{"Flowers","Bush","Cloud","Dust","Tuft"}.Contains(key))
            {
                var col=obj.AddComponent<BoxCollider>();
                if(new[]{"Farmhouse","Cottage","Market","Bakery","Barn","ClockTower"}.Contains(key))
                {
                    col.center=Vector3.up*1.6f;
                    col.size=key=="ClockTower"?new Vector3(3.5f,3.2f,3.5f):new Vector3(5,3.2f,4.2f);
                }
            }
            Store(obj);
        }
    }
    static void Store(GameObject obj)
    {
        assets[obj.name]=PrefabUtility.SaveAsPrefabAsset(obj,Library+obj.name+".prefab");
        Object.DestroyImmediate(obj);
    }
    static GameObject Place(string name,float x,float z,float scale=1,float angle=0,float y=0)
    {
        var o=(GameObject)PrefabUtility.InstantiatePrefab(assets[name],layout);
        o.transform.position=new Vector3(x,y,z);
        o.transform.rotation=Quaternion.Euler(0,yaw+angle,0);
        o.transform.localScale=Vector3.one*scale;
        PrefabUtility.RecordPrefabInstancePropertyModifications(o.transform);
        return o;
    }
    static GameObject Strip(string name,float x,float z,float width,float length,float height,string color=null,float angle=0)
    {
        var o=Place(name,x,z,1,angle,height);
        o.transform.localScale=new Vector3(width/2,1,length/2);
        PrefabUtility.RecordPrefabInstancePropertyModifications(o.transform);
        if(color!=null)
        {
            var r=o.GetComponent<Renderer>();r.sharedMaterial=Paint(color);
            PrefabUtility.RecordPrefabInstancePropertyModifications(r);
        }
        return o;
    }
    static void Marker(string name,float x,float z)
    {
        var t=new GameObject(name).transform;t.SetParent(layout,false);t.position=new Vector3(x,0,z);
    }
    static float Roll(float min,float max)=>Mathf.Lerp(min,max,(float)random.NextDouble());
    static void Border(int radius)
    {
        for(int i=0;i<68;i++)
        {
            float a=i*Mathf.PI/34;
            float d=radius+Roll(-2,2);
            float x=Mathf.Cos(a)*d,z=Mathf.Sin(a)*d;
            Place(i%6==0?"Rocks":i%4==0?"AppleTree":"Tree",x,z,Roll(1.2f,2.2f),i*77);
            Place(i%4==0?"Rocks":"Bush",x*.93f,z*.93f,Roll(1,2),i*51);
            if(i%3==0)
            {
                var hill=GameObject.CreatePrimitive(PrimitiveType.Sphere);
                Object.DestroyImmediate(hill.GetComponent<Collider>());
                hill.name="Rolling hills";hill.transform.SetParent(layout,false);
                hill.transform.position=new Vector3(x*1.5f,-3,z*1.5f);
                hill.transform.localScale=new Vector3(35,Roll(19,38),33);
                hill.GetComponent<Renderer>().sharedMaterial=Paint(i%2==0?"6DBA74":"6FAF99");
            }
        }
    }
    static void Farm()
    {
        Border(57);
        Strip("Path",0,-8,4.6f,26,.023f);
        Strip("Path",3.1f,6.6f,4.6f,11,.03f,null,44);
        Strip("Path",8,12,5,6,.037f);
        Place("Farmhouse",8,17,1.16f,21);
        Place("AppleTree",13,14,1.42f);
        Place("Tree",3,20,1.6f);
        Place("AppleTree",-12,8,1.28f);
        Place("Tree",-16,13,1.6f);
        Place("Bush",-10,6,1.35f);
        Strip("Path",-5,5,5.9f,6.8f,.044f,"995231");
        for(int i=0;i<6;i++)Strip("Path",-7.5f+i,5,.79f,6.35f,.108f,"B96B3E");
        for(int i=0;i<4;i++)Place("Fence",-8.4f,2+i*2,1,90);
        for(int i=0;i<3;i++)
        {
            Place("Fence",-7+i*2,8.8f);
            Place(i==2?"Gate":"Fence",-7+i*2,1.24f);
            Place("Fence",4+i*2,12);
        }
        Strip("Path",9,1,6,8,.03f,"D8B579");
        for(int i=-1;i<=1;i+=2)
        {
            Strip("Path",9+2.3f*i,1,.14f,6,.054f,"FFF4C3");
            Place("Fence",9+2*i,5.1f);
        }
        Marker("Truck parking",9,1);
        Marker("Barn reserve",-21,23);Marker("Storage reserve",22,17);
        Marker("Animal pasture",-23,-18);Marker("Production reserve",28,-12);
        for(int i=0;i<9;i++)
        {
            float x=i%2==0?-2.85f:3.3f;
            Place("Flowers",x+Roll(-.4f,.4f),Roll(-1,1),Roll(.47f,.85f));
        }
        for(int i=0;i<46;i++)
        {
            float side=i%2==0?-1:1;
            Place("Tuft",side*Roll(2.45f,5.9f),Roll(-3,1.1f),Roll(.44f,1.04f),i*47);
            Place("Dust",side*Roll(1.84f,2.26f),Roll(-3,4),Roll(.15f,.6f),i*56,.025f);
        }
        for(int i=0;i<12;i++)Place("Dust",Roll(-1.9f,1.9f),Roll(-2,3),Roll(.09f,.32f),i*46,.03f);
        Place("AppleTree",-6,12,1.29f);
        Place("Bush",-5,11,1.37f);
        Place("Rocks",-3,12,1.06f);
        Place("Tree",18,22,1.45f);
        for(int i=0;i<9;i++)Place("Bush",Roll(11,20),Roll(10,14),Roll(.7f,1.5f));
    }
    static void Town()
    {
        Border(38);
        Strip("Road",0,0,8,66,.02f);
        foreach(int z in new[]{-9,10,25})Strip("Road",0,z,66,6,.026f);
        foreach(int x in new[]{-14,14})Strip("Road",x,0,6,62,.031f);
        Strip("Paving",0,3,23,20,.04f);
        for(int i=-5;i<=5;i++)
        {
            Strip("Road",i*2,3,.022f,20,.047f,"C6AA91");
            Strip("Road",0,3+i*1.88f,23,.022f,.049f,"C6AA91");
        }
        Place("Fountain",-2,4,1.07f,0,.05f);
        Place("ClockTower",-6,17,.89f);
        Place("Tree",-.6f,15,1.25f);
        Place("Bush",.55f,13,1.32f);
        Place("Flowers",.75f,11.8f);
        Place("Tree",-7.6f,12,1.3f);
        Place("Bush",5,6,1.1f);
        Place("Flowers",5,5);
        Place("Market",7,10,1.27f,20);
        Place("Bakery",-10,8,1.18f,-32);
        Sign("SHOP",7,10,20,1.27f);Sign("BAKERY",-10,8,-32,1.18f);
        for(int i=-1;i<=1;i+=2)
        {
            for(int j=0;j<5;j++)
            {
                float z=-17+j*9;
                Place(j%2==0?"Cottage":"Farmhouse",i*21,z,1.17f,90*i);
                Marker("Delivery "+i+"-"+j,i*17.7f,z);
                Place("AppleTree",i*19,z+4,1.14f);
            }
            for(int j=0;j<4;j++)
            {
                Place("Tree",i*10,15+j*4,1.23f);
                Place("Lamp",i*5.45f,-13+j*6,.89f,0,.05f);
                Place("Bench",i*8,1+j*2.9f,1,i*90,.06f);
            }
            Place("Cottage",i*4,21,1.32f);
            Place("AppleTree",i*7,-.6f,1.26f);
            Place("Bush",i*6.8f,-1.7f);
            Place("Flowers",i*6,-2);
            Marker("Customer meeting "+i,i*3,1);
        }
    }
    static void Sign(string value,float x,float z,float angle,float scale)
    {
        var text=new GameObject(value).AddComponent<TextMesh>();
        text.transform.SetParent(layout,false);
        text.transform.rotation=Quaternion.Euler(0,angle,0);
        text.transform.position=new Vector3(x,0,z)+text.transform.rotation*new Vector3(0,3.46f,-2.49f)*scale;
        text.anchor=TextAnchor.MiddleCenter;text.fontSize=64;text.fontStyle=FontStyle.Bold;
        text.characterSize=value=="SHOP"?.09f:.07f;text.text=value;
        text.color=new Color(1,.92f,.58f);
    }
    [MenuItem("Tools/Meadow/Build visual scenes %&#v")]
    public static void Generate()
    {
        if(EditorApplication.isPlaying)throw new Exception("Exit Play Mode first");
        random=new System.Random(761);
        var original=SceneManager.GetActiveScene();
        if(SceneManager.sceneCount!=1 || original.isDirty || string.IsNullOrEmpty(original.path))
            throw new Exception("Open a single saved, unchanged staging scene first.");
        var originalPath=original.path;
        if(originalPath.EndsWith("/Town.unity") || originalPath.EndsWith("/FarmingLand.unity"))
            throw new Exception("Open a staging scene first.");
        try { BuildScenes(); }
        finally { EditorSceneManager.OpenScene(originalPath,OpenSceneMode.Single); }
    }
    static void BuildScenes()
    {
        
        string report="Village import and scene checks\n";
        VillageHud.Import();
        foreach(string name in new[]{"FarmingLand","Town"})
        {
            string path=Root+"Scenes/"+name+".unity";
            if(SceneManager.GetSceneByPath(path).isLoaded)throw new Exception("Close "+name+" before rebuilding");
            bool town=name=="Town";
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            SceneManager.SetActiveScene(scene);
            try
            {
                if(!town)Prepare();
                layout=new GameObject(name+" layout").transform;
                Strip("Path",0,0,180,180,0,"75BF3B");
                for(int i=0;i<5;i++)Place("Cloud",i*17-36,46,Roll(1.5f,2.8f),0,Roll(9,13));
                if(town)Town();else Farm();
                Place("Sprout",0,town?-2:0,.52f,162,.065f);
                var sun=new GameObject("Morning sun").AddComponent<Light>();
                sun.type=LightType.Directional;sun.intensity=1.32f;sun.color=new Color(1,.95f,.84f);
                sun.transform.rotation=Quaternion.Euler(48,-38,0);sun.shadows=LightShadows.Soft;sun.shadowStrength=.54f;
                RenderSettings.sun=sun;RenderSettings.ambientMode=AmbientMode.Flat;
                RenderSettings.ambientLight=new Color(.62f,.68f,.79f);
                RenderSettings.fog=true;RenderSettings.fogMode=FogMode.Linear;
                RenderSettings.fogStartDistance=14;RenderSettings.fogEndDistance=105;
                RenderSettings.fogColor=new Color(.62f,.84f,1);
                var camera=new GameObject("Main Camera").AddComponent<Camera>();camera.tag="MainCamera";
                camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.35f,.75f,1);
                camera.transform.position=new Vector3(0,2.8f,town?-7.7f:-5.7f);
                camera.transform.rotation=Quaternion.Euler(9,0,0);camera.fieldOfView=49;camera.farClipPlane=125;
                VillageHud.Build(town,camera);
                if(!EditorSceneManager.SaveScene(scene,path))throw new Exception(path);
            }
            finally { EditorUtility.ClearProgressBar(); }
            scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);
            try
            {
                SceneManager.SetActiveScene(scene);
                var nodes=scene.GetRootGameObjects().SelectMany(o=>o.GetComponentsInChildren<Transform>()).ToArray();
                foreach(var t in nodes)
                {
                    if(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)>0)throw new Exception("Script "+t.name);
                    if(t.TryGetComponent<MeshFilter>(out var mf)&&!mf.sharedMesh)throw new Exception("Mesh "+t.name);
                    if(t.TryGetComponent<UnityEngine.UI.Image>(out var img)&&!img.sprite)throw new Exception("Sprite "+t.name);
                }
                var cam=nodes.Select(o=>o.GetComponent<Camera>()).Single(c=>c);
                foreach(int w in new[]{1280,1600})Capture(cam,name,w);
                report+=name+" opened, "+nodes.Length+" transforms verified\n";
            }
            finally { EditorUtility.ClearProgressBar(); }
        }
        File.WriteAllText("Logs/VillageValidation.txt",report+assets.Count+" model prefabs\n");
        AssetDatabase.SaveAssets();
    }
    static void Capture(Camera cam,string name,int width)
    {
        var rt=RenderTexture.GetTemporary(width,720,24);
        var prev=RenderTexture.active;
        var image=new Texture2D(width,720,TextureFormat.RGB24,false);
        try
        {
            cam.targetTexture=rt;Canvas.ForceUpdateCanvases();cam.Render();
            RenderTexture.active=rt;image.ReadPixels(new Rect(0,0,width,720),0,0);image.Apply();
            File.WriteAllBytes("Logs/"+name+width+".png",image.EncodeToPNG());
        }
        finally {cam.targetTexture=null;RenderTexture.active=prev;RenderTexture.ReleaseTemporary(rt);Object.DestroyImmediate(image);}
    }
}


