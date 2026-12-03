using UnityEngine;

namespace DynastyOfHeroes.Mobile {
    /// <summary>
    /// A legged, grounded TEST avatar. It will be swapped for authored character
    /// models/animation clips after gameplay parity is stable.
    /// No Rigidbody: board movement is driven only by validated tile paths.
    /// </summary>
    public sealed class DOHWalkFigure : MonoBehaviour {
        Transform leftThigh,rightThigh,leftShin,rightShin,leftArm,rightArm,body,head;
        Transform leftFoot,rightFoot;
        float stride,walkBlend,actionLeft,actionElapsed;
        string action="";
        public bool Walking {get;private set;}
        public static DOHWalkFigure Create(string name,Color cloth,Color skin,Transform parent) {
            var root=new GameObject(name).transform;
            root.SetParent(parent,false);
            var figure=root.gameObject.AddComponent<DOHWalkFigure>();
            figure.Build(cloth,skin);
            return figure;
        }
        static Transform Pivot(string name,Transform parent,Vector3 local) {
            var p=new GameObject(name).transform;p.SetParent(parent,false);p.localPosition=local;return p;
        }
        static GameObject Shape(string name,PrimitiveType type,Transform parent,Vector3 pos,Vector3 scale,Color color) {
            var g=GameObject.CreatePrimitive(type);g.name=name;g.transform.SetParent(parent,false);
            g.transform.localPosition=pos;g.transform.localScale=scale;
            var collider=g.GetComponent<Collider>();if(collider!=null)Object.Destroy(collider);
            Shader shader=Shader.Find("Standard");
            if(shader==null)shader=Shader.Find("Universal Render Pipeline/Lit");
            if(shader==null)shader=Shader.Find("Sprites/Default");
            var renderer=g.GetComponent<Renderer>();
            if(shader!=null&&renderer!=null) {
                var material=new Material(shader);material.color=color;renderer.material=material;
            }
            return g;
        }
        void Build(Color cloth,Color skin) {
            body=Pivot("Body",transform,new Vector3(0,1.10f,0));
            Shape("chest",PrimitiveType.Capsule,body,Vector3.zero,new Vector3(.55f,.53f,.34f),cloth);
            Shape("sash",PrimitiveType.Cube,body,new Vector3(0,-.18f,.02f),new Vector3(.56f,.14f,.35f),
                new Color(.45f,.31f,.19f));
            head=Pivot("Head",body,new Vector3(0,.65f,0));
            Shape("head",PrimitiveType.Sphere,head,Vector3.zero,new Vector3(.43f,.46f,.41f),skin);
            var hair=new Color(.15f,.13f,.13f);
            Shape("hair",PrimitiveType.Sphere,head,new Vector3(0,.17f,-.04f),new Vector3(.44f,.22f,.38f),hair);
            Shape("eye left",PrimitiveType.Sphere,head,new Vector3(-.11f,.02f,.198f),
                new Vector3(.043f,.045f,.025f),new Color(.19f,.16f,.13f));
            Shape("eye right",PrimitiveType.Sphere,head,new Vector3(.11f,.02f,.198f),
                new Vector3(.043f,.045f,.025f),new Color(.19f,.16f,.13f));
            for(int side=-1;side<=1;side+=2){
                bool left=side<0;
                var thigh=Pivot(left?"Left thigh":"Right thigh",transform,new Vector3(side*.17f,.94f,0));
                Shape("thigh",PrimitiveType.Capsule,thigh,new Vector3(0,-.22f,0),
                    new Vector3(.24f,.43f,.25f),cloth);
                var shin=Pivot("Shin",thigh,new Vector3(0,-.43f,0));
                Shape("shin",PrimitiveType.Capsule,shin,new Vector3(0,-.23f,0),
                    new Vector3(.21f,.43f,.21f),new Color(.36f,.28f,.21f));
                var foot=Pivot("Foot",shin,new Vector3(0,-.45f,.12f));
                Shape("sandal",PrimitiveType.Cube,foot,Vector3.zero,new Vector3(.24f,.13f,.40f),
                    new Color(.36f,.25f,.16f));
                var arm=Pivot(left?"Left arm":"Right arm",body,new Vector3(side*.33f,.22f,0));
                Shape("sleeve",PrimitiveType.Capsule,arm,new Vector3(side*.03f,-.28f,0),
                    new Vector3(.21f,.44f,.21f),cloth);
                Shape("hand",PrimitiveType.Sphere,arm,new Vector3(side*.05f,-.67f,0),
                    new Vector3(.18f,.18f,.17f),skin);
                if(left){leftThigh=thigh;leftShin=shin;leftFoot=foot;leftArm=arm;}
                else{rightThigh=thigh;rightShin=shin;rightFoot=foot;rightArm=arm;}
            }
        }
        public void Walk(float actualHorizontalDistance) {
            Walking=actualHorizontalDistance>.0001f;
            if(Walking)stride+=actualHorizontalDistance*8.3f;
        }
        public void Stop(){Walking=false;}
        public void Act(string kind,float seconds=.55f) {
            action=kind;actionLeft=seconds;actionElapsed=0f;
        }
        void Update(){
            float dt=Time.deltaTime;
            walkBlend=Mathf.MoveTowards(walkBlend,Walking?1f:0f,dt*7f);
            if(actionLeft>0) {actionLeft-=dt;actionElapsed+=dt;}
            else action="";
            float left=Mathf.Sin(stride),right=-left;
            float legSwing=walkBlend*27f;
            leftThigh.localRotation=Quaternion.Euler(left*legSwing,0,0);
            rightThigh.localRotation=Quaternion.Euler(right*legSwing,0,0);
            leftShin.localRotation=Quaternion.Euler(Mathf.Max(0f,-left)*walkBlend*34f,0,0);
            rightShin.localRotation=Quaternion.Euler(Mathf.Max(0f,-right)*walkBlend*34f,0,0);
            leftFoot.localRotation=Quaternion.Euler(-left*legSwing*.40f,0,0);
            rightFoot.localRotation=Quaternion.Euler(-right*legSwing*.40f,0,0);
            float bodyLean=0,armL=-left*walkBlend*19f,armR=-right*walkBlend*19f;
            float headPitch=0;
            if(action!=""){
                float p=Mathf.Sin(Mathf.Clamp01(actionElapsed/.55f)*Mathf.PI);
                if(action=="slash"||action=="thrust"||action=="hook"||action=="bash"){
                    armR+=p*110f;armL-=p*17f;bodyLean+=p*12f;headPitch-=p*5f;
                }else if(action=="hit"||action=="slip"){
                    bodyLean-=p*27f;headPitch+=p*18f;armL-=p*38f;
                }else if(action=="valor"||action=="frenzy"||action=="victory"){
                    armL+=p*65f;armR+=p*65f;headPitch-=p*12f;
                }else if(action=="defend"){
                    armL+=p*48f;armR+=p*48f;
                }
            }
            leftArm.localRotation=Quaternion.Euler(armL,0,-3f);
            rightArm.localRotation=Quaternion.Euler(armR,0,3f);
            body.localRotation=Quaternion.Euler(bodyLean,0,0);
            body.localPosition=new Vector3(0,1.10f+walkBlend*.026f*Mathf.Abs(Mathf.Sin(stride)),0);
            head.localRotation=Quaternion.Euler(headPitch,0,0);
        }
    }
}