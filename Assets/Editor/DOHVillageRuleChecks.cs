#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEngine;
using DynastyOfHeroes.Mobile;

public static class DOHVillageRuleChecks {
    static void Assert(bool condition,string message){if(!condition)throw new Exception("DOH TEST FAIL: "+message);}

    [MenuItem("Dynasty of Heroes/Mobile Test/Run Village Combat Checks")]
    public static void Run(){
        var g=new VillageCombat(1776);
        Assert(g.Units.Count==9,"exactly 3 heroes and 6 guards");
        Assert(g.General.Level==54 && g.General.MaxHP==4860,"General Legend level and HP");
        Assert(g.Find("tint").Level==42 && g.Find("pyae").Level==34,"brothers ranks");
        Assert(g.Commander.Level==60 && g.Commander.MaxHP==5400,"Commander level and HP");
        Assert(g.OnBoard(6,-4)&&!g.OnBoard(5,-4),"hut stair negative rows");
        Assert(g.IsWell(9,5)&&!g.Free(9,5),"well blocks movement");
        Assert(g.IsWet(5,9)&&g.IsWet(9,4),"puddles exist");
        Assert(g.Path(g.General,9,5,3).Count==0,"cannot step into the well");

        var bash=new VillageCombat(2);
        var tint=bash.Find("tint");var target=bash.Find("guard-1");
        tint.X=8;tint.Y=7;target.X=9;target.Y=7;
        var outcome=bash.Strike(tint,target,VillageSkill.ShoulderBash);
        Assert(outcome.Success && target.DazeTurns==2,"Shoulder Bash dazes for two turns");
        Assert(target.X==10&&target.Y==7,"Bash pushes one empty tile");

        var frenzy=new VillageCombat(2);
        for(int i=0;i<2;i++){frenzy.BeginGuards();frenzy.FinishGuards();}
        Assert(frenzy.Round==3,"third round reached");
        frenzy.BeginGuards();
        Assert(frenzy.Frenzy() && frenzy.Find("guard-1").Level==55,"Frenzy adds 10 guard levels");
        Assert(frenzy.OrderReady==8,"Frenzy five-turn cooldown");

        var escape=new VillageCombat(2);
        var hero=escape.Find("tint");hero.X=13;hero.Y=1;
        var exit=escape.Move(hero,13,0);
        Assert(exit.Success && hero.Escaped && escape.Result.StartsWith("VICTORY"),"one hero reaching gate wins");

        var clean=new VillageCombat(2);
        foreach(var fighter in clean.Units)if(fighter.Enemy)fighter.HP=0;
        Assert(clean.CheckResult()&&clean.Result.StartsWith("VICTORY"),"defeat all guards wins");

        var lose=new VillageCombat(2);
        foreach(var fighter in lose.Units)if(!fighter.Enemy)fighter.HP=0;
        Assert(lose.CheckResult()&&lose.Result.StartsWith("DEFEAT"),"all heroes defeated loses");

        Debug.Log("DOH Village Combat Checks PASSED: roster, ranks, map, puddles, bash, frenzy, escape and win/loss.");
    }
}
#endif