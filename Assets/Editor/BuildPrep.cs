using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class BuildPrep
{
    // Unity Build Automation: Pre-Export Method = BuildPrep.PreExport
    public static void PreExport()
    {
        Directory.CreateDirectory("Assets/Resources");
        AssetDatabase.CreateAsset(new Material(Shader.Find("Standard")), "Assets/Resources/Lit.mat");
        AssetDatabase.CreateAsset(new Material(Shader.Find("Unlit/Color")), "Assets/Resources/Glow.mat");
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
        EditorSceneManager.SaveScene(scene, "Assets/Main.unity");
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene("Assets/Main.unity", true) };
        PlayerSettings.productName = "The Deep Pool";
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.deeppool.game");
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        AssetDatabase.SaveAssets();
    }
}
