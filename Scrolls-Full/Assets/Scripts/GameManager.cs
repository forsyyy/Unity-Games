using UnityEngine.SceneManagement;
using UnityEngine;
using System.IO;
using System.Collections.Generic;

public partial class GameManager:MonoBehaviour {
 public Rigidbody mage;
 public Rigidbody[] foes=new Rigidbody[3];
 public Transform[] items=new Transform[3];
 public Transform altar,gem,ball;
 public Light lightGem;
 [System.Serializable] public class Progress {
  public int hp=5,placed,level;
  public int[] health={2,2,2};
  public List<int> bag=new();
  public Vector3[] pos=new Vector3[4];
 }
 Progress data;
 static Progress pending;
 static bool advancing;
 int Level => SceneManager.GetActiveScene().buildIndex;
 bool LastLevel => Level+1 >= SceneManager.sceneCountInBuildSettings;
 string file=>Path.Combine(Application.persistentDataPath,test?"verification.json":"progress.json");
 enum Mode{Intro,Playing,Pause,Lost,Won}
 Mode state;
 Vector3[] homes=new Vector3[4],starts=new Vector3[3];
 Transform[] shots=new Transform[8];
 Camera cam;Animator anim;AudioSource sound;AudioClip tone;Material crystal;Color original;
 float zoom=1; float fire,hurt,time,notice;string message;
 Vector3 move;
 bool test;
 void Start(){
  Application.targetFrameRate=60;QualitySettings.vSyncCount=0;
  cam=Camera.main;anim=mage.GetComponent<Animator>();
  sound=gameObject.AddComponent<AudioSource>();
  tone=AudioClip.Create("Chime",8820,1,44100,false);
  float[] samples=new float[8820];
  for(int i=0;i<samples.Length;i++)samples[i]=Mathf.Sin(i*.06269f)*.22f*(1-i/8820f);
  tone.SetData(samples,0);
  homes[3]=mage.position;
  for(int i=0;i<3;i++){homes[i]=foes[i].position;starts[i]=items[i].position;}
  for(int i=0;i<shots.Length;i++){
   var t=shots[i]=Instantiate(ball);t.gameObject.AddComponent<Fireball>().game=this;
  }
  crystal=gem.GetComponent<Renderer>().material;original=crystal.color;
  ResetGame(pending ?? new Progress{level=Level,pos=(Vector3[])homes.Clone()});
  if(pending==null && !advancing)Set(Mode.Intro);
  pending=null;advancing=false;
  test=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-verifyGame")>=0;
  if(test)StartCoroutine(Verify());
  if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-viewHUD")>=0){test=true;Application.runInBackground=true;StartCoroutine(PreviewUI());}
 }
 void Beep(float pitch){sound.pitch=pitch;sound.PlayOneShot(tone);}
 void Set(Mode m){state=m;Time.timeScale=m==Mode.Playing?1:0;}
 void ResetGame(Progress p){
  data=p;time=fire=hurt=notice=0;move=Vector3.zero;
  foreach(var t in shots)t.gameObject.SetActive(false);
  for(int i=0;i<4;i++){
   Rigidbody r=i==3?mage:foes[i];r.gameObject.SetActive(true);
   r.position=p.pos[i];r.linearVelocity=Vector3.zero;
   if(i<3){
    r.gameObject.SetActive(p.health[i]>0);
    items[i].rotation=Quaternion.identity;items[i].position=starts[i];items[i].gameObject.SetActive(!p.bag.Contains(i));
    if(!p.bag.Contains(i)&&p.bag.Count+p.placed==3)Place(i);
   }
  }
  lightGem.enabled=false;crystal.color=original;crystal.DisableKeyword("_EMISSION");Set(Mode.Playing);
 }
 void Save(){
  for(int i=0;i<4;i++)data.pos[i]=(i==3?mage:foes[i]).position;
  try{File.WriteAllText(file,JsonUtility.ToJson(data));Tell("Гру збережено");}catch(System.Exception){Tell("Не вдалося зберегти гру");}
 }
 void Load(){
  if(!File.Exists(file)){Tell("Збереження відсутнє");return;}
  try{
   var saved=JsonUtility.FromJson<Progress>(File.ReadAllText(file));
   if(saved.level<0 || saved.level>=SceneManager.sceneCountInBuildSettings){Tell("Рівень недоступний");return;}
   if(saved.level!=Level){pending=saved;SceneManager.LoadScene(saved.level);return;}
   ResetGame(saved);Tell("Гру відновлено");}
  catch(System.Exception){Tell("Помилка читання");}
 }
 void Tell(string msg){message=msg;notice=1.4f;}
 static Vector3 Flat(Vector3 v){v.y=0;return v;}
 int Nearby(){
  for(int i=0;i<3;i++)if(items[i].gameObject.activeSelf&&Flat(items[i].position-mage.position).magnitude<1.65f)return i;
  return -1;
 }
 bool Ready=>data.placed+data.bag.Count==3;
 bool AtAltar=>Flat(altar.position-mage.position).magnitude<3.35f;
 void Place(int i){
  items[i].gameObject.SetActive(true);
  items[i].position=altar.position+new Vector3(i-1,1,-.61f);
  items[i].rotation=Quaternion.Euler(90,0,0);
 }
 void Use(){
  if(!Ready){
   int id=Nearby();if(id<0)return;
   items[id].gameObject.SetActive(false);data.bag.Add(id);Beep(1.6f);return;
  }
  if(!AtAltar||data.bag.Count==0)return;
  Place(data.bag[0]);data.bag.RemoveAt(0);data.placed++;Beep(1+data.placed*.4f);
  if(data.placed==3){
   lightGem.enabled=true;crystal.color=Color.cyan;crystal.EnableKeyword("_EMISSION");crystal.SetColor("_EmissionColor",Color.cyan*2);Set(Mode.Won);
  }
 }
 void Shoot(Vector3 dir){
  foreach(var t in shots)if(!t.gameObject.activeSelf){
   t.gameObject.SetActive(true);var r=t.GetComponent<Rigidbody>();
   r.position=mage.position+Vector3.up+dir*.62f;r.linearVelocity=dir*16;
   fire=.33f;Beep(.52f);return;
  }
 }
 public void Hit(Rigidbody target){
  if(state!=Mode.Playing||!target)return;
  int i=System.Array.IndexOf(foes,target);if(i<0)return;
  Beep(.78f);if(--data.health[i]<=0)target.gameObject.SetActive(false);
  else target.AddForce(Flat(target.position-mage.position).normalized*5,ForceMode.VelocityChange);
 }
 void Update(){
  if(state==Mode.Playing)zoom=Mathf.Clamp(zoom-Input.mouseScrollDelta.y*.04f,.96f,1.25f);
  cam.orthographicSize=zoom*Mathf.Max(8.7f,12.7f/cam.aspect);
  if(test)return;
  if(state!=Mode.Playing)notice-=Time.unscaledDeltaTime;
  if(state==Mode.Pause&&Input.GetKeyDown(KeyCode.F5))Save();
  if(Input.GetKeyDown(KeyCode.F9)){Load();return;}
  if(state!=Mode.Playing){
   if(Input.GetKeyDown(KeyCode.Return)){
    if(state==Mode.Pause)Set(Mode.Playing);else NewGame();
   }
   if(state==Mode.Pause&&Input.GetKeyDown(KeyCode.Escape))Set(Mode.Playing);
   return;
  }
  if(Input.GetKeyDown(KeyCode.Escape)){Set(Mode.Pause);return;}
  if(Input.GetKeyDown(KeyCode.F5))Save();
  float dt=Time.deltaTime;fire-=dt;hurt-=dt;time+=dt;notice-=dt;
  move=new Vector3(Input.GetAxisRaw("Horizontal"),0,Input.GetAxisRaw("Vertical")).normalized;
  var ray=cam.ScreenPointToRay(Input.mousePosition);
  if(new Plane(Vector3.up,Vector3.up).Raycast(ray,out float d)){
   Vector3 aim=Flat(ray.GetPoint(d)-mage.position).normalized;
   if(aim.sqrMagnitude>.5f){
    mage.rotation=Quaternion.LookRotation(aim);
    if(Input.GetMouseButton(0)&&fire<=0&&!OverPause())Shoot(aim);
   }
  }
  anim.SetInteger("Mode",fire>.05f?2:move.sqrMagnitude>0?1:0);
  if(!Ready)foreach(var t in items){t.Rotate(Vector3.up,65*dt,Space.World);t.position=Flat(t.position)+Vector3.up*(1+.15f*Mathf.Sin(time*3));}
  if(Input.GetKeyDown(KeyCode.E))Use();
 }
 void FixedUpdate(){
  mage.linearVelocity=move*5+Vector3.up*mage.linearVelocity.y;
  for(int i=0;i<3;i++){
   var r=foes[i];if(!r.gameObject.activeSelf)continue;
   var delta=Flat(mage.position-r.position);float dist=delta.magnitude;
   var dir=dist<5.4f?delta:Flat(homes[i]-r.position)+Vector3.right*(1.4f*Mathf.Sin(time+i));
   var local=Flat(r.position-altar.position);
   if(Mathf.Abs(local.x)<2.65f&&Mathf.Abs(local.z)<2.2f&&Vector3.Dot(dir,local)<0)
    dir=Mathf.Abs(local.z)>1.8f?Vector3.right*Mathf.Sign(dir.x):Vector3.forward*Mathf.Sign(dir.z);
   if(dir.sqrMagnitude>.01f)r.rotation=Quaternion.LookRotation(dir);
   var v=Vector3.MoveTowards(Flat(r.linearVelocity),dir.normalized*(dist<5.4f?2.15f:1.1f),.35f);
   r.linearVelocity=v+Vector3.up*r.linearVelocity.y;
   if(dist<1.18f&&hurt<=0){hurt=1.25f;Beep(.32f);if(--data.hp<=0){Set(Mode.Lost);return;}}
  }
 }
 System.Collections.IEnumerator Verify(){
  Set(Mode.Playing);var wait=new WaitForFixedUpdate();
  for(int i=0;i<10;i++)yield return wait;
  var rt=new RenderTexture(960,540,24);cam.targetTexture=rt;cam.Render();
  RenderTexture.active=rt;var img=new Texture2D(960,540,TextureFormat.RGB24,false);
  img.ReadPixels(new Rect(0,0,960,540),0,0);img.Apply();
  File.WriteAllBytes(Path.Combine(Application.dataPath,"..","Preview.png"),img.EncodeToPNG());
  cam.targetTexture=null;RenderTexture.active=null;Destroy(rt);Destroy(img);
  yield return null;
  float begin=Time.realtimeSinceStartup;
  for(int j=0;j<90;j++)yield return null;
  Debug.Log("90 frames seconds "+(Time.realtimeSinceStartup-begin)); mage.position=new Vector3(-5.76f,0,-1);Shoot(Vector3.forward);
  for(int i=0;i<15;i++)yield return wait;
  Debug.Log("Projectile HP "+data.health[0]);
  for(int i=0;i<3;i++){mage.position=Flat(starts[i]);Use();}
  mage.position=new Vector3(0,0,1.5f);Use();
  Save(); Load(); Debug.Log("Restored placed="+data.placed+" bag="+data.bag.Count+" gem="+lightGem.enabled); Use();Use();
  Debug.Log("VERIFY "+state+" gem="+lightGem.enabled+" bag="+data.bag.Count);
  Application.Quit();
 }
}





