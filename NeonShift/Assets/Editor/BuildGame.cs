using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class BuildGame
{
    const string scene = "Assets/Scenes/Neon.unity";
    static readonly string[] scenes = { scene, "Assets/Scenes/Neon2.unity", "Assets/Scenes/Neon3.unity", "Assets/Scenes/Neon4.unity", "Assets/Scenes/Neon5.unity" };
    static Sprite Art(string name) => AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/"+name+".png");
    static AudioClip Sound(string name) => AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/"+name+".wav");

    static GameObject Place(string sprite, float x, float y, Transform parent = null)
    {
        var obj = new GameObject(sprite);
        obj.transform.parent = parent;
        obj.transform.position = new Vector3(x,y,0);
        var renderer = obj.AddComponent<SpriteRenderer>();
        renderer.sprite = Art(sprite);
        renderer.sortingOrder = sprite=="City" ? -1 : sprite=="Idle" ? 2 : 1;
        return obj;
    }

    static void Wall(Transform parent,float x,float y,float w,float h)
    {
        var wall = new GameObject("Fence");
        wall.transform.parent = parent;
        wall.transform.position = new Vector3(x,y);
        wall.AddComponent<BoxCollider2D>().size = new Vector2(w,h);
    }

    static AnimationClip Clip(string name,string pose,float duration)
    {
        var clip = new AnimationClip {name=name, frameRate=30};
        var binding = EditorCurveBinding.PPtrCurve("",typeof(SpriteRenderer),"m_Sprite");
        AnimationUtility.SetObjectReferenceCurve(clip,binding,new[]{
            new ObjectReferenceKeyframe {time=0,value=Art("Idle")},
            new ObjectReferenceKeyframe {time=duration*.5f,value=Art(pose)},
            new ObjectReferenceKeyframe {time=duration*.5f+.14f,value=Art("Idle")},
            new ObjectReferenceKeyframe {time=duration,value=Art("Idle")}
        });
        var settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime=true;
        AnimationUtility.SetAnimationClipSettings(clip,settings);
        AssetDatabase.CreateAsset(clip,"Assets/Animations/"+name+".anim");
        return clip;
    }

    public static void Create()
    {
        EditorSettings.defaultBehaviorMode=EditorBehaviorMode.Mode2D;
        foreach(string id in AssetDatabase.FindAssets("t:Texture2D",new[]{"Assets/Art"}))
        {
            var importer=(TextureImporter)AssetImporter.GetAtPath(AssetDatabase.GUIDToAssetPath(id));
            importer.textureType=TextureImporterType.Sprite;
            importer.spriteImportMode=SpriteImportMode.Single;
            importer.spritePixelsPerUnit=20;
            importer.filterMode=FilterMode.Point;
            importer.mipmapEnabled=false;
            importer.textureCompression=TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
        }
        var level=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var camera=new GameObject("Main Camera").AddComponent<Camera>();
        camera.tag="MainCamera";
        camera.orthographic=true;
        camera.orthographicSize=4.5f;
        camera.transform.position=new Vector3(0,0,-10);
        camera.clearFlags=CameraClearFlags.SolidColor;
        camera.backgroundColor=new Color32(32,61,64,255);
        camera.gameObject.AddComponent<AudioListener>();
        var city=Place("City",0,0).transform;
        
        Wall(city,0,-3.9f,16,1);
        for(int i=0;i<4;i++)
        {
            var roof=Place("Roof",-5+i*3.3f,-2.225f+i*1.35f,city);
            var box=roof.AddComponent<BoxCollider2D>();
            box.size=new Vector2(3.2f,.45f);
            box.usedByEffector=true;
            roof.AddComponent<PlatformEffector2D>().surfaceArc=150;
        }
        Wall(city,-8,0,1,9);
        Wall(city,8,0,1,9);
        var game=new GameObject("Game Manager").AddComponent<GameManager>();
        game.pickup=Sound("Pick");
        game.hit=Sound("Hit");
        game.victory=Sound("Win");
        var music=game.gameObject.AddComponent<AudioSource>();
        music.clip=Sound("Neon");
        music.volume=.27f;
        music.loop=true;
        var robot=Place("Idle",-6,-2.9f);
        robot.name="Robot";
        robot.AddComponent<Player>().game=game;
        var body=robot.AddComponent<Rigidbody2D>();
        body.gravityScale=2.5f;
        body.freezeRotation=true;
        body.interpolation=RigidbodyInterpolation2D.Interpolate;
        robot.AddComponent<BoxCollider2D>().size=new Vector2(.62f,.84f);
        var controller=AnimatorController.CreateAnimatorControllerAtPath("Assets/Animations/Robot.controller");
        controller.AddParameter("Walking",AnimatorControllerParameterType.Bool);
        var machine=controller.layers[0].stateMachine;
        var idle=machine.AddState("Idle",new Vector3(250,80));
        var walk=machine.AddState("Walk",new Vector3(510,80));
        idle.motion=Clip("Rest","Blink",2);
        walk.motion=Clip("Run","Hop",.36f);
        var start=idle.AddTransition(walk);
        start.duration=0;
        start.AddCondition(AnimatorConditionMode.If,0,"Walking");
        var stop=walk.AddTransition(idle);
        stop.duration=0;
        stop.AddCondition(AnimatorConditionMode.IfNot,0,"Walking");
        robot.AddComponent<Animator>().runtimeAnimatorController=controller;
        var items=new GameObject("Batteries").transform;
        foreach(var point in new[]{new Vector2(-5,-1.45f),new Vector2(-1.7f,-.1f),new Vector2(1.6f,1.25f),new Vector2(4.9f,2.6f),new Vector2(6,-2.85f)})
        {
            var battery=Place("Battery",point.x,point.y,items);
            battery.AddComponent<Battery>();
            var c=battery.AddComponent<CircleCollider2D>();
            c.radius=.32f;
            c.isTrigger=true;
        }
        var enemies=new GameObject("Patrols").transform;
        foreach(float y in new[]{-2.93f,.98f})
        {
            var enemy=Place("Drone",y<0 ? 1 : 2,y,enemies);
            enemy.AddComponent<Patrol>();
            enemy.AddComponent<Rigidbody2D>().bodyType=RigidbodyType2D.Kinematic;
            var c=enemy.AddComponent<CircleCollider2D>();
            c.radius=.31f;
            c.isTrigger=true;
        }
        EditorSceneManager.SaveScene(level,scene);
        EditorBuildSettings.scenes=System.Array.ConvertAll(scenes, path => new EditorBuildSettingsScene(path,true));
        PlayerSettings.productName="Neon Shift";
        PlayerSettings.companyName="NeonLab";
        PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
        PlayerSettings.defaultScreenWidth=960;
        PlayerSettings.defaultScreenHeight=540;
        PlayerSettings.resizableWindow=false;
        AssetDatabase.SaveAssets();
        Build();
    }

    public static void Build()
    {
        var report=BuildPipeline.BuildPlayer(scenes,"Build/Neon.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
        if(report.summary.result!=BuildResult.Succeeded) throw new System.Exception("Build failed");
    }
}






