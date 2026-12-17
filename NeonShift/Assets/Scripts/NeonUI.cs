using UnityEngine;

public partial class GameManager
{
    static readonly Color Ink = new Color32(14,12,41,255), Panel = new Color32(29,23,67,255),
        Cyan = new Color32(91,247,255,255), Pink = new Color32(255,80,141,255),
        Lime = new Color32(206,255,81,255), Pale = new Color32(210,210,255,255),
        Line = new Color32(83,69,140,255);
    GUIStyle label;
    Texture2D logo;
    const string Heart = "0110110/1111111/1111111/0111110/0011100/0001000";
    const string Bolt = "0001100/0011000/0111000/1111111/0001110/0001100/0011000";
    const string Skull = "0111110/1111111/1001001/1001001/1111111/0101010";
    const string Pause = "11011/11011/11011/11011/11011/11011";

    static void Box(float x,float y,float w,float h,Color color)
    {
        GUI.color=color;
        GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);
        GUI.color=Color.white;
    }

    static void Tile(int x,int y,int w,int h,Color color)
    {
        Box(x+8,y,w-16,h,color);
        Box(x+4,y+4,4,h-8,color);
        Box(x+w-8,y+4,4,h-8,color);
        Box(x,y+8,4,h-16,color);
        Box(x+w-4,y+8,4,h-16,color);
    }

    void TextAt(int x,int y,int w,int h,string value,int size,Color color)
    {
        label.fontSize=size;
        label.normal.textColor=color;
        GUI.Label(new Rect(x,y,w,h),value,label);
    }

    static void Icon(int mid,int y,int unit,string pixels,Color color)
    {
        int x=mid-pixels.IndexOf('/')*unit/2, col=0;
        foreach(char bit in pixels)
        {
            if(bit=='/') { col=0; y+=unit; continue; }
            if(bit=='1') Box(x+col*unit,y,unit,unit,color);
            col++;
        }
    }

    void Logo(int y,int scale)
    {
        if(!logo)
        {
            string[] glyphs={"10001/11001/10101/10011/10001","11111/10000/11110/10000/11111",
                "01110/10001/10001/10001/01110","10001/11001/10101/10011/10001",
                "01111/10000/01110/00001/11110","10001/10001/11111/10001/10001",
                "11111/00100/00100/00100/11111","11111/10000/11110/10000/10000",
                "11111/00100/00100/00100/00100"};
            logo=new Texture2D(56,5,TextureFormat.RGBA32,false){filterMode=FilterMode.Point};
            logo.SetPixels(new Color[280]);
            for(int i=0;i<9;i++)
                for(int row=0;row<5;row++)
                    for(int col=0;col<5;col++)
                        if(glyphs[i][row*6+col]=='1')
                            logo.SetPixel(i*6+(i>=4?3:0)+col,4-row,i<4?Cyan:Pink);
            logo.Apply();
        }
        GUI.DrawTexture(new Rect(480-28*scale,y,56*scale,5*scale),logo);
    }

    void Hud()
    {
        Box(0,0,960,45,Ink);
        Box(0,44,960,2,Line);
        Box(0,44,236,2,Lime);
        Box(724,44,236,2,Pink);
        Icon(32,10,3,Bolt,Lime);
        for(int i=0;i<total;i++) Box(57+i*23,14,19,16,i<count?Lime:Line);
        TextAt(175,0,60,44,count+" / "+total,18,Lime);
        Logo(12,4);
        TextAt(244,0,108,44,"РІВЕНЬ "+Level,15,Cyan);
        TextAt(726,0,96,44,"ЖИТТЯ",15,Pale);
        for(int i=0;i<3;i++) Icon(841+i*38,13,3,Heart,i<health?Pink:Line);
        Box(0,490,960,50,Ink);
        string[] keys={"A  D","ПРОБІЛ","ESC","R"};
        string[] actions={"Рух","Стрибок","Пауза","Спочатку"};
        for(int i=0;i<4;i++)
        {
            int x=84+i*216;
            Tile(x,501,76,28,Line);
            TextAt(x,501,76,28,keys[i],14,Color.white);
            TextAt(x+78,501,96,28,actions[i],15,Pale);
        }
    }

    bool Button(int y,string caption,Color accent,bool primary=false)
    {
        var rect=new Rect(322,y,316,46);
        bool hover=rect.Contains(Event.current.mousePosition);
        Color fill=primary ? (hover?Color.white:accent) : (hover?Line:Panel);
        Tile(322,y+4,316,46,Ink);
        Tile(322,y,316,46,hover?Color.white:primary?accent:Line);
        Tile(325,y+3,310,40,fill);
        TextAt(322,y,316,46,caption,18,primary?Ink:Color.white);
        if(primary) TextAt(576,y,46,46,"▶",16,Ink);
        return GUI.Button(rect,GUIContent.none,GUIStyle.none);
    }

    public void Primary()
    {
        if(menu==Home || menu=="Пауза") SetMenu(null);
        else Restart(advance: health > 0);
    }

    void OnGUI()
    {
        float scale=Mathf.Min(Screen.width/960f,Screen.height/540f);
        GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-960*scale)/2,
            (Screen.height-540*scale)/2,0),Quaternion.identity,Vector3.one*scale);
        if(label==null) label=new GUIStyle(GUI.skin.label) {alignment=TextAnchor.MiddleCenter,
            fontStyle=FontStyle.Bold,padding=new RectOffset()};
        if(Playing) { Hud(); return; }

        bool home=menu==Home, pause=menu=="Пауза", lost=health==0;
        Color accent=home || pause ? Cyan : lost ? Pink : Lime;
        Box(0,0,960,540,new Color(.035f,.02f,.14f,.55f));
        Tile(249,80,462,402,Ink);
        Tile(249,72,462,402,accent);
        Tile(252,75,456,396,Ink);
        Tile(259,82,442,376,Panel);
        for(int i=0;i<5;i++)
        {
            Box(278+i*12,101,7,5,accent);
            Box(627+i*12,101,7,5,accent);
        }
        if(home)
        {
            Logo(137,7);
            TextAt(260,194,440,32,"Збери 5 батарей і поверни місту світло",18,Pale);
            TextAt(260,228,440,26,"Оминай червоні дрони",15,Pink);
        }
        else
        {
            Icon(480,100,6,pause?Pause:lost?Skull:Bolt,accent);
            TextAt(260,153,440,48,pause?"ПАУЗА":lost?"ПОРАЗКА":"ПЕРЕМОГА",34,accent);
            TextAt(260,211,440,32,pause?"Батареї   "+count+" / "+total+"      Життя   "+health+" / 3":
                lost?"Зібрано батарей   "+count+" / "+total:NextLevel?"Рівень "+Level+" пройдено!":"Місто знову сяє!",18,Pale);
        }
        Box(323,264,314,2,Line);
        if(Button(284,home?"ПОЧАТИ ГРУ":pause?"ПРОДОВЖИТИ":NextLevel?"НАСТУПНИЙ РІВЕНЬ":"ГРАТИ ЗНОВУ",accent,true)) Primary();
        if(Button(344,home?"ВИЙТИ":pause?"ПОЧАТИ СПОЧАТКУ":"ГОЛОВНЕ МЕНЮ",accent))
        {
            if(home) Application.Quit();
            else Restart(!pause);
        }
        if(pause && Button(404,"ГОЛОВНЕ МЕНЮ",accent)) Restart(true);
        if(!pause) TextAt(270,407,420,32,home?"A / D   —   рух      •      Пробіл   —   стрибок":NextLevel?"ENTER   —   далі":"ENTER   —   повторити",15,Pale);
    }

    void OnDestroy() { if(logo) Destroy(logo); }
}
