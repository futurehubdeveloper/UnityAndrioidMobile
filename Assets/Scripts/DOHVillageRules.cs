using System;
using System.Collections.Generic;
using UnityEngine;

namespace DynastyOfHeroes.Mobile {
    // Native C# port of the approved Village Escape rules, not a browser runtime.
    // Canon: futurehubdeveloper/DynastyofHeros/main/village-battle.js
    public enum VillageSkill {
        Normal, MightyChop, ShoulderBash, TripleThrust, RushLine,
        LeftHook, RightHook, CrossSlash, DoubleThrust
    }
    public sealed class VillageUnit {
        public string Id, DisplayName, Role, Rank, Weapon;
        public bool Enemy, Moved, Acted, Defending, Escaped, Slipped, NextHookRight;
        public int Level, X, Y, HP, MP, DazeTurns, ValorTurns;
        public int RankFactor { get { return Rank=="Legend" ? 9 : Rank=="Epic" ? 7 : Rank=="Master" ? 5 : 4; } }
        public int MaxHP { get { return 10*Level*RankFactor; } }
        public int MaxMP { get { return 10*Level*RankFactor; } }
        public int Strength { get { return Mathf.RoundToInt(5f*Level*RankFactor*(ValorTurns>0 ? 1.1f : 1f)); } }
        public int Defence { get { return Defending ? Mathf.RoundToInt(Strength*1.3f) : Strength; } }
        public bool Standing { get { return HP>0&&!Escaped; } }
        public bool Disabled { get { return !Standing||Slipped||DazeTurns>0; } }
        public VillageUnit(string id,string name,string role,string rank,int level,string weapon,int x,int y,bool enemy){
            Id=id; DisplayName=name; Role=role; Rank=rank; Level=level; Weapon=weapon;
            X=x; Y=y; Enemy=enemy; HP=MaxHP; MP=MaxMP;
        }
    }
    public sealed class VillageAction {
        public bool Success, Slipped, Critical, Dazed, Knockback;
        public int Damage, Hits;
        public string Message="";
        public readonly List<Vector2Int> Path=new List<Vector2Int>();
        public readonly List<VillageUnit> Targets=new List<VillageUnit>();
    }
    public sealed class VillageCombat {
        public const int Width=16, Height=10;
        public readonly List<VillageUnit> Units=new List<VillageUnit>();
        public int Round {get;private set;}=1;
        public int ValorReady {get;private set;}=1;
        public int OrderReady {get;private set;}=1;
        public int OrdersGiven {get;private set;}=0;
        public int Potions {get;private set;}=3;
        public int Herbs {get;private set;}=2;
        public bool HeroesTurn {get;private set;}=true;
        public string Result {get;private set;}="";
        public VillageUnit General { get {return Find("general");} }
        public VillageUnit Commander {get{return Find("commander");}}
        readonly System.Random random;
        static readonly Vector2Int[] Neighbors={Vector2Int.right,Vector2Int.up,Vector2Int.left,Vector2Int.down};
        static readonly int[,] HutRows={{6,7},{5,8},{4,9},{3,10}};
        public VillageCombat(int seed=1776) {
            random=new System.Random(seed);
            Units.Add(new VillageUnit("general","General Min Sithu","general","Legend",54,"Fists",5,1,false));
            Units.Add(new VillageUnit("tint","Nga Tint","tint","Epic",42,"Sword",4,0,false));
            Units.Add(new VillageUnit("pyae","Nga Pyae Wa","pyae","Master",34,"Spear",3,2,false));
            Units.Add(new VillageUnit("commander","Royal Commander","commander","Legend",60,"Sword",14,1,true));
            int[,] guards={{12,3},{13,6},{2,7},{0,5},{0,8}};
            for(int i=0;i<5;i++)Units.Add(new VillageUnit("guard-"+(i+1),"Royal Guard "+(i+1),"guard","Elite",45,"Spear",guards[i,0],guards[i,1],true));
        }
        public VillageUnit Find(string id){return Units.Find(u=>u.Id==id);}
        public bool OnBoard(int x,int y){
            if(x<0||x>=Width||y< -4||y>=Height)return false;
            if(y>=0)return true;
            int row=y+4;return x>=HutRows[row,0]&&x<=HutRows[row,1];
        }
        public bool IsGate(int x,int y){return y==0&&x>=13&&x<Width;}
        public bool IsWell(int x,int y){return x==9&&y==5;}
        public bool IsWet(int x,int y){
            return (x==5&&y==9)||(x==6&&y==5)||(x==11&&y==2)||
                   Mathf.Abs(x-9)+Mathf.Abs(y-5)==1;
        }
        public VillageUnit At(int x,int y){return Units.Find(u=>u.Standing&&u.X==x&&u.Y==y);}
        public bool Free(int x,int y){return OnBoard(x,y)&&!IsWell(x,y)&&At(x,y)==null;}
        public int Distance(VillageUnit a,VillageUnit b){return Mathf.Abs(a.X-b.X)+Mathf.Abs(a.Y-b.Y);}
        public int Damage(VillageUnit a,VillageUnit b,float multiple=1f){
            float s=a.Strength;return Mathf.Max(1,Mathf.FloorToInt(multiple*s*s/(s+b.Defence)));
        }
        public bool CanAct(VillageUnit u){return u!=null&&Result==""&&u.Enemy!=HeroesTurn&&!u.Disabled;}
        public bool InRange(VillageUnit a,VillageUnit b,VillageSkill skill){
            if(a==null||b==null||!b.Standing)return false;
            int dx=Mathf.Abs(a.X-b.X),dy=Mathf.Abs(a.Y-b.Y),d=dx+dy;
            if(skill==VillageSkill.CrossSlash)return d>=1&&d<=2&&(dx==0||dy==0);
            if(skill==VillageSkill.LeftHook||skill==VillageSkill.RightHook)return d==1;
            return d==1||(a.Weapon=="Spear"&&d==2&&(dx==0||dy==0));
        }
        // Shortest grid path. Requires a vacant destination; never walks through units or the well.
        public List<Vector2Int> Path(VillageUnit mover,int x,int y,int maxSteps){
            var empty=new List<Vector2Int>();
            if(mover==null||!mover.Standing||!Free(x,y))return empty;
            Vector2Int origin=new Vector2Int(mover.X,mover.Y),goal=new Vector2Int(x,y);
            var queue=new Queue<Vector2Int>();var visited=new HashSet<Vector2Int>();
            var prev=new Dictionary<Vector2Int,Vector2Int>();
            queue.Enqueue(origin);visited.Add(origin);
            while(queue.Count>0){
                var p=queue.Dequeue();if(p==goal)break;
                foreach(var direction in Neighbors){
                    var next=p+direction;
                    if(!Free(next.x,next.y)||!visited.Add(next))continue;
                    prev[next]=p;queue.Enqueue(next);
                }
            }
            if(!visited.Contains(goal))return empty;
            var reverse=new List<Vector2Int>();
            for(var at=goal;at!=origin;at=prev[at])reverse.Add(at);
            reverse.Reverse();
            return reverse.Count<=maxSteps?reverse:empty;
        }
        public VillageAction Move(VillageUnit u,int x,int y){
            var e=new VillageAction{Message="Move unavailable"};
            if(!CanAct(u)||u.Moved)return e;
            var route=Path(u,x,y,u.Enemy?2:3);
            if(route.Count==0)return e;
            e.Success=true;
            foreach(var p in route){
                e.Path.Add(p);u.X=p.x;u.Y=p.y;
                if(IsWet(p.x,p.y)&&random.NextDouble()<.10){
                    u.Slipped=true;u.Acted=true;e.Slipped=true;break;
                }
            }
            u.Moved=true;
            if(!u.Enemy&&IsGate(u.X,u.Y))u.Escaped=true;
            CheckResult();
            e.Message=e.Slipped?u.DisplayName+" slipped in a puddle!":u.DisplayName+" moved.";
            if(Result!="")e.Message=Result;return e;
        }
        bool Eligible(VillageUnit a,VillageUnit b,VillageSkill skill){
            if(!CanAct(a)||a.Acted||b==null||!b.Standing||a.Enemy==b.Enemy||!InRange(a,b,skill))return false;
            if(skill==VillageSkill.ShoulderBash||skill==VillageSkill.MightyChop)return a.Id=="tint";
            if(skill==VillageSkill.TripleThrust)return a.Id=="pyae";
            if(skill==VillageSkill.LeftHook||skill==VillageSkill.RightHook)return a.Id=="general";
            if(skill==VillageSkill.CrossSlash)return a.Id=="commander";
            if(skill==VillageSkill.DoubleThrust)return a.Role=="guard";
            return skill==VillageSkill.Normal;
        }
        int SkillCost(VillageUnit u,VillageSkill skill){return Mathf.CeilToInt(u.MaxMP*(skill==VillageSkill.Normal?0f:.15f));}
        public VillageAction Strike(VillageUnit a,VillageUnit b,VillageSkill skill=VillageSkill.Normal){
            var e=new VillageAction{Message="Attack unavailable"};
            if(!Eligible(a,b,skill))return e;
            int cost=SkillCost(a,skill);
            if(a.MP<cost){e.Message="Not enough MP";return e;}
            a.MP-=cost;a.Acted=true;e.Success=true;e.Targets.Add(b);
            float power=skill==VillageSkill.MightyChop?2f:skill==VillageSkill.ShoulderBash?1.15f:
                (skill==VillageSkill.LeftHook||skill==VillageSkill.RightHook)?1.5f:1f;
            if(skill==VillageSkill.MightyChop&&random.NextDouble()<.20){power=5f;e.Critical=true;}
            int hits=skill==VillageSkill.TripleThrust?3:
                skill==VillageSkill.DoubleThrust?2:
                skill==VillageSkill.CrossSlash?2:1;
            for(int n=0;n<hits&&b.HP>0;n++){
                int damage=Damage(a,b,power);b.HP=Mathf.Max(0,b.HP-damage);
                e.Damage+=damage;e.Hits++;
            }
            if(b.Standing&&skill==VillageSkill.ShoulderBash&&b.Role=="guard"){
                b.DazeTurns=Mathf.Max(b.DazeTurns,2);e.Dazed=true;
                int bx=b.X+b.X-a.X,by=b.Y+b.Y-a.Y;
                var collision=At(bx,by);
                if(collision!=null&&collision.Enemy==b.Enemy){
                    collision.DazeTurns=Mathf.Max(collision.DazeTurns,2);e.Targets.Add(collision);
                }else if(Free(bx,by)){b.X=bx;b.Y=by;e.Knockback=true;}
            }else if(b.Standing&&(skill==VillageSkill.TripleThrust||skill==VillageSkill.DoubleThrust)&&
                random.NextDouble()<(a.Enemy ? 0.25 : 0.50)){
                b.DazeTurns=Mathf.Max(b.DazeTurns,1);e.Dazed=true;
            }
            if(a.Id=="general"&&(skill==VillageSkill.LeftHook||skill==VillageSkill.RightHook))
                a.NextHookRight=!a.NextHookRight;
            CheckResult();
            e.Message=a.DisplayName+" hit "+b.DisplayName+" for "+e.Damage+
                (e.Critical?" (CRITICAL)":"")+(e.Dazed?" (DAZE)":"")+(e.Knockback?" (PUSH)":"");
            return e;
        }
        public VillageAction Rush(VillageUnit a,int clickX,int clickY){
            var e=new VillageAction{Message="No Rush Line target"};
            if(a==null||a.Id!="pyae"||!CanAct(a)||a.Acted||a.MP<SkillCost(a,VillageSkill.RushLine))return e;
            foreach(var d in Neighbors){
                var land=new Vector2Int(a.X+d.x,a.Y+d.y);
                if(!Free(land.x,land.y))continue;
                var tiles=new List<Vector2Int>();
                var targets=new List<VillageUnit>();
                for(int i=1;i<=3;i++){
                    int x=land.x+d.x*i,y=land.y+d.y*i;
                    if(!OnBoard(x,y)||IsWell(x,y))break;
                    tiles.Add(new Vector2Int(x,y));
                    var u=At(x,y);if(u!=null&&u.Enemy)targets.Add(u);
                }
                if(targets.Count==0)continue;
                bool clicked=land.x==clickX&&land.y==clickY;
                foreach(var tile in tiles)if(tile.x==clickX&&tile.y==clickY)clicked=true;
                if(!clicked)continue;
                a.MP-=SkillCost(a,VillageSkill.RushLine);a.Acted=true;a.Moved=true;
                a.X=land.x;a.Y=land.y;e.Path.Add(land);e.Success=true;
                if(IsWet(a.X,a.Y)&&random.NextDouble()<.10){
                    a.Slipped=true;e.Slipped=true;
                }else{
                    foreach(var b in targets){
                        int damage=Damage(a,b,1.4f);b.HP=Mathf.Max(0,b.HP-damage);
                        e.Damage+=damage;e.Hits++;e.Targets.Add(b);
                        if(b.Standing&&random.NextDouble()<.10){b.DazeTurns=Mathf.Max(b.DazeTurns,1);e.Dazed=true;}
                    }
                }
                if(IsGate(a.X,a.Y))a.Escaped=true;
                CheckResult();e.Message=e.Slipped?"Nga Pyae Wa slipped during Rush Line!":
                    "Hlan Soot Htoe: "+e.Hits+" hit(s), "+e.Damage+" damage.";
                return e;
            }
            return e;
        }
        public bool Defend(VillageUnit u){if(!CanAct(u)||u.Acted)return false;u.Acted=true;u.Defending=true;return true;}
        const int SupportCooldown = 5;
        public static int SupportManaCost(VillageUnit u){return (u.MaxMP*15+99)/100;}
        public bool Valor(VillageUnit u){
            if(u!=General||!CanAct(u)||u.Acted||Round<ValorReady)return false;
            int mana=SupportManaCost(u);
            if(u.MP<mana)return false;
            u.MP-=mana;u.Acted=true;ValorReady=Round+SupportCooldown;
            foreach(var a in Units)if(!a.Enemy&&a.Standing)a.ValorTurns=5;
            return true;
        }
        public bool Herb(VillageUnit u){
            if(u==null||u.Enemy||!CanAct(u)||u.Acted||Herbs<1||u.HP>=u.MaxHP)return false;
            u.HP=Mathf.Min(u.MaxHP,u.HP+Mathf.CeilToInt(u.MaxHP*.35f));
            Herbs--;u.Acted=true;return true;
        }
        public bool Frenzy(){
            var c=Commander;
            if(!CanAct(c)||c.Acted||Round<3||Round<OrderReady)return false;
            int mana=SupportManaCost(c);
            if(c.MP<mana)return false;
            bool boosted=false;
            foreach(var u in Units){
                if(!u.Enemy||u==c||!u.Standing||u.Level>=c.Level)continue;
                float hp=(float)u.HP/u.MaxHP,mp=(float)u.MP/u.MaxMP;
                u.Level=Mathf.Min(c.Level,u.Level+10);
                u.HP=Mathf.Max(1,Mathf.RoundToInt(u.MaxHP*hp));
                u.MP=Mathf.RoundToInt(u.MaxMP*mp);boosted=true;
            }
            if(!boosted)return false;
            c.MP-=mana;c.Acted=true;OrderReady=Round+SupportCooldown;OrdersGiven++;return true;
        }
        public VillageUnit WeakestInjuredGuard(){
            VillageUnit best=null;float bestHealth=2f;
            foreach(var u in Units)if(u.Enemy&&u.Standing&&u.HP<u.MaxHP){
                float ratio=(float)u.HP/u.MaxHP;
                if(ratio<bestHealth){best=u;bestHealth=ratio;}
            }
            return best;
        }
        public bool Potion(VillageUnit target){
            var c=Commander;
            if(!CanAct(c)||c.Acted||Potions==0||target==null||!target.Enemy||
                !target.Standing||target.HP==target.MaxHP)return false;
            target.HP=Mathf.Min(target.MaxHP,target.HP+100);
            c.Acted=true;Potions--;return true;
        }
        public void BeginGuards(){
            if(!HeroesTurn||Result!="")return;
            HeroesTurn=false;
            foreach(var u in Units){
                if(!u.Enemy){u.Slipped=false;if(u.DazeTurns>0)u.DazeTurns--;}
                else{u.Moved=false;u.Acted=false;u.Defending=false;}
            }
        }
        public void FinishGuards(){
            if(HeroesTurn||Result!="")return;
            Round++;HeroesTurn=true;
            foreach(var u in Units){
                if(u.Enemy){u.Slipped=false;if(u.DazeTurns>0)u.DazeTurns--;}
                else{
                    u.Moved=false;u.Acted=false;u.Defending=false;
                    if(u.ValorTurns>0)u.ValorTurns--;
                }
            }
        }
        public bool CheckResult(){
            if(Result!="")return true;
            foreach(var u in Units)if(!u.Enemy&&u.Escaped){Result="VICTORY - One hero escaped!";return true;}
            bool anyEnemy=false,anyHero=false;
            foreach(var u in Units)if(u.Standing){if(u.Enemy)anyEnemy=true;else anyHero=true;}
            if(!anyEnemy)Result="VICTORY - Guards defeated!";
            else if(!anyHero)Result="DEFEAT - Family captured.";
            return Result!="";
        }
    }
}