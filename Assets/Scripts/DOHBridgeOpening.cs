using System;
using System.Collections.Generic;
using UnityEngine;

namespace DynastyOfHeroes.Mobile {
    // Native skinned FBX actors and a painted set share a 1280 x 720 stage.
    public sealed class DOHBridgeOpening : MonoBehaviour {
        const string Folder = "Bridge/";
        const float Duration = 27f;
        const float RunAt = 21.75f;
        static readonly Vector2[] Road = {
            new Vector2(-250,744),new Vector2(20,636),new Vector2(247,526),new Vector2(460,429),
            new Vector2(570,390),new Vector2(800,320),new Vector2(1040,268),new Vector2(1095,249),
            new Vector2(1140,231),new Vector2(1174,210)
        };

        sealed class Actor {
            public Transform root;
            public GameObject model, wood;
            public AnimationClip take;
            public float walkStride, runStride;
        }
        readonly Actor[] family = new Actor[3];
        readonly Actor[] guards = new Actor[3];
        Action enterBattle, back;
        Camera shot;
        Material paint;
        bool myanmar, paused, loadFailed;
        Font dialogueFont;
        float elapsed;
        int screenW, screenH;
        Rect viewport;
        GUIStyle speech, speaker, control;
        static readonly float[] Lane = {.075f,-.07f,.01f};
        static readonly float[] Cues = {2.2f,5.8f,9.5f,12f,15.3f,19.1f};
        static readonly float[] CueEnds = {5.8f,9.2f,12f,15.3f,19.1f,22f};
        static readonly int[] Speakers = {0,1,2,1,2,0};
        static readonly string[] Names = {"Nga Pyae Wa","Nga Tint","General Min Sithu"};
        static readonly string[] NamesMM = {"ငပြည့်ဝ","ငတင့်","ဗိုလ်ချုပ် မင်းစည်သူ"};
        static readonly string[] Lines = {
            "Brother, how do I always end up with the heaviest bundle?",
            "You spent the day talking. Now you can carry the wood.",
            "Stop. Do you hear that?", "Torches on the road. Armed men.",
            "Look at their formation. Those are Royal Guards.", "Quick! We have to warn them!"
        };
        static readonly string[] LinesMM = {
            "အစ်ကိုရေ၊ ဘာလို့ အလေးဆုံးထင်းစည်းက ကျွန်တော့်ဆီပဲ အမြဲရောက်လာတာလဲ။",
            "တစ်နေ့လုံး စကားပဲပြောနေတာကိုး။ အခုတော့ ထင်းထမ်းပေါ့ကွာ။",
            "ခဏရပ်။ ကြားလား။", "လမ်းပေါ်မှာ မီးတုတ်တွေ။ လက်နက်ကိုင်တွေပါလား။",
            "သူတို့တန်းစီလာပုံကို ကြည့်။ ဒါ တော်ဝင်အစောင့်တွေပဲ။", "မြန်မြန်။ ရွာထဲကို အမြန်သတိပေးရမယ်။"
        };

        public void Open(bool useMyanmar, Action onFinish, Action onBack) {
            myanmar=useMyanmar; enterBattle=onFinish; back=onBack;
            var cameraObject=new GameObject("Bridge camera",typeof(Camera));
            cameraObject.transform.SetParent(transform,false);
            shot=cameraObject.GetComponent<Camera>();
            shot.transform.localPosition=new Vector3(6.4f,3.6f,-10f);
            shot.orthographic=true; shot.orthographicSize=3.6f; shot.depth=10;
            shot.clearFlags=CameraClearFlags.SolidColor; shot.backgroundColor=Color.black;
            LayoutShot();
            try {
                paint=new Material(Resources.Load<Shader>(Folder+"BridgePaint"));
                var path=Panel("Moonlit bridge","Path",transform);
                path.localPosition=new Vector3(6.4f,3.6f,5f); path.localScale=new Vector3(12.8f,7.2f,1);
                family[0]=CreateActor("NgaPyaeWa",.4161f,.4932f,true);
                family[1]=CreateActor("NgaTint",.4105f,.4866f,true);
                family[2]=CreateActor("MinSithu",.4137f,.4903f,true);
                for (int i=0;i<guards.Length;i++) guards[i]=CreateActor("Guard",.3909f,.4633f,false);
                PoseScene();
            } catch(Exception error) {
                loadFailed=true;
                Debug.LogException(error,this);
            }
        }

