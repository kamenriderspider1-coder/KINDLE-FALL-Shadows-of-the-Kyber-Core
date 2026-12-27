#if UNITY_EDITOR
using System.Linq;
using UnityEditor;
using UnityEditor.XR.Management;
using UnityEditor.XR.Management.Metadata;
using UnityEngine;
using UnityEngine.XR.Management;
using UnityEngine.XR.OpenXR;
using UnityEngine.XR.OpenXR.Features;

/// <summary>Idempotent editor setup for Android OpenXR loader initialization.</summary>
[InitializeOnLoad]
public static class ConfigureQuestOpenXR
{
    const string LoaderType = "UnityEngine.XR.OpenXR.OpenXRLoader";
    static ConfigureQuestOpenXR()
    {
        EditorApplication.delayCall += () =>
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            ConfigureAndroid(false);
        };
    }

    [MenuItem("KINDLE FALL/Configure Quest OpenXR (Android)")]
    public static void ConfigureFromMenu() { ConfigureAndroid(true); }

    public static void ConfigureAndroid(bool showDialog)
    {
        if (!EditorBuildSettings.TryGetConfigObject(XRGeneralSettings.k_SettingsKey, out XRGeneralSettingsPerBuildTarget perTarget) || perTarget == null)
        {
            perTarget = ScriptableObject.CreateInstance<XRGeneralSettingsPerBuildTarget>();
            AssetDatabase.CreateAsset(perTarget, AssetDatabase.GenerateUniqueAssetPath("Assets/XRGeneralSettingsPerBuildTarget.asset"));
            EditorBuildSettings.AddConfigObject(XRGeneralSettings.k_SettingsKey, perTarget, true);
        }

        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android &&
            !EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android))
        {
            Debug.LogError("KINDLE FALL: Android Build Support is not installed. Add Android Build Support, SDK/NDK and OpenJDK in Unity Hub.");
            return;
        }

        XRGeneralSettings general = perTarget.SettingsForBuildTarget(BuildTargetGroup.Android);
        if (general == null)
        {
            perTarget.CreateDefaultSettingsForBuildTarget(BuildTargetGroup.Android);
            perTarget.CreateDefaultManagerSettingsForBuildTarget(BuildTargetGroup.Android);
            general = perTarget.SettingsForBuildTarget(BuildTargetGroup.Android);
        }
        if (general == null || general.Manager == null)
        {
            Debug.LogError("KINDLE FALL: Could not create Android XR Manager settings. Open Project Settings > XR Plug-in Management and configure Android manually.");
            return;
        }

        bool hasOpenXR = general.Manager.activeLoaders.Any(loader => loader is OpenXRLoader);
        if (!hasOpenXR && !XRPackageMetadataStore.AssignLoader(general.Manager, LoaderType, BuildTargetGroup.Android))
        {
            Debug.LogError("KINDLE FALL: OpenXR loader assignment failed. Verify com.unity.xr.openxr is installed.");
            return;
        }
        general.InitManagerOnStart = true;
        OpenXRSettings openXrSettings = OpenXRSettings.ActiveBuildTargetInstance;
        if (openXrSettings != null)
        {
            foreach (OpenXRFeature feature in openXrSettings.GetFeatures())
            {
                string typeName = feature.GetType().Name;
                bool requiredForQuest = typeName.Contains("MetaQuestFeature") ||
                    typeName.Contains("OculusTouchControllerProfile") ||
                    typeName.Contains("MetaQuestTouchPlusControllerProfile") ||
                    typeName.Contains("MetaQuestTouchProControllerProfile") ||
                    typeName.Contains("HandTracking") ||
                    typeName.Contains("HandInteraction");
                if (requiredForQuest)
                {
                    feature.enabled = true;
                    EditorUtility.SetDirty(feature);
                    Debug.Log("KINDLE FALL: Enabled OpenXR feature " + typeName);
                }
            }
            EditorUtility.SetDirty(openXrSettings);
        }
        else Debug.LogWarning("KINDLE FALL: OpenXR Android feature settings are not available yet.");
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel29;
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.kindlefall.shadowskybercore");
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        EditorUtility.SetDirty(general);
        EditorUtility.SetDirty(general.Manager);
        EditorUtility.SetDirty(perTarget);
        AssetDatabase.SaveAssets();
        Debug.Log("KINDLE FALL: Android OpenXR loader assigned and Initialize XR on Startup enabled. Quest feature profiles were enabled when present; verify them in Project Settings > XR Plug-in Management > OpenXR and run Project Validation.");
        if (showDialog)
            EditorUtility.DisplayDialog("Quest OpenXR configured", "Android OpenXR loader is assigned. Now open Project Settings > XR Plug-in Management > OpenXR and enable Meta Quest Support, Hand Tracking Subsystem, Meta Hand Tracking Aim, Oculus Touch Controller Profile and Hand Interaction Profile. Then run XR Project Validation.", "OK");
    }
}
#endif
