using UnityEngine.SceneManagement;
using UnityEngine;
using System.IO;

public partial class GameManager {
 static Color Hex(string value){ColorUtility.TryParseHtmlString("#"+value,out var c);return c;}
 readonly Color ink=Hex("201930"),panel=Hex("34274D"),edge=Hex("625180"),gold=Hex("FFCF72"),cream=Hex("FFF3D9"),mint=Hex("6BF4DB"),rose=Hex("FF7489"),muted=Hex("D4C8EA");
 Texture2D heart,scroll,jewel,skull,pause,star;
 GUIStyle lettering;
 float Scale=>Mathf.Min(Screen.width/960f,Screen.height/600f);
 float Width=>Screen.width/Scale;
 float Height=>Screen.height/Scale;
 Rect PauseRect=>new Rect(Width-112,18,94,48);
 bool OverPause()=>PauseRect.Contains(new Vector2(Input.mousePosition.x,Screen.height-Input.mousePosition.y)/Scale);
 Texture2D SpriteOf(params string[] rows){
  int w=rows[0].Length,h=rows.Length;
  var tex=new Texture2D(w,h,TextureFormat.RGBA32,false){filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
  Color[] colors={Color.clear,ink,cream,gold,Hex("C37A38"),rose,Hex("CB3659"),mint,Hex("28B4B9"),Hex("3771A5"),muted};
  for(int y=0;y<h;y++)for(int x=0;x<w;x++)tex.SetPixel(x,h-y-1,colors[".kWgoRrGbtv".IndexOf(rows[y][x])]);
  tex.Apply(false,true);return tex;
 }
 void Art(){
  heart=SpriteOf(".kkk..kkk.","kRRRkkRRRk","kRWWRRRRRk","kRWRRRRRrk","kRRRRRRrrk",".kRRRRrrk.","..kRRrrk..","...krrk...","....kk....");
  scroll=SpriteOf("..kkkkkkkk.",".kgWWWWWggk",".kWWWWWWkok",".kgWWWWWkk.",".kgWWWWWk..",".krrrrrrk..",".kRRggRRk..",".kgrrrWWk..",".kgWWWWWk..","kkkkkkkWk..","kgWWWWgok..","kooooook...","..kkkkk....");
  jewel=SpriteOf(".....k.....","....kWk....","...kWWGk...","..kWWGGbk..",".kWGGGGbbk.","kWGGGGGbbbk","kGbbGGGbbtk","kGbbGGGbbtk",".kbbGGbbtk.","..kbGGbtk..","...kGbtk...","....kbk....",".....k.....");
  skull=SpriteOf("...kkkkk...","..kWWWWWk..",".kWWWWWWWk.","kWWWWWWWWvk","kWWWWWWWWvk","kWkkkWkkkvk","kWkkkWkkkvk","kvWWwkWWvvk".Replace('w','W'),".kkvWWWvkk.","..kWkWkWk..","..kkkkkkk..");
  pause=SpriteOf("ggg..ggg","gWW..gWW","ggg..ggg","ggg..ggg","ggg..ggg","ggg..ggg","ggg..ggg","ooo..ooo");
  star=SpriteOf("...g...","...g...","..gWg..","ggWWWgg","..gWg..","...g...","...g...");
 }
 void Box(Rect r,Color c,float radius=0){
  GUI.DrawTexture(r,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,c,0,radius*Scale);
 }
 Rect Inset(Rect r,float n)=>new Rect(r.x+n,r.y+n,r.width-n*2,r.height-n*2);
 void Frame(Rect r,Color rim,float rad=16){
  Box(new Rect(r.x,r.y+4,r.width,r.height),ink,rad);
  Box(r,rim,rad);Box(Inset(r,2),panel,rad-2);
 }
 void Icon(Texture2D icon,float x,float y,float size,float opacity=1){
  GUI.color=new Color(1,1,1,opacity);
  GUI.DrawTexture(new Rect(x-size/2,y-size/2,size,size),icon,ScaleMode.ScaleToFit);
  GUI.color=Color.white;
 }
 void Words(Rect r,string str,int size,Color color,bool bold=true,TextAnchor anchor=TextAnchor.MiddleCenter){
  lettering.fontSize=size;lettering.fontStyle=bold?FontStyle.Bold:FontStyle.Normal;
  lettering.normal.textColor=color;lettering.alignment=anchor;
  GUI.Label(r,str,lettering);
 }
 bool Button(Rect r,string title,string key,Color fill,bool primary=false){
  bool hover=r.Contains(Event.current.mousePosition);
  var color=primary?ink:cream;
  Box(new Rect(r.x,r.y+4,r.width,r.height),ink,12);
  Box(r,hover?Color.Lerp(fill,Color.white,.18f):fill,12);
  Words(new Rect(r.x+20,r.y,r.width-95,r.height),title,19,color,true,TextAnchor.MiddleLeft);
  if(key!=""){
   var tag=new Rect(r.xMax-71,r.y+9,57,r.height-18);
   Box(tag,new Color(.09f,.05f,.18f,.24f),7);Words(tag,key,14,color);
  }
  return GUI.Button(r,GUIContent.none,GUIStyle.none);
 }
 void Hud(){
  Frame(new Rect(18,18,210,48),gold);
  for(int i=0;i<5;i++)Icon(heart,48+37*i,42,31,i<data.hp?1:.24f);
  float x=Width/2;
  Frame(new Rect(x-191,18,382,48),gold);
  Icon(scroll,x-162,42,32);Words(new Rect(x-139,18,128,48),"У торбі   "+data.bag.Count+"/3",17,cream);
  Box(new Rect(x,30,2,24),edge);
  Icon(jewel,x+29,42,32);Words(new Rect(x+48,18,132,48),"Вівтар   "+data.placed+"/3",17,mint);
  Rect p=PauseRect;Frame(p,p.Contains(Event.current.mousePosition)?cream:gold);
  Icon(pause,p.x+25,42,19);Words(new Rect(p.x+41,18,43,48),"Esc",17,cream);
  if(GUI.Button(p,GUIContent.none,GUIStyle.none)){Set(Mode.Pause);return;}
  bool use=Ready?AtAltar:Nearby()>=0;
  string goal=Ready?(use?"Покласти згорток на вівтар":"Повернися до вівтаря"):use?"Взяти згорток":"Збери три згортки забутих знань";
  var bar=new Rect(x-188,Height-65,376,44);
  Frame(bar,use?mint:edge);
  if(use){var key=new Rect(bar.x+12,bar.y+7,32,30);Box(key,mint,7);Words(key,"E",18,ink);}
  else Icon(star,bar.x+27,bar.center.y,19);
  Words(new Rect(bar.x+44,bar.y,320,44),goal,17,cream);
  if(hurt>.92f){
   Box(new Rect(0,0,Width,Height),new Color(1,.05f,.12f,(hurt-.92f)*.52f));
  }
 }
 void NewGame(){
  if(state==Mode.Won){
   advancing=true;
   SceneManager.LoadScene(LastLevel ? 0 : Level+1);
   return;
  }
  zoom=1;ResetGame(new Progress{level=Level,pos=(Vector3[])homes.Clone()});}
 void Menu(){
  bool won=state==Mode.Won,lost=state==Mode.Lost,paused=state==Mode.Pause;
  Color accent=won?mint:lost?rose:gold;
  Box(new Rect(0,0,Width,Height),new Color(.065f,.035f,.15f,.68f));
  float x=Width/2,h=paused?415:365,y=(Height-h)/2+18;
  Frame(new Rect(x-230,y,460,h),accent,25);
  Box(new Rect(x-219,y+11,438,h-22),ink,18);
  Frame(new Rect(x-48,y-47,96,96),accent,48);
  Icon(won?jewel:lost?skull:paused?pause:scroll,x,y,paused?38:60);
  foreach(int dir in new[]{-1,1}){
   Icon(star,x+dir*83,y+24,19);Icon(star,x+dir*111,y+31,10);
  }
  Words(new Rect(x-210,y+55,420,52),won?(LastLevel?"Перемога!":"Рівень "+(Level+1)+" пройдено!"):lost?"Поразка":paused?"Пауза  •  Рівень "+(Level+1):"Забуті знання",38,accent);
  string sub=won?"Кристал сяє! Знання повернулися.":lost?"Гобліни здолали мага.":paused?"Згортків зібрано   "+(data.placed+data.bag.Count)+"/3     •     На вівтарі   "+data.placed+"/3":"Збери три згортки й запали кристал.";
  Words(new Rect(x-211,y+107,422,32),sub,18,cream,false);
  Words(new Rect(x-210,y+140,420,23),won?"Усі три згортки на вівтарі":lost?"Зібрано згортків   "+(data.placed+data.bag.Count)+" з 3":"WASD   Рух      ЛКМ   Вогняна куля      E   Дія",15,muted);
  float row=y+182;
  Rect Next(){var r=new Rect(x-179,row,358,46);row+=57;return r;}
  if(Button(Next(),paused?"Продовжити":lost?"Спробувати ще":won?(LastLevel?"Зіграти ще":"Наступний рівень"):"Почати гру","Enter",accent,true)){
   if(paused)Set(Mode.Playing);else NewGame();return;
  }
  if(paused&&Button(Next(),"Зберегти гру","F5",panel))Save();
  if(Button(Next(),"Завантажити гру","F9",panel)){Load();return;}
  if(Button(Next(),"Вийти з гри","",panel))Application.Quit();
 }
 void OnGUI(){
  if(!heart)Art();
  lettering??=new GUIStyle();
  var old=GUI.matrix;GUI.matrix=Matrix4x4.Scale(new Vector3(Scale,Scale,1));
  if(state==Mode.Playing)Hud();else Menu();
  if(notice>0){
   var r=new Rect(Width/2-153,state==Mode.Playing?82:Height-48,306,36);
   Frame(r,mint,12);Words(r,message,16,cream);
  }
  GUI.matrix=old;
 }
 System.Collections.IEnumerator PreviewUI(){
  foreach(var m in new[]{Mode.Intro,Mode.Playing,Mode.Pause,Mode.Lost,Mode.Won}){
   Set(m);yield return new WaitForSecondsRealtime(.18f);
   yield return new WaitForEndOfFrame();
   var t=ScreenCapture.CaptureScreenshotAsTexture();
   File.WriteAllBytes(Path.Combine(Application.dataPath,"..","..",m+".png"),t.EncodeToPNG());Destroy(t);
  }
  Application.Quit();
 }
}
