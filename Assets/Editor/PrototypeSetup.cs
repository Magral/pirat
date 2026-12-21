#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class PrototypeSetup
{
    public const string ScenePath = "Assets/Scenes/ShipPrototype.unity";

    static PrototypeSetup()
    {
        EditorApplication.delayCall += EnsureSceneAndBuildSettings;
    }

    [MenuItem("Black Map/Create Prototype Scene")]
    public static void CreatePrototypeScene()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var root = new GameObject("Black Map Prototype");
        root.AddComponent<ShipPrototypeBootstrap>();
        if (!AssetDatabase.IsValidFolder("Assets/Scenes")) AssetDatabase.CreateFolder("Assets", "Scenes");
        EditorSceneManager.SaveScene(scene, ScenePath);
        AddSceneToBuildSettings();
        Selection.activeGameObject = root;
        EditorGUIUtility.PingObject(root);
        Debug.Log("Prototype scene created. Press Play to generate the sea and ship.");
    }

    public static void EnsureSceneAndBuildSettings()
    {
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) == null)
            CreatePrototypeScene();
        else
            AddSceneToBuildSettings();
    }

    private static void AddSceneToBuildSettings()
    {
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
    }
}

/// <summary>Creates/registers the generated scene and applies Android ARM64 release settings before cloud builds.</summary>
public sealed class PrepareAndroidBuild : IPreprocessBuildWithReport
{
    public int callbackOrder => -1000;

    public void OnPreprocessBuild(BuildReport report)
    {
        PrototypeSetup.EnsureSceneAndBuildSettings();
        if (report.summary.platform != BuildTarget.Android) return;

        PlayerSettings.productName = "Чёрная карта";
        PlayerSettings.companyName = "Magral";
        PlayerSettings.bundleVersion = "0.1.0";
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.magral.blackmap");
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
    }
}
#endif
