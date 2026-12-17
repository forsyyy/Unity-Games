using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using System.Collections.Generic;
using static UnityEngine.PrimitiveType;

public static class Forge {
 static Dictionary<string,Material> paints=new();
 static Vector3 V(float x,float y,float z)=>new(x,y,z);
 static Transform Group(string name, Vector3 pos, Transform p=null){
  var t=new GameObject(name).transform;t.SetParent(p,false);t.localPosition=pos;return t;
 }
 static Transform Part(Transform p,PrimitiveType type,string color,Vector3 pos,float x,float y,float z,float roll=0){
  var o=GameObject.CreatePrimitive(type); Object.DestroyImmediate(o.GetComponent<Collider>());
  var t=o.transform;t.SetParent(p,false);t.localPosition=pos;t.localScale=V(x,y,z);t.localEulerAngles=V(0,0,roll);
  if(!paints.TryGetValue(color,out var m)){
   ColorUtility.TryParseHtmlString("#"+color,out var c);
   m=new Material(Shader.Find("Standard")){color=c};m.SetFloat("_Glossiness",0);
   AssetDatabase.CreateAsset(m,"Assets/Art/Materials/"+color+".mat");paints[color]=m;
  }
  o.GetComponent<Renderer>().sharedMaterial=m;return t;
 }
 const string gold="FFB436",dark="302142",blue="6244D8",green="8DCD38",paper="FFF0B4";
 static AnimatorController Anim(){
  var existing=AssetDatabase.LoadAssetAtPath<AnimatorController>("Assets/Animations/Mage.controller"); if(existing)return existing;
  var ac=AnimatorController.CreateAnimatorControllerAtPath("Assets/Animations/Mage.controller");
  var sm=ac.layers[0].stateMachine;
  ac.AddParameter("Mode",AnimatorControllerParameterType.Int);
  for(int i=0;i<3;i++){
   string name=new[]{"Idle","Walk","Cast"}[i];
   var clip=new AnimationClip{name=name};float d=new[]{1.5f,.38f,.28f}[i];
   void Curve(string path,string prop,float a,float b){
    clip.SetCurve(path,typeof(Transform),prop,new AnimationCurve(new Keyframe(0,a),new Keyframe(d/2,b),new Keyframe(d,a)));
   }
   Curve("Body","localPosition.y",0,i==1?.16f:.05f);
   Curve("Body/Hand","localPosition.z",.24f,i==2?.87f:.3f);
   Curve("Body/L","localPosition.z",0,i==1?.28f:0);
   Curve("Body/R","localPosition.z",0,i==1?-.28f:0);
   var opt=AnimationUtility.GetAnimationClipSettings(clip);opt.loopTime=true;AnimationUtility.SetAnimationClipSettings(clip,opt);
   AssetDatabase.CreateAsset(clip,"Assets/Animations/"+name+".anim");
   var s=sm.AddState(name,V(320,80+i*80,0));s.motion=clip;
   var tr=sm.AddAnyStateTransition(s);tr.canTransitionToSelf=false;tr.duration=.04f;tr.hasFixedDuration=true;tr.hasExitTime=false;tr.AddCondition(AnimatorConditionMode.Equals,i,"Mode");
  }return ac;
 }
 static Rigidbody Actor(Vector3 pos,bool mage){
  var root=Group(mage?"Mage":"Goblin",pos);
  var rb=root.gameObject.AddComponent<Rigidbody>();rb.constraints=RigidbodyConstraints.FreezeRotation;rb.interpolation=RigidbodyInterpolation.Interpolate;
  var col=root.gameObject.AddComponent<CapsuleCollider>();col.radius=.46f;col.height=1.6f;col.center=Vector3.up*.8f;
  var b=Group("Body",Vector3.zero,root);
  Part(b,Cylinder,mage?blue:"99402D",V(0,.62f,0),.88f,.4f,.81f);
  Part(b,Cylinder,gold,V(0,.54f,0),.91f,.065f,.85f);
  Part(b,Sphere,mage?dark:green,V(0,1.27f,0),1.16f,1,1);
  foreach(int k in new[]{-1,1}){
   Part(b,Sphere,dark,V(k*.24f,.17f,0),.41f,.33f,.52f).name=k<0?"L":"R";
   Part(b,Sphere,mage?gold:dark,V(k*.2f,1.34f,.465f),.14f,.23f,.1f);
   Part(b,Sphere,mage?gold:green,V(k*.48f,.85f,.24f),.34f,.38f,.36f).name=k==1?"Hand":"Left";
   if(!mage){
    Part(b,Sphere,green,V(k*.64f,1.36f,0),.66f,.31f,.22f,30*k);
    Part(b,Cube,dark,V(k*.22f,1.49f,.45f),.35f,.09f,.09f,22*k);
    Part(b,Cube,paper,V(k*.17f,1.07f,.45f),.12f,.2f,.12f);
   }
  }
  if(mage){
   Part(b,Cylinder,blue,V(0,1.66f,0),1.63f,.075f,1.63f,-7);
   Part(b,Cylinder,gold,V(0,1.84f,0),1,.12f,1,-7);
   for(int j=0;j<5;j++)Part(b,Cylinder,blue,V(-j*j*.021f,2+j*.14f,0),.93f-j*.16f,.11f,.93f-j*.16f,j*8);
   Part(b,Sphere,gold,V(-.55f,2.61f,0),.25f,.25f,.25f);
   root.gameObject.AddComponent<Animator>().runtimeAnimatorController=Anim();
  }
  return rb;
 }
 static Transform Scroll(Vector3 pos){
  var t=Group("Scroll",pos);
  Part(t,Cylinder,paper,Vector3.zero,.42f,.54f,.42f,61);
  foreach(int k in new[]{-1,0,1})Part(t,Cylinder,k==0?"DF3143":gold,V(-k*.42f,k*.233f,0),.49f,.08f,.49f,61);
  return t;
 }
 [MenuItem("Game/Rebuild Windows")]
 public static void Build(){
  paints.Clear();var scene=EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects);
  var cam=Camera.main;cam.orthographic=true;cam.transform.position=V(0,24,-18);cam.transform.LookAt(Vector3.zero);
  cam.backgroundColor=new Color(.14f,.22f,.33f);cam.clearFlags=CameraClearFlags.SolidColor;
  RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;RenderSettings.ambientLight=new Color(.69f,.69f,.8f);
  var sun=Object.FindFirstObjectByType<Light>();sun.transform.rotation=Quaternion.Euler(55,-32,0);sun.shadows=LightShadows.Soft;
  var env=Group("Grove",Vector3.zero);
  Part(env,Cube,"72BC62",V(0,-.5f,0),23,1,17).gameObject.AddComponent<BoxCollider>();
  Random.InitState(27);
  foreach(int k in new[]{-1,1})foreach(bool side in new[]{false,true}){
   var wall=Group("Boundary",side?V(k*10.5f,1,0):V(0,1,k*7.5f),env);
   wall.gameObject.AddComponent<BoxCollider>().size=side?V(1,3,18):V(24,3,1);
   for(int i=-10;i<=10;i+=2){
    if(side&&Mathf.Abs(i)>6)continue;
    var tree=Group("Pine",side?V(k*11,0,i):V(i,0,k*8),env);
    float h=Random.Range(.7f,k<0&&!side?.93f:1.6f);
    Part(tree,Cylinder,"754044",V(0,.45f,0),.55f,.5f,.55f);
    Part(tree,Sphere,"16745D",V(0,h,0),2.45f,h*1.7f,2.3f);
    Part(tree,Sphere,"33965A",V(0,h*1.75f,0),1.75f,h*1.56f,1.75f);
   }
  }
  for(int i=0;i<95;i++)Part(env,Cylinder,i%6==0?paper:"9ED454",V(Random.Range(-10f,10f),.018f,Random.Range(-7f,7f)),.17f,.02f,.13f);
  for(int i=0;i<8;i++)Part(env,Cylinder,"DAC58A",V(.16f*(i%2),.01f,i-5),1.55f,.02f,1.16f);
  var g=Group("Game Manager",Vector3.zero).gameObject.AddComponent<GameManager>();
  g.mage=Actor(V(0,0,-5),true);
  g.altar=Group("Altar",V(0,0,4));
  Part(g.altar,Cylinder,"544771",V(0,.25f,0),4,.25f,3).gameObject.AddComponent<BoxCollider>();
  Part(g.altar,Cylinder,gold,V(0,.54f,0),3.9f,.05f,2.9f);
  Part(g.altar,Cylinder,"877BB1",V(0,.65f,0),3.8f,.07f,2.8f);
  g.gem=Part(g.altar,Cube,"493A68",V(0,1.85f,.42f),.94f,.94f,.94f);
  g.gem.localEulerAngles=V(35,0,45);
  g.lightGem=g.gem.gameObject.AddComponent<Light>();g.lightGem.type=LightType.Point;g.lightGem.color=Color.cyan;g.lightGem.range=6;g.lightGem.intensity=5;g.lightGem.enabled=false;
  for(int i=0;i<3;i++){
   var p=new[]{V(-8,1,4),V(8,1,4),V(7,1,-5)}[i];
   g.items[i]=Scroll(p);g.foes[i]=Actor(V(p.x*.72f,0,p.z*.63f),false);
   Part(g.altar,Cylinder,dark,V(i-1,.73f,-.61f),.84f,.02f,.84f);
  }
  g.ball=Part(null,Sphere,"FF6412",Vector3.zero,.55f,.55f,.55f);
  g.ball.gameObject.AddComponent<SphereCollider>().isTrigger=true;
  g.ball.gameObject.AddComponent<Rigidbody>().useGravity=false;
  Part(g.ball,Sphere,"FFF850",V(0,.21f,0),.74f,.74f,.74f);
  g.ball.gameObject.SetActive(false);
  foreach(var r in env.GetComponentsInChildren<Renderer>())GameObjectUtility.SetStaticEditorFlags(r.gameObject,StaticEditorFlags.BatchingStatic);
  string path="Assets/Scenes/Grove.unity";EditorSceneManager.SaveScene(scene,path);
  EditorBuildSettings.scenes=System.Array.ConvertAll(WindowsBuild.Scenes, s => new EditorBuildSettingsScene(s,true));
  PlayerSettings.productName="Forgotten Scrolls";PlayerSettings.companyName="GroveLab";
  PlayerSettings.fullScreenMode=FullScreenMode.Windowed;PlayerSettings.defaultScreenWidth=1280;PlayerSettings.defaultScreenHeight=720;
  AssetDatabase.SaveAssets();
  var report=BuildPipeline.BuildPlayer(WindowsBuild.Scenes,"Build/Scrolls.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
  if(report.summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded)throw new System.Exception("Build failed");
 }
}

