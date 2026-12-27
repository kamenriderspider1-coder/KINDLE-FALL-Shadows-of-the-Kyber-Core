using UnityEngine;

/// <summary>Ray-based placement preview for a controller or hand ray. Assign the active tracked ray transform.</summary>
public sealed class BuildingPlacementController : MonoBehaviour
{
    public Transform trackedRay;
    public Transform homeRoot;
    public LayerMask surfaceMask;
    public LayerMask obstructionMask;
    public float maxDistance=5f;
    public float gridSize=0.1f;
    public float rotationStep=15f;
    public bool gridSnap=true;
    GameObject heldObject;
    GameObject preview;
    float yaw;

    public void BeginPlacement(GameObject manufacturedObject)
    {
        if(manufacturedObject==null || trackedRay==null) return;
        heldObject=manufacturedObject;
        preview=GameObject.CreatePrimitive(PrimitiveType.Cube);
        preview.name="PlacementPreview";
        preview.transform.localScale=heldObject.transform.localScale;
        var r=preview.GetComponent<Renderer>();
        var m=new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
        m.color=new Color(0.1f,0.9f,0.65f,0.28f); r.material=m;
        var c=preview.GetComponent<Collider>(); if(c!=null) Destroy(c);
        yaw=heldObject.transform.eulerAngles.y;
    }

    void Update()
    {
        if(heldObject==null || preview==null || trackedRay==null) return;
        Ray ray=new Ray(trackedRay.position,trackedRay.forward);
        Vector3 target=ray.origin+ray.direction*2f;
        if(Physics.Raycast(ray,out var hit,maxDistance,surfaceMask)) target=hit.point;
        if(gridSnap) target=new Vector3(Snap(target.x),Snap(target.y),Snap(target.z));
        Quaternion rotation=Quaternion.Euler(0,yaw,0);
        preview.transform.SetPositionAndRotation(target,rotation);
        bool valid=!Physics.CheckBox(target,Vector3.Scale(heldObject.transform.localScale,Vector3.one*0.48f),rotation,obstructionMask,QueryTriggerInteraction.Ignore);
        var renderer=preview.GetComponent<Renderer>(); renderer.material.color=valid?new Color(0.1f,0.9f,0.65f,0.28f):new Color(1f,0.15f,0.12f,0.3f);
    }

    public void RotateLeft() { yaw-=rotationStep; }
    public void RotateRight() { yaw+=rotationStep; }
    public bool ConfirmPlacement()
    {
        if(heldObject==null || preview==null) return false;
        Vector3 pos=preview.transform.position; Quaternion rot=preview.transform.rotation;
        var part=heldObject.GetComponent<PlaceableBuildingPart>();
        bool valid=part==null || part.TryInstall(pos,rot,obstructionMask);
        if(!valid) return false;
        if(part==null) heldObject.transform.SetPositionAndRotation(pos,rot);
        if(homeRoot!=null) heldObject.transform.SetParent(homeRoot,true);
        Destroy(preview); preview=null; heldObject=null;
        return true;
    }
    public void CancelPlacement() { if(preview!=null) Destroy(preview); preview=null; heldObject=null; }
    float Snap(float v) => gridSize<=0? v : Mathf.Round(v/gridSize)*gridSize;
}
