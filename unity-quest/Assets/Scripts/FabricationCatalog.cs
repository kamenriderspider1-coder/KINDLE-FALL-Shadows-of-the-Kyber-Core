using System;
using System.Collections.Generic;
using UnityEngine;

public enum BuildCategory { Doors, WindowsWalls, Security, AccessScanners, Elevators, HiddenFeatures, HouseholdTech, Furniture, Lighting, Storage }
public enum BuildMaterial { Basic, Reinforced, FuturisticAlloy, UltraDenseComposite, EnergyResistantComposite, EternalCoreComposite }

[Serializable] public class BuildItem
{
    public string id, displayName, description, modelKey;
    public BuildCategory category;
    public Vector3 dimensions;
    public int styleIndex, finishIndex;
}

[Serializable] public class BuildMaterialSpec
{
    public BuildMaterial material;
    public string displayName;
    public string visualDescription;
    public float durability;
    public bool indestructible;
}

[CreateAssetMenu(menuName="Kindle Fall/Fabrication Catalog")]
public sealed class FabricationCatalog : ScriptableObject
{
    public const int MinimumCatalogEntries = 1000;
    static readonly string[] Archetypes = { "Standard", "Sliding", "Automatic", "Concealed", "Panoramic", "Reinforced", "Smart", "Biometric", "Modular", "Compact" };
    static readonly string[] Finishes = { "Titanium", "Ceramic", "Carbon", "Pearl", "Obsidian", "Copper", "Frost", "Cobalt", "Sand", "Aurora" };
    static readonly string[] CategoryNames = { "Doors & Entrances", "Windows & Walls", "Security & Monitoring", "Access & Scanners", "Elevators & Transport", "Secret Rooms & Hidden Features", "Household Technology", "Furniture", "Lighting", "Storage" };
    static readonly BuildMaterialSpec[] Materials = {
        new BuildMaterialSpec{material=BuildMaterial.Basic,displayName="Basic Construction",visualDescription="Matte polymer and standard alloy",durability=100},
        new BuildMaterialSpec{material=BuildMaterial.Reinforced,displayName="Reinforced Construction",visualDescription="Layered structural composite",durability=350},
        new BuildMaterialSpec{material=BuildMaterial.FuturisticAlloy,displayName="Advanced Futuristic Alloy",visualDescription="Brushed iridescent alloy",durability=900},
        new BuildMaterialSpec{material=BuildMaterial.UltraDenseComposite,displayName="Ultra-Dense Composite",visualDescription="Dense ceramic-metal weave",durability=2500},
        new BuildMaterialSpec{material=BuildMaterial.EnergyResistantComposite,displayName="Energy-Resistant Composite",visualDescription="Luminous insulated lattice",durability=10000},
        new BuildMaterialSpec{material=BuildMaterial.EternalCoreComposite,displayName="Eternal Core Composite",visualDescription="Dark crystalline surface with a contained inner glow",durability=float.PositiveInfinity,indestructible=true}
    };

    readonly List<BuildItem> cache = new List<BuildItem>(1000);
    public IReadOnlyList<BuildItem> Items { get { EnsureGenerated(); return cache; } }
    public IReadOnlyList<BuildMaterialSpec> MaterialOptions => Materials;

    public void EnsureGenerated()
    {
        if (cache.Count > 0) return;
        // 10 categories × 10 archetypes × 10 finishes = 1,000 distinct catalog configurations.
        for (int c=0;c<10;c++) for (int a=0;a<10;a++) for (int f=0;f<10;f++)
        {
            string id = $"KF-{c:D2}-{a:D2}-{f:D2}";
            cache.Add(new BuildItem {
                id=id, category=(BuildCategory)c, styleIndex=a, finishIndex=f,
                displayName=$"{Archetypes[a]} {CategoryNames[c]} {Finishes[f]}",
                description=$"{Archetypes[a]} configurable {CategoryNames[c].ToLowerInvariant()} component in {Finishes[f]} finish. Select size and material before fabrication.",
                modelKey=$"{c}/{a}/{f}",
                dimensions=DefaultDimensions((BuildCategory)c)
            });
        }
    }

    public static BuildMaterialSpec GetMaterial(BuildMaterial material)
    {
        foreach (var spec in Materials) if (spec.material==material) return spec;
        return Materials[0];
    }

    static Vector3 DefaultDimensions(BuildCategory category)
    {
        switch(category) {
            case BuildCategory.Doors: return new Vector3(1.0f,2.1f,0.12f);
            case BuildCategory.WindowsWalls: return new Vector3(1.5f,1.2f,0.12f);
            case BuildCategory.Elevators: return new Vector3(2.0f,2.4f,2.0f);
            case BuildCategory.Furniture: return new Vector3(1.2f,0.8f,0.7f);
            default: return new Vector3(0.5f,0.5f,0.25f);
        }
    }
}
