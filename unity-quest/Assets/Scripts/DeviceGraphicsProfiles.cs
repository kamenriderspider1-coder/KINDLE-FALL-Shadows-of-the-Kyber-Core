using UnityEngine;
using UnityEngine.XR;

/// <summary>Independent performance targets for each supported Quest model.</summary>
public sealed class DeviceGraphicsProfiles : MonoBehaviour
{
    public enum Headset { Quest2, QuestPro, Quest3, Quest3S, Unknown }
    [System.Serializable] public struct Profile
    {
        public int targetFps;
        public float renderScale;
        public float lodBias;
        public int pixelLights;
        public int shadowResolution;
        public bool softShadows;
        public int msaa;
        public float viewDistance;
    }

    [Header("Profiles are intentionally independent. Tune after on-device profiling.")]
    public Profile quest2 = new Profile { targetFps=72, renderScale=0.85f, lodBias=0.8f, pixelLights=1, shadowResolution=1024, softShadows=false, msaa=2, viewDistance=90f };
    public Profile questPro = new Profile { targetFps=90, renderScale=1.0f, lodBias=1.15f, pixelLights=2, shadowResolution=1536, softShadows=true, msaa=4, viewDistance=150f };
    public Profile quest3 = new Profile { targetFps=90, renderScale=1.15f, lodBias=1.5f, pixelLights=3, shadowResolution=2048, softShadows=true, msaa=4, viewDistance=220f };
    public Profile quest3S = new Profile { targetFps=90, renderScale=1.0f, lodBias=1.2f, pixelLights=2, shadowResolution=1536, softShadows=true, msaa=4, viewDistance=170f };
    public Headset ActiveHeadset { get; private set; }

    void Awake() { Apply(DetectHeadset()); }

    public Headset DetectHeadset()
    {
        string model = (SystemInfo.deviceModel + " " + SystemInfo.deviceName).ToLowerInvariant();
        if (model.Contains("quest 3s") || model.Contains("quest3s")) return Headset.Quest3S;
        if (model.Contains("quest 3") || model.Contains("quest3")) return Headset.Quest3;
        if (model.Contains("quest pro") || model.Contains("questpro")) return Headset.QuestPro;
        if (model.Contains("quest 2") || model.Contains("quest2")) return Headset.Quest2;
        return Headset.Unknown;
    }

    public void Apply(Headset headset)
    {
        ActiveHeadset = headset;
        Profile p = headset == Headset.Quest2 ? quest2 :
                    headset == Headset.QuestPro ? questPro :
                    headset == Headset.Quest3 ? quest3 :
                    headset == Headset.Quest3S ? quest3S : quest2;
        Application.targetFrameRate = p.targetFps;
        QualitySettings.vSyncCount = 0;
        QualitySettings.lodBias = p.lodBias;
        QualitySettings.pixelLightCount = p.pixelLights;
        QualitySettings.shadowResolution = p.shadowResolution >= 2048 ? ShadowResolution.VeryHigh :
            p.shadowResolution >= 1536 ? ShadowResolution.High : ShadowResolution.Medium;
        QualitySettings.shadows = ShadowQuality.HardOnly;
        QualitySettings.softParticles = headset != Headset.Quest2;
        QualitySettings.antiAliasing = p.msaa;
        QualitySettings.maxQueuedFrames = 2;
        XRSettings.eyeTextureResolutionScale = p.renderScale;
        ScalableBufferManager.ResizeBuffers(p.renderScale, p.renderScale);
        Debug.Log($"KINDLE FALL graphics profile: {headset}, {p.targetFps} FPS target, render scale {p.renderScale}. Unknown devices use Quest 2 safe fallback.");
    }
}
