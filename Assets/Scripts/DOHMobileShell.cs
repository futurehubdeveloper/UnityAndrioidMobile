using System;
using UnityEngine;

namespace DynastyOfHeroes.Mobile {
    // Launches the native Unity game. Web pages and JavaScript are never loaded.
    [DisallowMultipleComponent]
    public sealed class DOHMobileShell : MonoBehaviour {
        enum ScreenMode { Menu, Story, Settings, Credits, Bridge, Battle }
        ScreenMode mode=ScreenMode.Menu;
        DOHVillageGame battle;
        DOHBridgeOpening bridge;
        Texture2D wallpaper,gradient;
        int storyLine;
        bool myanmar;
        GUIStyle title,button,body,small;
        const string Project="DYNASTY OF HEROES";
        readonly string[] en={
            "Bagan, 1030 CE. On the night Little Mg Kyan was born, the earth shook.",
            "Mg Kan was three years old. The baby would grow up to be his little brother.",
            "Long after the palace lamps were lit, Prince Min Saw sat reading.",
            "The water trembled in its bowl. Then the whole room shook.",
            "Prince Min Saw: Guard!",
            "Palace Guard: Your Highness! The earth is shaking! Tiles are falling in the courtyard.",
            "Palace Guard: People are fleeing into the streets. Please, Your Highness, the open courtyard is safer.",
            "Prince Min Saw: Send help at once. Mobilise the army if necessary. Save as many people as you can.",
            "The next morning, Pone Nar enters the prince's living room.",
            "Pone Nar: A boy was born last night. One day he will sit on Bagan's throne.",
            "Prince Min Saw: What is his name?",
            "Pone Nar: I do not know.",
            "Prince Min Saw: Find the boys born last night. Begin in the northern quarter. Search the palace too.",
            "A May Mya: Pyin Sa, listen. They're knocking on doors. Come with me. I'll carry the baby.",
            "Princess Pyin Sa: Give me your arm, A May Mya. I can walk.",
            "A May Mya: Mg Kan, stay beside me. We're going together.",
            "Loyal Helper: Please follow me closely, Princess. The carriage is waiting."
        };
        readonly string[] mm={
            "ပုဂံ၊ ခရစ်နှစ် ၁၀၃၀။ မောင်ကျန်လေး မွေးတဲ့ညမှာ မြေကြီး သိမ့်သိမ့်တုန်သွားတယ်။",
            "အဲဒီတုန်းက မောင်ကန်က သုံးနှစ်သား။ မောင်ကျန်လေးဟာ သူ့ညီလေးလို အတူကြီးပြင်းလာမယ်။",
            "နန်းတော်မှာ ဆီမီးတွေ ထွန်းထားတာ ကြာပြီ။ မင်းစောမင်းသားကတော့ ထိုင်ပြီး စာဖတ်နေတုန်းပဲ။",
            "ရေခွက်ထဲက ရေပြင်ကလေး လှုပ်သွားတယ်။ ခဏနေတော့ တစ်ခန်းလုံး တုန်ခါလာတယ်။",
            "မင်းစောမင်းသား: အစောင့်!",
            "အစောင့်: အရှင်မင်းသား! ငလျင်လှုပ်နေပါတယ်ဘုရား။ ခြံဝင်းထဲမှာ အမိုးကြွေပြားတွေ ပြုတ်ကျနေပါတယ်။",
            "အစောင့်: လူတွေ လမ်းပေါ်ကို ပြေးထွက်နေကြပါတယ်။ အရှင်မင်းသား၊ ကွင်းပြင်မှာ ပိုလုံခြုံပါတယ်။ ကြွတော်မူပါဘုရား။",
            "မင်းစောမင်းသား: လူတွေကို ချက်ချင်း သွားကူကြ။ လိုအပ်ရင် တပ်ပါခေါ်သွား။ ကယ်နိုင်သမျှ ကယ်ကြ။",
            "နောက်တစ်နေ့နံနက် · မင်းသား၏ ဧည့်ဆောင်",
            "ပုဏ္ဏား: မနေ့ညက ယောက်ျားလေးတစ်ယောက် ဖွားမြင်ခဲ့ပါတယ်။ တစ်နေ့မှာ သူဟာ ပုဂံထီးနန်းကို ဆက်ခံရပါလိမ့်မယ်ဘုရား။",
            "မင်းစောမင်းသား: ကလေးနာမည် ဘယ်လိုခေါ်သလဲ။",
            "ပုဏ္ဏား: မသိရသေးပါဘုရား။",
            "မင်းစောမင်းသား: မနေ့ညက မွေးတဲ့ ယောက်ျားလေးတွေကို ရှာကြ။ မြောက်အရပ်က စရှာ။ နန်းတော်ထဲမှာလည်း ရှာကြ။",
            "အမေမြ: ပဉ္စာ၊ နားထောင်ကြည့်။ သူတို့ တံခါးတွေ လိုက်ခေါက်နေပြီ။ အမေနဲ့ လိုက်ခဲ့။ ကလေးကို အမေချီထားမယ်။",
            "မင်းသမီး: အမေမြ၊ လက်ကလေး တွဲပေးပါ။ သမီး လမ်းလျှောက်နိုင်ပါတယ်။",
            "အမေမြ: မောင်ကန်ရေ၊ အဘွားနားမှာပဲ နေနော်။ အားလုံး အတူသွားကြမယ်။",
            "အမှုထမ်း: မင်းသမီး၊ ကျွန်တော့်နောက်က ထက်ကြပ်လိုက်ခဲ့ပါဘုရား။ မြင်းရထား စောင့်နေပါတယ်။"
        };
        void Awake(){
            Screen.orientation=ScreenOrientation.LandscapeLeft;
            Application.targetFrameRate=60;
            AudioListener.volume=PlayerPrefs.GetFloat("DOH.Volume",.6f);
            wallpaper=Resources.Load<Texture2D>("Media/MainMenuParty");
            gradient=new Texture2D(2,256,TextureFormat.RGB24,false);
            for(int y=0;y<256;y++)for(int x=0;x<2;x++)
                gradient.SetPixel(x,y,Color.Lerp(new Color(.82f,.68f,.54f),
                    new Color(.68f,.57f,.46f),y/255f));
            gradient.Apply();
        }
        void OnDestroy(){if(gradient!=null)Destroy(gradient);}
        void StartBridge(){
            mode=ScreenMode.Bridge;
            var stage=new GameObject("Village bridge opening");
            stage.transform.SetParent(transform,false);
            bridge=stage.AddComponent<DOHBridgeOpening>();
            bridge.Open(myanmar,StartBattle,BackToMenu);
        }
        void CloseBridge(){
            if(bridge==null)return;
            bridge.gameObject.SetActive(false);
            Destroy(bridge.gameObject);bridge=null;
        }
        void StartBattle(){
            CloseBridge();
            if(battle!=null)Destroy(battle);
            mode=ScreenMode.Battle;
            battle=gameObject.AddComponent<DOHVillageGame>();
            battle.Open(BackToMenu);
        }
        void BackToMenu(){
            CloseBridge();
            if(battle!=null){Destroy(battle);battle=null;}
            mode=ScreenMode.Menu;
        }
        void StartStory(bool mmLanguage){myanmar=mmLanguage;storyLine=0;mode=ScreenMode.Story;}
        void Update(){
            if(Input.GetKeyDown(KeyCode.Escape)&&mode!=ScreenMode.Menu&&mode!=ScreenMode.Battle)
                BackToMenu();
        }
        void Styles(){
            if(button!=null)return;
            title=new GUIStyle(GUI.skin.label){
                fontSize=44,fontStyle=FontStyle.Bold,alignment=TextAnchor.MiddleLeft,wordWrap=true
            };
            title.normal.textColor=new Color(.33f,.19f,.13f);
            button=new GUIStyle(GUI.skin.button){fontSize=25,alignment=TextAnchor.MiddleCenter};
            body=new GUIStyle(GUI.skin.label){fontSize=26,wordWrap=true};
            body.normal.textColor=new Color(.25f,.18f,.13f);
            small=new GUIStyle(body){fontSize=18};
        }
        void OnGUI(){
            if(mode==ScreenMode.Battle || mode==ScreenMode.Bridge)return;
            Styles();
            var old=GUI.matrix;
            float scale=Mathf.Min(Screen.width/1280f,Screen.height/720f);
            GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-1280f*scale)*.5f,
                (Screen.height-720f*scale)*.5f,0),Quaternion.identity,
                new Vector3(scale,scale,1));
            GUI.DrawTexture(new Rect(0,0,1280,720),wallpaper!=null?wallpaper:gradient,
                ScaleMode.ScaleAndCrop);
            if(mode==ScreenMode.Menu){
                GUI.Label(new Rect(55,79,462,119),Project,title);
                if(GUI.Button(new Rect(57,266,335,59),"New Game (MM)",button))StartStory(true);
                if(GUI.Button(new Rect(57,340,335,59),"New Game (EN)",button))StartStory(false);
                if(GUI.Button(new Rect(57,422,335,63),"VILLAGE ESCAPE · TEST",button))StartBridge();
                if(GUI.Button(new Rect(57,499,165,56),"Settings",button))mode=ScreenMode.Settings;
                if(GUI.Button(new Rect(238,499,154,56),"Credits",button))mode=ScreenMode.Credits;
                GUI.Label(new Rect(55,657,470,35),"Developed by Factory of Future",small);
            }else{
                GUI.Box(new Rect(48,73,855,555),"");
                GUI.Label(new Rect(80,91,785,67),mode==ScreenMode.Story?"PALACE ESCAPE · STORY PREVIEW":
                    mode==ScreenMode.Credits?"CREDITS":"SETTINGS",title);
                if(mode==ScreenMode.Story){
                    var lines=myanmar?mm:en;
                    GUI.Label(new Rect(81,189,787,310),lines[Mathf.Clamp(storyLine,0,lines.Length-1)],body);
                    GUI.Label(new Rect(82,546,355,33),"Page "+(storyLine+1)+" / "+lines.Length,small);
                    if(GUI.Button(new Rect(690,525,174,60),
                        storyLine<lines.Length-1?"NEXT":myanmar?"ရွာမှထွက်ပြေးရန်":"Village Escape",button)){
                        storyLine++;if(storyLine>=lines.Length)StartBridge();
                    }
                    // This is script parity testing, NOT a completed Palace gameplay map.
                }else if(mode==ScreenMode.Credits){
                    GUI.Label(new Rect(93,214,650,93),"Dynasty of Heroes",title);
                    GUI.Label(new Rect(93,322,670,77),"Developed by Factory of Future",body);
                    GUI.Label(new Rect(93,411,610,62),"Thank you for playing.",body);
                }else if(mode==ScreenMode.Settings){
                    GUI.Label(new Rect(93,227,375,52),"Master Volume",body);
                    float volume=GUI.HorizontalSlider(new Rect(100,306,580,50),AudioListener.volume,0,1);
                    if(!Mathf.Approximately(volume,AudioListener.volume)){
                        AudioListener.volume=volume;PlayerPrefs.SetFloat("DOH.Volume",volume);PlayerPrefs.Save();
                    }
                    GUI.Label(new Rect(93,378,575,68),"English / Myanmar language is selected on the main menu.",body);
                }
                if(GUI.Button(new Rect(82,557,206,51),"Back to Menu",button))BackToMenu();
            }
            GUI.matrix=old;
        }
    }
}