        void SetPaint(Renderer renderer, string textureName) {
            renderer.sharedMaterial=paint;
            var props=new MaterialPropertyBlock();
            props.SetTexture("_MainTex",Resources.Load<Texture2D>(Folder+textureName));
            renderer.SetPropertyBlock(props);
        }
        Transform Panel(string title,string texture,Transform parent) {
            var panel=GameObject.CreatePrimitive(PrimitiveType.Quad);
            panel.name=title;panel.transform.SetParent(parent,false);
            Destroy(panel.GetComponent<Collider>());SetPaint(panel.GetComponent<Renderer>(),texture);
            return panel.transform;
        }
        Actor CreateActor(string id,float walk,float run,bool carriesWood) {
            var root=new GameObject(id).transform;root.SetParent(transform,false);
            var frame=new GameObject("Paint plane").transform;frame.SetParent(root,false);
            var alignment=new GameObject("Imported basis").transform;alignment.SetParent(frame,false);
            var source=Resources.Load<GameObject>(Folder+id);
            var model=Instantiate(source,alignment,false);
            var parts=new Dictionary<string,Transform>();
            foreach (var part in model.GetComponentsInChildren<Transform>(true)) parts[part.name]=part;
            // Preserve the painted face and its handedness through FBX axis and unit conversion.
            Vector3 origin=parts["FootOrigin"].position;
            Vector3 up=parts["PaintUp"].position-origin, front=parts["PaintFront"].position-origin;
            alignment.rotation=Quaternion.LookRotation(Vector3.back,Vector3.up) *
                Quaternion.Inverse(Quaternion.LookRotation(front,up));
            alignment.localScale=Vector3.one/up.magnitude;
            alignment.position+=root.position-parts["FootOrigin"].position;
            if (parts["PaintRight"].position.x<parts["FootOrigin"].position.x)
                frame.localScale=new Vector3(-1,1,1);

            foreach (var sk in model.GetComponentsInChildren<SkinnedMeshRenderer>(true)) {
                SetPaint(sk,id+"Cloth"); sk.updateWhenOffscreen=true;
            }
            var player=model.GetComponentInChildren<Animation>(true);
            if (player!=null) { player.playAutomatically=false;player.Stop();player.enabled=false; }
            AnimationClip take=null;
            foreach (var clip in Resources.LoadAll<AnimationClip>(Folder+id))
                if (!clip.name.StartsWith("__preview",StringComparison.Ordinal) && clip.length>3f) { take=clip;break; }
            if (take==null) throw new InvalidOperationException("Bridge motion missing for "+id);
            var actor=new Actor {root=root,model=model,take=take,walkStride=walk,runStride=run};
            if (carriesWood) {
                var wood=Panel("Tied firewood","Firewood",root);
                wood.localPosition=new Vector3(-.15f,.56f,.23f);
                wood.localScale=new Vector3(.73f,.49f,1f);
                wood.SetParent(parts["body"],true);actor.wood=wood.gameObject;
            }
            return actor;
        }

