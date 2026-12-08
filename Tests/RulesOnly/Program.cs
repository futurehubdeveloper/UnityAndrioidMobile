using System;
using DynastyOfHeroes.Mobile;
static class Program {
    static int checks;
    static void Test(bool ok,string title){
        if(!ok)throw new Exception("FAILED: "+title);
        checks++;Console.WriteLine("PASS: "+title);
    }
    static void Main(){
        var g=new VillageCombat(1776);
        Test(g.Units.Count==9,"three heroes plus six enemies");
        Test(g.General.Level==54&&g.General.MaxHP==4860,"General Legend HP");
        Test(g.Find("tint").Level==42&&g.Find("pyae").Level==34,"brothers levels");
        Test(g.Commander.Level==60&&g.Commander.MaxHP==5400,"Commander level and stats");
        Test(g.OnBoard(6,-4)&&!g.OnBoard(5,-4),"hut walkable geometry");
        Test(!g.Free(9,5)&&g.IsWell(9,5),"well obstruction");
        Test(g.IsWet(9,4)&&g.IsWet(5,9),"puddle locations");
        Test(g.Path(g.General,9,5,3).Count==0,"cannot walk through well");
        Test(g.Path(g.General,14,1,3).Count==0,"cannot stand on commander");

        g.General.MP=728;
        Test(!g.Valor(g.General)&&g.ValorReady==1,"valor requires enough mana");
        g.General.MP=g.General.MaxMP;
        Test(g.Valor(g.General)&&g.General.MP==4131&&g.ValorReady==6,"valor costs 15% mana and has a five-turn cooldown");

        var bash=new VillageCombat(2);
        var tint=bash.Find("tint");var guard=bash.Find("guard-1");
        tint.X=8;tint.Y=7;guard.X=9;guard.Y=7;
        var outcome=bash.Strike(tint,guard,VillageSkill.ShoulderBash);
        Test(outcome.Success&&guard.DazeTurns==2,"shoulder bash applies 2 daze");
        Test(outcome.Knockback&&guard.X==10&&guard.Y==7,"shoulder bash pushes one tile");

        var hook=new VillageCombat(3);
        var target=hook.Find("guard-1");
        target.X=6;target.Y=1;
        Test(!hook.General.NextHookRight,"General starts with left hook");
        Test(hook.Strike(hook.General,target,VillageSkill.LeftHook).Success&&hook.General.NextHookRight,
            "General alternates hook hands");

        var frenzy=new VillageCombat(2);
        for(int i=0;i<2;i++){frenzy.BeginGuards();frenzy.FinishGuards();}
        frenzy.BeginGuards();
        var commander=frenzy.Find("commander");
        int commanderMP=commander.MP;
        commander.MP=809;
        Test(!frenzy.Frenzy()&&commander.MP==809&&frenzy.OrderReady==1,"frenzy requires enough mana");
        commander.MP=commanderMP;
        Test(frenzy.Round==3&&frenzy.Frenzy(),"frenzy available by round 3");
        Test(commander.MP==commanderMP-810,"frenzy consumes 15% of maximum mana");
        Test(frenzy.Find("guard-1").Level==55&&frenzy.OrderReady==8,"frenzy boosts level and cooldown");

        var escape=new VillageCombat(2);
        var hero=escape.Find("tint");hero.X=13;hero.Y=1;
        var move=escape.Move(hero,13,0);
        Test(move.Success&&hero.Escaped&&escape.Result.StartsWith("VICTORY"),"one escaped hero wins");

        var clear=new VillageCombat(2);
        foreach(var u in clear.Units)if(u.Enemy)u.HP=0;
        Test(clear.CheckResult()&&clear.Result.StartsWith("VICTORY"),"defeat all enemies wins");

        var lose=new VillageCombat(2);
        foreach(var u in lose.Units)if(!u.Enemy)u.HP=0;
        Test(lose.CheckResult()&&lose.Result.StartsWith("DEFEAT"),"all heroes dead loses");

        Console.WriteLine("Village rules checks passed: "+checks);
    }
}
