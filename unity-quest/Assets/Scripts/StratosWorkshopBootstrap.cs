using UnityEngine;
using UnityEngine.UI;

/// <summary>Minimal procedural workshop scene so the Unity project has a real boot scene.</summary>
public sealed class StratosWorkshopBootstrap : MonoBehaviour
{
    void Start()
    {
        if (FindObjectOfType<DeviceGraphicsProfiles>() == null)
            new GameObject("Headset Graphics Profiles").AddComponent<DeviceGraphicsProfiles>();

        // Stratos runs a continuous local day/night cycle.
        if (FindObjectOfType<StratosDayNightCycle>() == null)
            new GameObject("Stratos Day Night Cycle").AddComponent<StratosDayNightCycle>();

        // Native XR camera/controller runtime. The Android OpenXR loader is
        // assigned by the Editor setup script in Assets/Editor.
        if (FindObjectOfType<QuestXRRuntime>() == null)
            new GameObject("Quest XR Runtime").AddComponent<QuestXRRuntime>();

        // First playable combat controls: left-hand energy blade, right-hand Force pulse.
        var xrRuntime = FindObjectOfType<QuestXRRuntime>();
        if (xrRuntime != null)
        {
            var saber = xrRuntime.leftController.gameObject.GetComponent<EnergyBladeController>();
            if (saber == null) saber = xrRuntime.leftController.gameObject.AddComponent<EnergyBladeController>();
            saber.hand = xrRuntime.leftController;
            xrRuntime.onSaberToggle.AddListener(saber.Toggle);

            var force = xrRuntime.rightController.gameObject.GetComponent<ForcePulseAbility>();
            if (force == null) force = xrRuntime.rightController.gameObject.AddComponent<ForcePulseAbility>();
            force.aimOrigin = xrRuntime.rightController;
            xrRuntime.onForce.AddListener(force.TriggerForce);
        }

        RenderSettings.ambientLight = new Color(0.28f,0.34f,0.42f);
        RenderSettings.ambientIntensity = 0.8f;
        CreateBox("Workshop Floor",new Vector3(0,-0.12f,0),new Vector3(12,0.2f,12),new Color(0.12f,0.16f,0.2f));
        CreateBox("Fabrication Workbench",new Vector3(0,0.85f,1.5f),new Vector3(2.8f,0.18f,1.2f),new Color(0.12f,0.22f,0.3f));
        CreateBox("Workbench Base",new Vector3(0,0.4f,1.5f),new Vector3(2.4f,0.8f,0.9f),new Color(0.08f,0.1f,0.14f));
        CreateBox("Holographic Tablet Shelf",new Vector3(0,1.55f,2.0f),new Vector3(1.5f,0.08f,0.3f),new Color(0.12f,0.45f,0.58f));
        var surface=new GameObject("Manufacturing Surface").transform;
        surface.position=new Vector3(0,0.97f,1.5f);
        var finished=new GameObject("Finished Item Anchor").transform;
        finished.position=new Vector3(0,1.12f,1.5f);
        var catalog=ScriptableObject.CreateInstance<FabricationCatalog>();
        catalog.EnsureGenerated();
        var bench=new GameObject("Fabrication Workbench System").AddComponent<FabricationWorkbench>();
        bench.catalog=catalog; bench.manufacturingSurface=surface; bench.finishedItemAnchor=finished;
        var tablet=new GameObject("Fabrication Tablet Runtime UI").AddComponent<FabricationTabletUI>();
        tablet.workbench=bench;

        var canvasGo=new GameObject("Tablet Canvas",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
        var canvas=canvasGo.GetComponent<Canvas>(); canvas.renderMode=RenderMode.WorldSpace;
        canvasGo.transform.position=new Vector3(0,1.8f,2.0f);
        canvasGo.transform.localScale=Vector3.one*0.002f;
        var panel=new GameObject("Catalog Panel",typeof(RectTransform),typeof(UnityEngine.UI.Image));
        panel.transform.SetParent(canvasGo.transform,false);
        var panelRect=panel.GetComponent<RectTransform>(); panelRect.sizeDelta=new Vector2(900,520);
        var viewportGo=new GameObject("Catalog Viewport",typeof(RectTransform),typeof(UnityEngine.UI.Image),typeof(UnityEngine.UI.RectMask2D));
        viewportGo.transform.SetParent(panel.transform,false);
        var viewportRect=viewportGo.GetComponent<RectTransform>();
        viewportRect.anchorMin=new Vector2(0.02f,0.02f); viewportRect.anchorMax=new Vector2(0.98f,0.88f);
        viewportRect.offsetMin=Vector2.zero; viewportRect.offsetMax=Vector2.zero;
        viewportGo.GetComponent<UnityEngine.UI.Image>().color=new Color(0.02f,0.05f,0.08f,0.7f);
        var listGo=new GameObject("Catalog Content",typeof(RectTransform),typeof(UnityEngine.UI.VerticalLayoutGroup),typeof(UnityEngine.UI.ContentSizeFitter));
        listGo.transform.SetParent(viewportGo.transform,false);
        var listRect=listGo.GetComponent<RectTransform>();
        listRect.anchorMin=new Vector2(0,1); listRect.anchorMax=new Vector2(1,1); listRect.pivot=new Vector2(0.5f,1);
        listRect.anchoredPosition=Vector2.zero; listRect.sizeDelta=Vector2.zero;
        var layout=listGo.GetComponent<UnityEngine.UI.VerticalLayoutGroup>();
        layout.spacing=6; layout.childControlWidth=true; layout.childControlHeight=true;
        layout.childForceExpandWidth=true; layout.childForceExpandHeight=false;
        var fitter=listGo.GetComponent<UnityEngine.UI.ContentSizeFitter>();
        fitter.horizontalFit=UnityEngine.UI.ContentSizeFitter.FitMode.Unconstrained;
        fitter.verticalFit=UnityEngine.UI.ContentSizeFitter.FitMode.PreferredSize;
        var scroll=panel.AddComponent<UnityEngine.UI.ScrollRect>();
        scroll.viewport=viewportRect; scroll.content=listRect; scroll.horizontal=false; scroll.vertical=true;
        tablet.content=listRect;
        var title=CreateText("KINDLE FALL: SHADOWS OF THE KYBER CORE",canvasGo.transform,new Vector2(0,230),new Vector2(850,60),27);
        title.alignment=TextAnchor.MiddleCenter;
        title.fontStyle=FontStyle.Bold;
        title.color=new Color(0.35f,0.9f,1f,1f);
        var subtitle=CreateText("STRATOS // ADVANCED HOME FABRICATION",canvasGo.transform,new Vector2(0,185),new Vector2(850,34),16);
        subtitle.alignment=TextAnchor.MiddleCenter;
        subtitle.color=new Color(0.65f,0.82f,0.92f,1f);
    }

    static GameObject CreateBox(string name,Vector3 pos,Vector3 scale,Color color)
    {
        var go=GameObject.CreatePrimitive(PrimitiveType.Cube); go.name=name; go.transform.position=pos; go.transform.localScale=scale;
        var r=go.GetComponent<Renderer>(); r.material=new Material(Shader.Find("Standard")); r.material.color=color; return go;
    }

    static UnityEngine.UI.Text CreateText(string value,Transform parent,Vector2 pos,Vector2 size,int fontSize)
    {
        var go=new GameObject(value,typeof(RectTransform),typeof(UnityEngine.UI.Text)); go.transform.SetParent(parent,false);
        var rt=go.GetComponent<RectTransform>(); rt.anchoredPosition=pos; rt.sizeDelta=size;
        var text=go.GetComponent<UnityEngine.UI.Text>(); text.text=value; text.font=Resources.GetBuiltinResource<Font>("Arial.ttf"); text.fontSize=fontSize; return text;
    }
}