        static float Height(float y) {return 42f+(y-200f)*.316f;}
        // Integrate distance / projected height along the path. This lets a planted
        // sandal keep pace with the ground as the family recedes across the bridge.
        static float RoadAt(float x,out float distance) {
            distance=0;float y=Road[0].y;
            for(int i=1;i<Road.Length;i++) {
                Vector2 a=Road[i-1], b=Road[i];
                float dx=Mathf.Clamp(x-a.x,0,b.x-a.x);
                y=Mathf.Lerp(a.y,b.y,dx/(b.x-a.x));
                float h=Height(y), h0=Height(a.y);
                distance+=Mathf.Abs(h-h0)<.01f?dx/h0:dx*Mathf.Log(h/h0)/(h-h0);
                if(x<=b.x)break;
            }
            return y;
        }
        static void Place(Actor actor,float x,float lane,int face,bool moving,bool running,float phase) {
            float y=RoadAt(x,out float distance), height=Height(y);
            float floor=y+lane*height;
            actor.root.localPosition=new Vector3(x*.01f,(720-floor)*.01f,1.8f-floor*.007f);
            actor.root.localScale=new Vector3(face*height*.01f,height*.01f,height*.01f);
            // The imported 30 fps take holds the rest pose at frame 0, the
            // looping walk at 30–60, and the looping run at 63–93.
            float cycle=Mathf.Repeat(distance/(running?actor.runStride:actor.walkStride)+phase,1);
            actor.take.SampleAnimation(actor.model,moving?(running?2.1f:1f)+cycle:0f);
        }
        void PoseScene() {
            for(int i=0;i<family.Length;i++) {
                float start=32+i*76, stop=413+i*65;
                float approach=Mathf.Clamp01(elapsed/8.8f);
                float run=Mathf.InverseLerp(RunAt+i*.09f,26.68f-i*.12f,elapsed);
                float x=Mathf.Lerp(Mathf.Lerp(start,stop,approach),1134+i*17,run);
                int face=elapsed>9.2f+i*.17f && elapsed<RunAt?-1:1;
                Place(family[i],x,Lane[i],face,approach<1 || (run>0 && run<1),run>0,i*.28f);
                family[i].wood.SetActive(elapsed<RunAt);
                float enter=8.4f+i*.4f;
                guards[i].root.gameObject.SetActive(elapsed>=enter);
                if (elapsed>=enter) {
                    float arrival=Mathf.InverseLerp(enter,16.9f+i*.4f,elapsed);
                    Place(guards[i],Mathf.Lerp(-85-i*43,230-i*66,arrival),i%2==0?-.015f:.105f,
                        1,arrival<1,false,i*.31f);
                }
            }
        }
        void LayoutShot() {
            screenW=Screen.width;screenH=Screen.height;
            float s=Mathf.Min(screenW/1280f,screenH/720f);
            viewport=new Rect((screenW-1280*s)*.5f,(screenH-720*s)*.5f,1280*s,720*s);
            shot.pixelRect=viewport;
        }
        void Update() {
            if(shot==null)return;
            if(screenW!=Screen.width || screenH!=Screen.height)LayoutShot();
            if(paused || loadFailed)return;
            elapsed+=Time.deltaTime;
            if(elapsed>=Duration) { enterBattle();return; }
            PoseScene();
        }
        void OnDestroy() {
            if(paint!=null)Destroy(paint);
            if(dialogueFont!=null)Destroy(dialogueFont);
        }
        void OnGUI() {
            if(shot==null)return;
            if(control==null) {
                control=new GUIStyle(GUI.skin.button){fontSize=20};
                speaker=new GUIStyle(GUI.skin.label){fontSize=19,fontStyle=FontStyle.Bold};
                speech=new GUIStyle(GUI.skin.label){fontSize=22,wordWrap=true};
                if(myanmar) {
                    dialogueFont=Font.CreateDynamicFontFromOSFont(new[]{"Noto Sans Myanmar","Myanmar Text","Padauk"},22);
                    if(dialogueFont!=null) control.font=speaker.font=speech.font=dialogueFont;
                }
            }
            var previous=GUI.matrix;
            float scale=viewport.width/1280f;
            GUI.matrix=Matrix4x4.TRS(new Vector3(viewport.x,viewport.y,0),Quaternion.identity,new Vector3(scale,scale,1));
            if(loadFailed) {
                GUI.Box(new Rect(210,270,860,84),"");
                GUI.Label(new Rect(235,286,810,62),myanmar?"ဇာတ်ဝင်ခန်း ဖွင့်မရပါ။ တိုက်ပွဲသို့ ဆက်သွားနိုင်ပါသည်။":
                    "The bridge artwork could not load. You can still enter the battle.",speech);
            }
            for(int i=0;!loadFailed && i<Cues.Length;i++) if(elapsed>=Cues[i]&&elapsed<CueEnds[i]) {
                int who=Speakers[i];
                Vector3 foot=family[who].root.localPosition;
                float x=Mathf.Clamp(foot.x*100-190,15,785);
                float y=Mathf.Clamp(720-foot.y*100-family[who].root.localScale.y*100-125,12,500);
                GUI.Box(new Rect(x,y,480,116),"");
                GUI.Label(new Rect(x+14,y+5,452,29),myanmar?NamesMM[who]:Names[who],speaker);
                GUI.Label(new Rect(x+14,y+34,452,79),myanmar?LinesMM[i]:Lines[i],speech);
                break;
            }
            bool quit=GUI.Button(new Rect(22,648,165,55),myanmar?"မီနူး":"Back to menu",control);
            if(GUI.Button(new Rect(848,648,160,55),paused?(myanmar?"ဆက်ကြည့်ရန်":"Resume"):(myanmar?"ခေတ္တရပ်":"Pause"),control))paused=!paused;
            bool skip=GUI.Button(new Rect(1024,648,232,55),myanmar?"တိုက်ပွဲသို့":"Skip to battle",control);
            GUI.matrix=previous;
            if(quit)back();else if(skip)enterBattle();
        }
    }
}
