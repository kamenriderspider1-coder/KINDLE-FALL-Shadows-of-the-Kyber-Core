using System.Collections;
using UnityEngine;
using UnityEngine.Events;

/// <summary>Physical workbench manufacturing loop. Connect UI buttons to SelectItem, BeginFabrication and pickup.</summary>
public sealed class FabricationWorkbench : MonoBehaviour
{
    public FabricationCatalog catalog;
    public Transform manufacturingSurface;
    public Transform finishedItemAnchor;
    public Light[] workbenchLights;
    public UnityEvent<float> onProgress = new UnityEvent<float>();
    public UnityEvent<BuildItem> onItemSelected = new UnityEvent<BuildItem>();
    public UnityEvent<GameObject> onManufacturingComplete = new UnityEvent<GameObject>();
    public BuildMaterial selectedMaterial = BuildMaterial.Basic;
    public Vector3 selectedDimensions = Vector3.one;
    public BuildItem SelectedItem { get; private set; }
    public GameObject FinishedItem { get; private set; }
    bool manufacturing;

    void Awake()
    {
        if(catalog!=null) catalog.EnsureGenerated();
    }

    public bool SelectItem(string id)
    {
        if(catalog==null || manufacturing) return false;
        foreach(var item in catalog.Items) if(item.id==id) { SelectedItem=item; selectedDimensions=item.dimensions; onItemSelected.Invoke(item); return true; }
        return false;
    }

    public void BeginFabrication()
    {
        if(!manufacturing && SelectedItem!=null && manufacturingSurface!=null) StartCoroutine(ManufactureRoutine());
    }

    IEnumerator ManufactureRoutine()
    {
        manufacturing=true;
        if(FinishedItem!=null) Destroy(FinishedItem);
        SetLights(true);
        GameObject ghost=GameObject.CreatePrimitive(PrimitiveType.Cube);
        ghost.name="FabricationInProgress";
        ghost.transform.SetParent(manufacturingSurface,false);
        ghost.transform.localPosition=Vector3.up*0.05f;
        ghost.transform.localScale=Vector3.zero;
        var renderer=ghost.GetComponent<Renderer>();
        var mat=new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
        mat.color=new Color(0.12f,0.72f,0.92f,0.8f);
        renderer.material=mat;
        const float duration=7f;
        for(float t=0;t<duration;t+=Time.deltaTime) {
            float p=Mathf.Clamp01(t/duration);
            ghost.transform.localScale=Vector3.Lerp(Vector3.zero,selectedDimensions,p);
            onProgress.Invoke(p);
            yield return null;
        }
        ghost.transform.localScale=selectedDimensions;
        ghost.name=SelectedItem.displayName;
        ghost.transform.SetParent(finishedItemAnchor!=null?finishedItemAnchor:manufacturingSurface,true);
        var part=ghost.AddComponent<PlaceableBuildingPart>();
        part.Configure(SelectedItem,FabricationCatalog.GetMaterial(selectedMaterial),selectedDimensions);
        var body=ghost.AddComponent<Rigidbody>();
        body.isKinematic=true;
        body.useGravity=false;
        FinishedItem=ghost;
        SetLights(false);
        manufacturing=false;
        onProgress.Invoke(1f);
        onManufacturingComplete.Invoke(FinishedItem);
    }

    public GameObject PickUpFinishedItem(Transform attachPoint)
    {
        if(FinishedItem==null || attachPoint==null) return null;
        FinishedItem.transform.SetParent(attachPoint,true);
        var rb=FinishedItem.GetComponent<Rigidbody>();
        if(rb==null) rb=FinishedItem.AddComponent<Rigidbody>();
        rb.isKinematic=true;
        return FinishedItem;
    }

    void SetLights(bool enabledState)
    {
        if(workbenchLights==null) return;
        foreach(var light in workbenchLights) if(light!=null) light.enabled=enabledState;
    }
}
