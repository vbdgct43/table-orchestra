using System.IO;
using ByteDance.PICO.XR;
using TableOrchestra;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEditor.XR.Management;
using UnityEditor.XR.Management.Metadata;
using UnityEngine;
using UnityEngine.XR.Management;

/// <summary>Creates the scene, sets PICO build settings and builds the APK.</summary>
public static class BuildApk
{
    private const string ScenePath = "Assets/Scenes/Main.unity";
    private const string SettingsKey = "ByteDance.PICO.XR.Settings";

    [MenuItem("Table Orchestra/Build APK")]
    public static void Build()
    {
        Directory.CreateDirectory("Assets/Scenes");
        Directory.CreateDirectory("Assets/XR");
        var glow = new Material(Shader.Find("Sprites/Default"));
        AssetDatabase.CreateAsset(glow, "Assets/Scenes/Glow.mat");
        CreateScene(glow);
        ConfigurePlayer();
        ConfigureXr();

        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { ScenePath },
            locationPathName = "Build/TableOrchestra.apk",
            target = BuildTarget.Android
        });
        if (report.summary.result != BuildResult.Succeeded)
            throw new BuildFailedException("APK build failed: " + report.summary.result);
    }

    private static void CreateScene(Material glow)
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var eye = new GameObject("Head") { tag = "MainCamera" };
        var camera = eye.AddComponent<Camera>();
        camera.nearClipPlane = 0.05f;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = Color.clear;
        eye.AddComponent<AudioListener>();
        eye.AddComponent<HeadPose>();
        eye.AddComponent<PXR_Manager>();

        var app = new GameObject("Table Orchestra").AddComponent<Bootstrap>();
        var wiring = new SerializedObject(app);
        wiring.FindProperty("headCamera").objectReferenceValue = camera;
        wiring.FindProperty("glow").objectReferenceValue = glow;
        wiring.ApplyModifiedPropertiesWithoutUndo();
        EditorSceneManager.SaveScene(scene, ScenePath);
    }

    private static void ConfigurePlayer()
    {
        PlayerSettings.companyName = "vbdgct43";
        PlayerSettings.productName = "Table Orchestra";
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.vbdgct43.tableorchestra");
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel29;
        // PICO's runtime needs the classic Activity entry point; Unity 6 defaults to GameActivity.
        PlayerSettings.Android.applicationEntry = AndroidApplicationEntry.Activity;
    }

    private static void ConfigureXr()
    {
        if (!EditorBuildSettings.TryGetConfigObject(XRGeneralSettings.k_SettingsKey, out XRGeneralSettingsPerBuildTarget all))
        {
            all = ScriptableObject.CreateInstance<XRGeneralSettingsPerBuildTarget>();
            AssetDatabase.CreateAsset(all, "Assets/XR/XRGeneralSettings.asset");
            EditorBuildSettings.AddConfigObject(XRGeneralSettings.k_SettingsKey, all, true);
        }
        if (!all.HasSettingsForBuildTarget(BuildTargetGroup.Android))
            all.CreateDefaultSettingsForBuildTarget(BuildTargetGroup.Android);
        if (!all.HasManagerSettingsForBuildTarget(BuildTargetGroup.Android))
            all.CreateDefaultManagerSettingsForBuildTarget(BuildTargetGroup.Android);
        var manager = all.ManagerSettingsForBuildTarget(BuildTargetGroup.Android);
        if (!XRPackageMetadataStore.AssignLoader(manager, typeof(PXR_Loader).FullName, BuildTargetGroup.Android))
            throw new BuildFailedException("Could not assign the PICO XR loader.");

        // The SDK's manifest step needs its settings asset, or the app is built as a flat 2D window.
        if (!EditorBuildSettings.TryGetConfigObject(SettingsKey, out PXR_Settings settings))
        {
            settings = ScriptableObject.CreateInstance<PXR_Settings>();
            AssetDatabase.CreateAsset(settings, "Assets/XR/PXR_Settings.asset");
            EditorBuildSettings.AddConfigObject(SettingsKey, settings, true);
        }

        var pico = PXR_ProjectSetting.GetProjectConfig();
        pico.handTracking = true;
        pico.videoSeeThrough = true;
        EditorUtility.SetDirty(pico);
        AssetDatabase.SaveAssets();
    }
}
