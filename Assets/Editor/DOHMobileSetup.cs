#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using DynastyOfHeroes.Mobile;

public static class DOHMobileSetup {
    const string MainScene="Assets/Scenes/DOHMobileTest.unity";

    [MenuItem("Dynasty of Heroes/Mobile Test/Create or Open Scene")]
    public static void CreateScene(){
        Directory.CreateDirectory("Assets/Scenes");
        if(File.Exists(MainScene))EditorSceneManager.OpenScene(MainScene);
        else{
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            var game=new GameObject("DOH Mobile Game");
            game.AddComponent<DOHMobileShell>();
            EditorSceneManager.SaveScene(scene,MainScene);
        }
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(MainScene,true)};
        Debug.Log("DOH native Unity test scene ready. Press Play, then VILLAGE ESCAPE - TEST.");
    }

    [MenuItem("Dynasty of Heroes/Mobile Test/Build Android Test APK")]
    public static void BuildAndroid(){
        if(!File.Exists(MainScene))CreateScene();
        if(!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android,BuildTarget.Android)){
            EditorUtility.DisplayDialog("Android Support Missing",
                "Install Android Build Support, SDK/NDK and OpenJDK for this Unity Editor using Unity Hub.","OK");
            return;
        }
        if(EditorUserBuildSettings.activeBuildTarget!=BuildTarget.Android){
            EditorUtility.DisplayDialog("Switch Build Target",
                "In File > Build Profiles, select Android and Switch Platform. Then run this command again.","OK");
            return;
        }
        PlayerSettings.productName="Dynasty of Heroes - Village Test";
        PlayerSettings.companyName="Factory of Future";
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android,"com.factoryoffuture.doh.villagetest");
        Directory.CreateDirectory("Builds/Android");
        BuildReport report=BuildPipeline.BuildPlayer(new[]{MainScene},
            "Builds/Android/DOH_VillageTest.apk",BuildTarget.Android,BuildOptions.None);
        Debug.Log("DOH Android build: "+report.summary.result+" - "+report.summary.totalErrors+" error(s)");
    }
}
#endif