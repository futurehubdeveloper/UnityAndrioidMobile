using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DynastyOfHeroes.Mobile {
    /// <summary>
    /// Native Unity 3D Village Escape PLAYTEST: one fully interactive combat map.
    /// No HTML, JS engine, WebView or imported battle webpage is involved.
    /// </summary>
    public sealed class DOHVillageGame : MonoBehaviour {
        enum Choice { Select, Move, Attack, Chop, Bash, Triple, Rush, Hook }
        Choice choice=Choice.Select;
        VillageCombat battle;
        VillageUnit selected;
        Camera view;
        GameObject stage;
        Action exit;
        bool busy;
        string message="Select a hero, choose Move or Attack, then tap the board.";
        readonly Dictionary<VillageUnit,DOHWalkFigure> figures=new Dictionary<VillageUnit,DOHWalkFigure>();
        readonly Dictionary<VillageUnit,TextMesh> labels=new Dictionary<VillageUnit,TextMesh>();
        GUIStyle button,info,title,log;
        const float Tile=1f;

        public void Open(Action onExit) {
            exit=onExit;StopAllCoroutines();busy=false;choice=Choice.Select;
            if(stage!=null)Destroy(stage);
            figures.Clear();labels.Clear();
            battle=new VillageCombat();
            stage=new GameObject("Village Escape - Native Unity Combat");
            BuildMap();
            foreach(var unit in battle.Units)SpawnUnit(unit);
            selected=battle.General;
            view=Camera.main;
            if(view==null){
                var camObject=new GameObject("DOH Village Camera");view=camObject.AddComponent<Camera>();
                camObject.tag="MainCamera";camObject.transform.SetParent(stage.transform);
            }
            view.orthographic=true;view.orthographicSize=8.1f;
            view.transform.position=new Vector3(8.3f,17f,-13.5f);
            view.transform.LookAt(new Vector3(8f,0,2.5f));
            view.clearFlags=CameraClearFlags.SolidColor;
            view.backgroundColor=new Color(.75f,.68f,.56f);
            message="Village Escape · Reach the golden gate with ANY hero or defeat all guards.";
        }
        void OnDestroy(){if(stage!=null)Destroy(stage);}
        GameObject Box(string name,Vector3 pos,Vector3 size,Color tint) {
            var go=GameObject.CreatePrimitive(PrimitiveType.Cube);go.name=name;
            go.transform.SetParent(stage.transform,false);
            go.transform.localPosition=pos;go.transform.localScale=size;
            var shader=Shader.Find("Standard");
            if(shader==null)shader=Shader.Find("Universal Render Pipeline/Lit");
            if(shader==null)shader=Shader.Find("Sprites/Default");
            if(shader!=null){
                var mat=new Material(shader);mat.color=tint;go.GetComponent<Renderer>().material=mat;
            }
            return go;
        }
        void BuildMap(){
            var dirt=new Color(.61f,.53f,.40f);
            Box("Road and ground",new Vector3(7.5f,-.28f,2.45f),new Vector3(17f,.48f,15.4f),dirt);
            for(int y=-4;y<VillageCombat.Height;y++)for(int x=0;x<VillageCombat.Width;x++){
                if(!battle.OnBoard(x,y))continue;
                bool wet=battle.IsWet(x,y);
                Color tone=wet?new Color(.49f,.54f,.51f):
                    ((x+y)&1)==0?new Color(.70f,.63f,.49f):new Color(.66f,.59f,.45f);
                if(battle.IsGate(x,y))tone=new Color(.83f,.70f,.37f);
                if(battle.IsWell(x,y))tone=new Color(.36f,.34f,.29f);
                Box("Walkable tile "+x+","+y,new Vector3(x,.008f,y),
                    new Vector3(.97f,.035f,.97f),tone);
            }
            Box("Stone village well",new Vector3(9,.38f,5),new Vector3(.83f,.72f,.83f),
                new Color(.39f,.35f,.30f));
            Box("Gate post L",new Vector3(12.5f,1.0f,-.37f),new Vector3(.42f,2f,.42f),
                new Color(.45f,.32f,.23f));
            Box("Gate post R",new Vector3(15.5f,1.0f,-.37f),new Vector3(.42f,2f,.42f),
                new Color(.45f,.32f,.23f));
            Box("Gate beam",new Vector3(14f,2.03f,-.37f),new Vector3(3.45f,.27f,.43f),
                new Color(.45f,.32f,.23f));
            var lamp=new GameObject("Soft daylight").AddComponent<Light>();
            lamp.type=LightType.Directional;lamp.intensity=.85f;
            lamp.color=new Color(1f,.92f,.83f);lamp.transform.SetParent(stage.transform);
            lamp.transform.rotation=Quaternion.Euler(56f,32f,0);
        }
        void SpawnUnit(VillageUnit u){
            var cloth=u.Id=="general"?new Color(.42f,.29f,.20f):
                u.Id=="tint"?new Color(.46f,.34f,.28f):
                u.Id=="pyae"?new Color(.47f,.42f,.31f):
                u.Id=="commander"?new Color(.51f,.23f,.21f):new Color(.45f,.33f,.28f);
            var skin=new Color(.76f,.56f,.40f);
            var rig=DOHWalkFigure.Create(u.DisplayName,cloth,skin,stage.transform);
            rig.transform.position=Point(u.X,u.Y);figures[u]=rig;
            var label=new GameObject("UnitLabel").AddComponent<TextMesh>();
            label.transform.SetParent(rig.transform,false);
            label.transform.localPosition=new Vector3(0,2.22f,0);
            label.characterSize=.13f;label.fontSize=50;
            label.alignment=TextAlignment.Center;label.anchor=TextAnchor.MiddleCenter;
            label.color=u.Enemy?new Color(.31f,.12f,.10f):new Color(.15f,.21f,.14f);
            labels[u]=label;
        }
        Vector3 Point(int x,int y){return new Vector3(x,0.03f,y);}
        void Update(){
            if(battle==null||view==null)return;
            foreach(var pair in labels){
                if(pair.Value==null)continue;
                var u=pair.Key;pair.Value.text=u.DisplayName+" Lv"+u.Level+
                    (u.DazeTurns>0?" DAZE":"")+(u.Slipped?" SLIP":"");
                Vector3 toCam=view.transform.position-pair.Value.transform.position;
                if(toCam.sqrMagnitude>.01f)pair.Value.transform.rotation=Quaternion.LookRotation(toCam);
            }
            if(busy||battle.Result!=""||!battle.HeroesTurn||!Input.GetMouseButtonDown(0))return;
            float s=Mathf.Min(Screen.width/1280f,Screen.height/720f);
            float ox=(Screen.width-1280f*s)*.5f,oy=(Screen.height-720f*s)*.5f;
            Vector3 cursor=Input.mousePosition;
            float uiX=(cursor.x-ox)/s,uiY=(Screen.height-cursor.y-oy)/s;
            if(uiX<342||uiY>615||(uiX>1020&&uiY<85))return;
            Ray ray=view.ScreenPointToRay(cursor);
            var plane=new Plane(Vector3.up,Vector3.zero);
            float enter;
            if(!plane.Raycast(ray,out enter))return;
            Vector3 hit=ray.GetPoint(enter);
            int x=Mathf.RoundToInt(hit.x),y=Mathf.RoundToInt(hit.z);
            if(!battle.OnBoard(x,y))return;
            var other=battle.At(x,y);
            if(other!=null&&!other.Enemy){
                selected=other;choice=Choice.Select;message="Selected "+selected.DisplayName;
                return;
            }
            if(selected==null||selected.Disabled){message="Choose a hero who can act.";return;}
            if(choice==Choice.Move){
                var outcome=battle.Move(selected,x,y);
                if(outcome.Success)StartCoroutine(AnimateMove(selected,outcome));
                else message=outcome.Message;
                return;
            }
            if(choice==Choice.Rush){
                var outcome=battle.Rush(selected,x,y);
                if(outcome.Success)StartCoroutine(AnimateRush(selected,outcome));
                else message=outcome.Message;
                return;
            }
            if(other!=null&&other.Enemy&&(choice==Choice.Attack||choice==Choice.Chop||
                choice==Choice.Bash||choice==Choice.Triple||choice==Choice.Hook)){
                StartCoroutine(AnimateAttack(selected,other,SelectedSkill()));
            }else message="Choose Move, Attack or a skill; then tap a valid target.";
        }
        VillageSkill SelectedSkill(){
            switch(choice){
                case Choice.Chop:return VillageSkill.MightyChop;
                case Choice.Bash:return VillageSkill.ShoulderBash;
                case Choice.Triple:return VillageSkill.TripleThrust;
                case Choice.Hook:return selected!=null&&selected.NextHookRight?VillageSkill.RightHook:VillageSkill.LeftHook;
                default:return VillageSkill.Normal;
            }
        }
        IEnumerator Travel(DOHWalkFigure figure,Vector3 point,float speed=4f){
            Vector3 prior=figure.transform.position;float limit=0;
            while(Vector3.Distance(figure.transform.position,point)>.04f&&limit<3f){
                float dt=Mathf.Max(.001f,Time.deltaTime);
                Vector3 before=figure.transform.position;
                var delta=point-before;delta.y=0;
                if(delta.sqrMagnitude>.002f){
                    figure.transform.rotation=Quaternion.RotateTowards(
                        figure.transform.rotation,Quaternion.LookRotation(delta),560f*dt);
                }
                figure.transform.position=Vector3.MoveTowards(before,point,speed*dt);
                figure.Walk(Vector3.Distance(before,figure.transform.position));
                limit+=dt;yield return null;
            }
            figure.transform.position=point;figure.Stop();
            if(limit>=3f)Debug.LogWarning("Village walking exceeded expected duration.");
        }
        IEnumerator AnimateMove(VillageUnit u,VillageAction action){
            busy=true;choice=Choice.Select;
            foreach(var tile in action.Path)yield return Travel(figures[u],Point(tile.x,tile.y));
            if(action.Slipped){figures[u].Act("slip",.7f);yield return new WaitForSeconds(.5f);}
            message=action.Message;busy=false;
        }
        IEnumerator AnimateRush(VillageUnit u,VillageAction action){
            busy=true;choice=Choice.Select;
            foreach(var tile in action.Path)yield return Travel(figures[u],Point(tile.x,tile.y),6f);
            figures[u].Act(action.Slipped?"slip":"thrust",.7f);
            foreach(var t in action.Targets)if(figures.ContainsKey(t))figures[t].Act("hit",.7f);
            yield return new WaitForSeconds(.55f);
            foreach(var t in action.Targets)if(!t.Standing)figures[t].gameObject.SetActive(false);
            message=action.Message;busy=false;
        }
        IEnumerator AnimateAttack(VillageUnit attacker,VillageUnit target,VillageSkill skill){
            if(!battle.CanAct(attacker)||attacker.Acted||!battle.InRange(attacker,target,skill)){
                message="Target outside weapon range or unit has acted.";yield break;
            }
            busy=true;choice=Choice.Select;
            var a=figures[attacker];var b=figures[target];
            var face=b.transform.position-a.transform.position;face.y=0;
            if(face.sqrMagnitude>.01f)a.transform.rotation=Quaternion.LookRotation(face);
            a.Act(skill==VillageSkill.ShoulderBash?"bash":
                skill==VillageSkill.LeftHook?"hook":
                skill==VillageSkill.TripleThrust||skill==VillageSkill.DoubleThrust?"thrust":"slash",.65f);
            yield return new WaitForSeconds(.26f);
            var action=battle.Strike(attacker,target,skill);
            if(action.Success){
                b.Act(action.Dazed?"slip":"hit",.6f);
                if(action.Knockback)yield return Travel(b,Point(target.X,target.Y),5f);
            }
            yield return new WaitForSeconds(.34f);
            if(!target.Standing)b.gameObject.SetActive(false);
            message=action.Message;busy=false;
        }
        VillageUnit Closest(VillageUnit source){
            VillageUnit best=null;int distance=9999;
            foreach(var u in battle.Units){
                if(!u.Standing||u.Enemy==source.Enemy)continue;
                int d=battle.Distance(source,u);
                if(d<distance){distance=d;best=u;}
            }
            return best;
        }
        Vector2Int? FindEnemyStep(VillageUnit enemy,VillageUnit target){
            int best=battle.Distance(enemy,target);
            Vector2Int? step=null;int bestLength=999;
            for(int y=-4;y<VillageCombat.Height;y++)for(int x=0;x<VillageCombat.Width;x++){
                if(!battle.Free(x,y))continue;
                int distance=Mathf.Abs(x-target.X)+Mathf.Abs(y-target.Y);
                if(distance>=best)continue;
                var path=battle.Path(enemy,x,y,2);
                if(path.Count==0)continue;
                if(distance<best||(distance==best&&path.Count<bestLength)){
                    best=distance;bestLength=path.Count;step=new Vector2Int(x,y);
                }
            }
            return step;
        }
        IEnumerator GuardsTurn(){
            if(busy||battle.Result!="")yield break;
            busy=true;choice=Choice.Select;battle.BeginGuards();
            message="Royal Guards are moving...";
            yield return new WaitForSeconds(.28f);
            foreach(var guard in battle.Units){
                if(!guard.Enemy||!guard.Standing||battle.Result!="")continue;
                if(guard.Disabled)continue;
                if(guard.Id=="commander"&&battle.Frenzy()){
                    figures[guard].Act("frenzy",.9f);
                    message="BATTLE FRENZY! Guards gain 10 levels, up to Lv60. −"+VillageCombat.SupportManaCost(guard)+" MP.";
                    yield return new WaitForSeconds(.8f);continue;
                }
                var target=Closest(guard);if(target==null)break;
                if(guard.Id=="commander"){
                    var wounded=battle.WeakestInjuredGuard();
                    if(wounded!=null&&battle.Potion(wounded)){
                        figures[guard].Act("valor",.7f);
                        message="Commander healed "+wounded.DisplayName+" with a potion.";
                        yield return new WaitForSeconds(.55f);continue;
                    }
                }
                VillageSkill skill=guard.Id=="commander"?VillageSkill.CrossSlash:VillageSkill.Normal;
                if(!battle.InRange(guard,target,skill)){
                    var destination=FindEnemyStep(guard,target);
                    if(destination.HasValue){
                        var move=battle.Move(guard,destination.Value.x,destination.Value.y);
                        if(move.Success){
                            foreach(var tile in move.Path)yield return Travel(figures[guard],Point(tile.x,tile.y));
                            if(move.Slipped){
                                figures[guard].Act("slip",.6f);
                                message=guard.DisplayName+" slipped!";
                                yield return new WaitForSeconds(.35f);continue;
                            }
                        }
                    }
                }
                if(guard.Disabled||!target.Standing)continue;
                skill=guard.Id=="commander"&&battle.InRange(guard,target,VillageSkill.CrossSlash)&&
                      guard.MP>=Mathf.CeilToInt(guard.MaxMP*.15f)?VillageSkill.CrossSlash:
                      guard.Role=="guard"&&guard.MP>=Mathf.CeilToInt(guard.MaxMP*.15f)?
                      VillageSkill.DoubleThrust:VillageSkill.Normal;
                if(!battle.InRange(guard,target,skill)){
                    if(battle.Defend(guard))message=guard.DisplayName+" defends.";
                    continue;
                }
                var attacker=figures[guard],victim=figures[target];
                Vector3 direction=victim.transform.position-attacker.transform.position;
                direction.y=0;
                if(direction.sqrMagnitude>.01f)attacker.transform.rotation=Quaternion.LookRotation(direction);
                attacker.Act(skill==VillageSkill.CrossSlash?"slash":"thrust",.7f);
                yield return new WaitForSeconds(.28f);
                var hit=battle.Strike(guard,target,skill);
                if(hit.Success)victim.Act(hit.Dazed?"slip":"hit",.7f);
                message=hit.Message;
                yield return new WaitForSeconds(.35f);
                if(!target.Standing)victim.gameObject.SetActive(false);
            }
            if(battle.Result=="")battle.FinishGuards();
            message=battle.Result!=""?battle.Result:"Round "+battle.Round+" - Heroes' turn.";
            busy=false;
        }
        void PrepareStyles(){
            if(button!=null)return;
            button=new GUIStyle(GUI.skin.button){fontSize=21,alignment=TextAnchor.MiddleCenter,wordWrap=true};
            info=new GUIStyle(GUI.skin.label){fontSize=18,wordWrap=true};
            info.normal.textColor=new Color(.20f,.16f,.11f);
            title=new GUIStyle(info){fontSize=25,fontStyle=FontStyle.Bold};
            log=new GUIStyle(GUI.skin.box){fontSize=21,alignment=TextAnchor.MiddleLeft,wordWrap=true};
        }
        void SetChoice(Choice value,string instruction){choice=value;message=instruction;}
        bool Press(Rect rect,string caption,Action action){
            if(GUI.Button(rect,caption,button)){
                if(!busy&&battle.Result=="")action();
                return true;
            }
            return false;
        }
        void OnGUI(){
            if(battle==null)return;
            PrepareStyles();
            var old=GUI.matrix;float s=Mathf.Min(Screen.width/1280f,Screen.height/720f);
            GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-1280f*s)*.5f,(Screen.height-720f*s)*.5f,0),
                Quaternion.identity,new Vector3(s,s,1));
            GUI.Box(new Rect(12,12,324,594),"");
            GUI.Label(new Rect(24,21,300,35),"VILLAGE ESCAPE",title);
            GUI.Label(new Rect(24,58,306,29),"Round "+battle.Round+" - "+(battle.HeroesTurn?"Heroes":"Guards"),info);
            if(selected!=null){
                GUI.Label(new Rect(24,93,300,35),selected.DisplayName+" · Lv "+selected.Level,title);
                GUI.Label(new Rect(24,132,306,35),"HP "+selected.HP+"/"+selected.MaxHP+"  MP "+selected.MP+"/"+selected.MaxMP,info);
                GUI.Label(new Rect(24,166,306,48),
                    "Move "+(selected.Moved?"USED":"READY")+"  /  Action "+(selected.Acted?"USED":"READY")+
                    (selected.DazeTurns>0?"  (DAZED)":"") ,info);
            }
            if(battle.HeroesTurn&&battle.Result==""&&!busy){
                Press(new Rect(25,227,143,50),"Move",()=>SetChoice(Choice.Move,"Tap a reachable free tile (3 steps)."));
                Press(new Rect(180,227,143,50),"Attack",()=>SetChoice(Choice.Attack,"Tap an enemy within weapon reach."));
                if(selected!=null&&selected.Id=="general"){
                    int mana=VillageCombat.SupportManaCost(selected);
                    string valorLabel="Valor · "+mana+" MP"+(battle.Round<battle.ValorReady?" · T"+battle.ValorReady:"");
                    Press(new Rect(25,294,298,49),valorLabel,()=>{
                        if(battle.Valor(selected)){figures[selected].Act("valor",.9f);message="BATTLE! +10% ATK/DEF for five turns.";}
                        else message=selected.MP<mana?"Not enough MP for Valor.":"Valor unavailable.";});
                    Press(new Rect(25,352,298,49),"Left / Right Hook",()=>SetChoice(Choice.Hook,"Tap an adjacent enemy for a hook."));
                }else if(selected!=null&&selected.Id=="tint"){
                    Press(new Rect(25,294,298,49),"Pa Khone Tite · Bash",()=>SetChoice(Choice.Bash,"Tap a guard to push and daze."));
                    Press(new Rect(25,352,298,49),"Dar Ma Gyi Khote · Chop",()=>SetChoice(Choice.Chop,"Tap an enemy for Mighty Chop."));
                }else if(selected!=null&&selected.Id=="pyae"){
                    Press(new Rect(25,294,298,49),"3 Sint Thoe · Triple",()=>SetChoice(Choice.Triple,"Tap a target for three spear thrusts."));
                    Press(new Rect(25,352,298,49),"Hlan Soot Htoe · Rush",()=>SetChoice(Choice.Rush,"Tap a target in a valid three-tile line."));
                }
                Press(new Rect(25,416,143,49),"Defend",()=>{
                    message=battle.Defend(selected)?selected.DisplayName+" is defending (+30%).":"Cannot defend.";});
                Press(new Rect(180,416,143,49),"Herb ("+battle.Herbs+")",()=>{
                    message=battle.Herb(selected)?selected.DisplayName+" recovered HP.":"Cannot use herb.";});
                Press(new Rect(25,484,298,54),"END TURN",()=>StartCoroutine(GuardsTurn()));
            }else GUI.Label(new Rect(25,235,298,255),busy?"Action in progress...":battle.Result,info);
            GUI.Label(new Rect(25,552,300,44),"Win: escape with ONE hero or defeat all guards.",info);
            GUI.Box(new Rect(350,623,905,81),message,log);
            if(GUI.Button(new Rect(1041,18,214,53),"Back to Menu",button))exit?.Invoke();
            if(battle.Result!=""){
                GUI.Box(new Rect(433,218,567,212),"");
                GUI.Label(new Rect(456,244,525,65),battle.Result,title);
                if(GUI.Button(new Rect(494,343,201,59),"RETRY",button))Open(exit);
                if(GUI.Button(new Rect(726,343,201,59),"MAIN MENU",button))exit?.Invoke();
            }
            GUI.matrix=old;
        }
    }
}