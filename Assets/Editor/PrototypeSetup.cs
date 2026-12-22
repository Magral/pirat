#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

[InitializeOnLoad]
public static class PrototypeSetup
{
    public const string ScenePath = "Assets/Scenes/ShipPrototype.unity";

    static PrototypeSetup()
    {
        EditorApplication.delayCall += () =>
        {
            if (!EditorApplication.isPlayingOrWillChangePlaymode && !BuildPipeline.isBuildingPlayer)
                EnsureSceneAndBuildSettings();
        };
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
        ConfigureGraphics();
        if (EditorUserBuildSettings.activeBuildTarget == BuildTarget.Android)
            PrepareAndroidBuild.ConfigureAndroid();
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) == null)
            CreatePrototypeScene();
        else
            AddSceneToBuildSettings();
    }

    private static void ConfigureGraphics()
    {
        const string path = "Assets/MarinePipeline.asset";
        var pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(path);
        if (!pipeline)
        {
            const string rendererPath = "Assets/MarineRenderer.asset";
            var renderer = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(rendererPath);
            if (!renderer)
            {
                renderer = ScriptableObject.CreateInstance<UniversalRendererData>();
                ResourceReloader.ReloadAllNullIn(renderer, "Packages/com.unity.render-pipelines.universal");
                AssetDatabase.CreateAsset(renderer, rendererPath);
            }
            pipeline = UniversalRenderPipelineAsset.Create(renderer);
            AssetDatabase.CreateAsset(pipeline, path);
        }
        GraphicsSettings.defaultRenderPipeline = pipeline;
        QualitySettings.renderPipeline = pipeline;
        const string materialPath = "Assets/Resources/Marine.mat";
        var marine = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
        if (!marine || !marine.shader || marine.shader.name != "Universal Render Pipeline/Lit")
            throw new BuildFailedException("Missing URP Lit material at " + materialPath);
        AssetDatabase.SaveAssets();
    }

    [MenuItem("Black Map/Build Android APK")]
    public static void BuildAndroid()
    {
        EnsureSceneAndBuildSettings();
        PrepareAndroidBuild.ConfigureAndroid();
        EditorUserBuildSettings.buildAppBundle = false;
        System.IO.Directory.CreateDirectory("Builds");
        var report = BuildPipeline.BuildPlayer(new[] { ScenePath }, "Builds/BlackMap.apk",
            BuildTarget.Android, BuildOptions.None);
        if (report.summary.result != BuildResult.Succeeded)
            throw new BuildFailedException(report.summary.result.ToString());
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

        ConfigureAndroid();
    }

    public static void ConfigureAndroid()
    {
        if (PlayerSettings.GetUseDefaultGraphicsAPIs(BuildTarget.Android))
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
        var apis = PlayerSettings.GetGraphicsAPIs(BuildTarget.Android);
        if (apis.Length != 1 || apis[0] != GraphicsDeviceType.OpenGLES3)
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { GraphicsDeviceType.OpenGLES3 });
        PlayerSettings.Android.bundleVersionCode = 2;
        var icon = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/BlackMap.png");
        PlayerSettings.SetIconsForTargetGroup(BuildTargetGroup.Unknown, new[] { icon });
        PlayerSettings.productName = "Чёрная карта";
        PlayerSettings.companyName = "Magral";
        PlayerSettings.bundleVersion = "0.1.1";
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.magral.blackmap");
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
    }
}
#endif
