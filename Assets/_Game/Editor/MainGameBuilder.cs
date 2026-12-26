using System;
using System.Linq;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object=UnityEngine.Object;

public static class MainGameBuilder
{
    const string Scenes="Assets/_Game/Scenes/";
    const string Output=Scenes+"MainGame.unity";
    const float TownOffset=70;

    static GameObject Root(Scene scene,string name) =>
        scene.GetRootGameObjects().Single(o=>o.name==name);

    static void ClearSeam(Transform layout,bool town)
    {
        foreach(Transform item in layout.Cast<Transform>().ToArray())
        {
            var p=item.position;
            bool facingOther=town ? p.z < -23 : p.z > 31;
            if(item.name=="Rolling hills" && facingOther ||
               facingOther && Mathf.Abs(p.x)<35 && new[]{"Tree","AppleTree","Rocks","Bush"}.Contains(item.name) ||
               town && (item.name=="Sprout" || item.name=="Path" && item.localScale.x>60))
                Object.DestroyImmediate(item.gameObject);
        }
    }

    static void Link(Scene game,Scene source)
    {
        var farm=Root(game,"FarmingLand layout").transform;
        var town=Root(source,"Town layout").transform;
        ClearSeam(farm,false);
        ClearSeam(town,true);
        SceneManager.MoveGameObjectToScene(town.gameObject,game);
        town.position=Vector3.forward*TownOffset;
        var ground=farm.Cast<Transform>().Single(t=>t.name=="Path" && t.localScale.x>60);
        ground.position=Vector3.forward*35;
        ground.localScale=new Vector3(90,1,117);
        PrefabUtility.RecordPrefabInstancePropertyModifications(ground);
        var road=(GameObject)PrefabUtility.InstantiatePrefab(
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Game/Prefabs/Village/Path.prefab"),farm);
        road.name="Town approach";
        road.transform.position=new Vector3(0,.016f,20.5f);
        road.transform.localScale=new Vector3(2.3f,1,17);
        PrefabUtility.RecordPrefabInstancePropertyModifications(road.transform);
        for(int i=0;i<5;i++)
        foreach(int side in new[]{-1,1})
        {
            var tree=(GameObject)PrefabUtility.InstantiatePrefab(
                AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Game/Prefabs/Village/AppleTree.prefab"),farm);
            tree.transform.position=new Vector3(side*(5+i%2),0,24+i*5);
            PrefabUtility.RecordPrefabInstancePropertyModifications(tree.transform);
        }

        var camera=Root(game,"Main Camera");
        var view=camera.AddComponent<ConnectedWorld>();
        view.townStart=TownOffset-33;
        view.spawn=farm.Find("Sprout");
        view.plot=new GameObject("Starter tomatoes").transform;
        view.plot.SetParent(farm,false);
        view.plot.position=new Vector3(-3.5f,.11f,2.45f);
        var hud=Root(game,"Landscape HUD").transform.Find("Safe area");
        var other=Root(source,"Landscape HUD").transform.Find("Safe area");
        view.farmWidgets=new[]{"FarmLocation","QuestPreview","FarmButton","SproutButton","WaterButton"}
            .Select(n=>hud.Find(n).gameObject).ToArray();
        view.townWidgets=new[]{"TownLocation","OrderPreview","OrdersButton","ShopButton","TruckButton","DeliveryButton"}
            .Select(n=>other.Find(n).gameObject).ToArray();
        foreach(var widget in view.townWidgets)
        {
            widget.transform.SetParent(null,false);
            SceneManager.MoveGameObjectToScene(widget,game);
            widget.transform.SetParent(hud,false);
            widget.SetActive(false);
            PrefabUtility.RecordPrefabInstancePropertyModifications(widget);
        }
        view.pad=(RectTransform)hud.Find("MovementJoystick");
        view.knob=(RectTransform)view.pad.Find("Knob");
        view.hand=(RectTransform)hud.Find("HandButton");
        view.hint=hud.Find("QuestPreview/Explore your farm").GetComponent<Text>();
        view.count=hud.Find("QuestPreview/Main quest").GetComponent<Text>();
        var demo=camera.AddComponent<MeadowDemo>();
        var settings=new SerializedObject(demo);
        settings.FindProperty("lit").objectReferenceValue=Shader.Find("Universal Render Pipeline/Lit");
        settings.ApplyModifiedPropertiesWithoutUndo();
    }

    [MenuItem("Tools/Meadow/Create Main Game %&#m")]
    public static void Build()
    {
        if(EditorApplication.isPlaying || File.Exists(Output))throw new InvalidOperationException("MainGame must be new, in Edit Mode");
        var original=SceneManager.GetActiveScene();
        var game=EditorSceneManager.OpenScene(Scenes+"FarmingLand.unity",OpenSceneMode.Additive);
        var town=EditorSceneManager.OpenScene(Scenes+"Town.unity",OpenSceneMode.Additive);
        try
        {
            SceneManager.SetActiveScene(game);
            Link(game,town);
            if(!EditorSceneManager.SaveScene(game,Output,true))throw new IOException(Output);
        }
        finally
        {
            SceneManager.SetActiveScene(original);
            EditorSceneManager.CloseScene(town,true);
            EditorSceneManager.CloseScene(game,true);
        }
        game=EditorSceneManager.OpenScene(Output,OpenSceneMode.Additive);
        try
        {
            var all=game.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<Transform>(true)).ToArray();
            var v=Root(game,"Main Camera").GetComponent<ConnectedWorld>();
            if(!v.spawn || !v.plot || !v.hand || !v.pad || !v.knob || !v.hint || !v.count ||
                v.townWidgets.Concat(v.farmWidgets).Any(o=>!o) ||
                all.Count(t=>t.GetComponent<Camera>())!=1 || all.Count(t=>t.GetComponent<Canvas>())!=1 ||
                all.Any(t=>GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)>0))
                throw new Exception("MainGame reference check failed");
            Physics.SyncTransforms();
            for(int z=0;z<69;z++)
            {
                if(!Physics.Raycast(new Vector3(0,1,z),Vector3.down,1.2f) ||
                    Physics.CheckSphere(new Vector3(0,.88f,z),.39f))
                    throw new Exception("Route blocked or missing at "+z);
            }
            EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(Output,true)}
                .Concat(EditorBuildSettings.scenes.Where(x=>x.path!=Output)).ToArray();
            File.WriteAllText("Logs/MainGameCheck.txt","Reopened MainGame. HUD references, single camera and canvas, and 69 road samples passed.");
        }
        finally{EditorSceneManager.CloseScene(game,true);}
    }
}
