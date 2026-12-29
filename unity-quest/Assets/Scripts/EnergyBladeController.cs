using UnityEngine;

/// <summary>Runtime energy blade prototype attached to the player's left controller.</summary>
public sealed class EnergyBladeController : MonoBehaviour
{
    public Transform hand;
    public bool startsIgnited = false;
    public float bladeLength = 0.92f;
    public float bladeRadius = 0.025f;
    public Color bladeColor = new Color(0.15f, 0.75f, 1f, 1f);
    GameObject hilt;
    GameObject blade;
    bool ignited;

    void Start()
    {
        if (hand == null) hand = transform;
        hilt = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        hilt.name = "Kyber Hilt";
        hilt.transform.SetParent(hand, false);
        hilt.transform.localPosition = new Vector3(0f, -0.045f, 0.11f);
        hilt.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        hilt.transform.localScale = new Vector3(0.045f, 0.15f, 0.045f);
        var hiltRenderer = hilt.GetComponent<Renderer>();
        hiltRenderer.material = new Material(Shader.Find("Standard"));
        hiltRenderer.material.color = new Color(0.18f, 0.2f, 0.23f);
        blade = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        blade.name = "Energy Blade";
        blade.transform.SetParent(hand, false);
        blade.transform.localPosition = new Vector3(0f, 0f, 0.62f);
        blade.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        blade.transform.localScale = new Vector3(bladeRadius, bladeLength * 0.5f, bladeRadius);
        var renderer = blade.GetComponent<Renderer>();
        renderer.material = new Material(Shader.Find("Standard"));
        renderer.material.color = bladeColor;
        renderer.material.EnableKeyword("_EMISSION");
        renderer.material.SetColor("_EmissionColor", bladeColor * 2.2f);
        var collider = blade.GetComponent<CapsuleCollider>();
        if (collider != null) collider.isTrigger = true;
        SetIgnited(startsIgnited);
    }

    public void Toggle() => SetIgnited(!ignited);
    public void Ignite() => SetIgnited(true);
    public void Extinguish() => SetIgnited(false);

    public void SetIgnited(bool value)
    {
        ignited = value;
        if (blade != null) blade.SetActive(ignited);
    }
}
