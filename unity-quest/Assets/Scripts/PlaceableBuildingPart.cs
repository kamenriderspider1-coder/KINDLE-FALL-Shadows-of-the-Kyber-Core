using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public sealed class PlaceableBuildingPart : MonoBehaviour
{
    public string catalogItemId;
    public BuildMaterial material;
    public float durability;
    public bool indestructible;
    public Vector3 dimensions = Vector3.one;
    public bool IsInstalled { get; private set; }

    public void Configure(BuildItem item, BuildMaterialSpec spec, Vector3 size)
    {
        catalogItemId=item.id; material=spec.material; durability=spec.durability;
        indestructible=spec.indestructible; dimensions=size;
        transform.localScale=size;
        var col=GetComponent<BoxCollider>(); col.size=Vector3.one;
    }

    public bool TryInstall(Vector3 position, Quaternion rotation, LayerMask obstructionMask)
    {
        var half=Vector3.Scale(dimensions, transform.lossyScale)*0.48f;
        Collider[] hits=Physics.OverlapBox(position, half, rotation, obstructionMask, QueryTriggerInteraction.Ignore);
        foreach(var hit in hits) if(hit.transform!=transform && !hit.isTrigger) return false;
        transform.SetPositionAndRotation(position,rotation);
        IsInstalled=true;
        return true;
    }

    public void ApplyDamage(float amount)
    {
        if(indestructible || amount<=0) return;
        durability=Mathf.Max(0,durability-amount);
        if(durability<=0) Destroy(gameObject);
    }
}
