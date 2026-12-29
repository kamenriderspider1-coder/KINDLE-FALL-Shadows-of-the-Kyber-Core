using UnityEngine;

/// <summary>
/// Lightweight, headset-friendly day/night cycle for the Stratos home world.
/// One complete in-game day lasts twelve real-world minutes by default.
/// </summary>
public sealed class StratosDayNightCycle : MonoBehaviour
{
    [Min(60f)] public float fullDayDurationSeconds = 720f;
    [Range(0f, 1f)] public float startingTimeOfDay = 0.28f;
    public Light sun;
    public bool useFog = true;

    float timeOfDay;
    Material skyboxInstance;

    void Awake()
    {
        timeOfDay = startingTimeOfDay;
        if (sun == null)
        {
            var sunObject = new GameObject("Stratos Sun");
            sun = sunObject.AddComponent<Light>();
            sun.type = LightType.Directional;
            sunObject.transform.rotation = Quaternion.Euler(35f, -35f, 0f);
        }
        sun.shadows = LightShadows.Hard;
        if (RenderSettings.skybox != null)
            skyboxInstance = RenderSettings.skybox;
        ApplyLighting();
    }

    void Update()
    {
        timeOfDay = Mathf.Repeat(timeOfDay + Time.deltaTime / Mathf.Max(60f, fullDayDurationSeconds), 1f);
        ApplyLighting();
    }

    public void SetTimeOfDay(float normalizedTime)
    {
        timeOfDay = Mathf.Repeat(normalizedTime, 1f);
        ApplyLighting();
    }

    public float GetTimeOfDay() => timeOfDay;

    void ApplyLighting()
    {
        // Noon is 0.5; sunrise/sunset are around 0.25/0.75.
        float angle = timeOfDay * 360f - 90f;
        if (sun != null)
        {
            sun.transform.rotation = Quaternion.Euler(angle, -35f, 0f);
            float daylight = Mathf.Clamp01(Mathf.Sin(timeOfDay * Mathf.PI * 2f) * 0.5f + 0.18f);
            sun.intensity = Mathf.Lerp(0.04f, 1.05f, daylight);
            sun.color = Color.Lerp(new Color(1f, 0.42f, 0.22f), new Color(1f, 0.94f, 0.82f), daylight);
        }

        float daylightFactor = Mathf.Clamp01(Mathf.Sin(timeOfDay * Mathf.PI * 2f) * 0.5f + 0.18f);
        RenderSettings.ambientLight = Color.Lerp(
            new Color(0.025f, 0.035f, 0.09f),
            new Color(0.42f, 0.48f, 0.56f),
            daylightFactor);
        RenderSettings.ambientIntensity = Mathf.Lerp(0.25f, 0.9f, daylightFactor);

        if (useFog)
        {
            RenderSettings.fog = true;
            RenderSettings.fogColor = Color.Lerp(
                new Color(0.018f, 0.028f, 0.075f),
                new Color(0.42f, 0.52f, 0.62f),
                daylightFactor);
            RenderSettings.fogMode = FogMode.Exponential;
            RenderSettings.fogDensity = Mathf.Lerp(0.006f, 0.002f, daylightFactor);
        }

        if (skyboxInstance != null && skyboxInstance.HasProperty("_Tint"))
            skyboxInstance.SetColor("_Tint", Color.Lerp(new Color(0.22f, 0.27f, 0.48f), Color.white, daylightFactor));
    }
}
