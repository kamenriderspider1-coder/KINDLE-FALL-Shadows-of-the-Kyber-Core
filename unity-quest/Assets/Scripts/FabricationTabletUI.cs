using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Runtime world-space catalog tablet. Attach to the tablet display and wire a workbench.</summary>
public sealed class FabricationTabletUI : MonoBehaviour
{
    public FabricationWorkbench workbench;
    public RectTransform content;
    public Text details;
    public Text progressLabel;
    public Dropdown categoryFilter;
    readonly List<Button> generatedButtons=new List<Button>();

    void Start()
    {
        if(categoryFilter!=null) {
            categoryFilter.ClearOptions();
            categoryFilter.AddOptions(new List<string>(System.Enum.GetNames(typeof(BuildCategory))));
            categoryFilter.onValueChanged.AddListener(_=>RefreshCatalog());
        }
        if(workbench!=null) workbench.onProgress.AddListener(p=>{if(progressLabel!=null) progressLabel.text=p>=1f?"FABRICATION COMPLETE":$"FABRICATING {Mathf.RoundToInt(p*100)}%";});
        RefreshCatalog();
    }

    public void RefreshCatalog()
    {
        foreach(var b in generatedButtons) if(b!=null) Destroy(b.gameObject);
        generatedButtons.Clear();
        if(workbench==null || workbench.catalog==null || content==null) return;
        int filter=categoryFilter!=null?categoryFilter.value:-1;
        foreach(var item in workbench.catalog.Items)
        {
            if(filter>=0 && (int)item.category!=filter) continue;
            var go=new GameObject(item.displayName,typeof(RectTransform),typeof(Button),typeof(Image));
            go.transform.SetParent(content,false);
            var buttonRect=go.GetComponent<RectTransform>();
            buttonRect.sizeDelta=new Vector2(800,56);
            var collider=go.AddComponent<BoxCollider>();
            collider.size=new Vector3(800,56,12);
            var label=new GameObject("Label",typeof(RectTransform),typeof(Text));
            label.transform.SetParent(go.transform,false);
            var text=label.GetComponent<Text>(); text.text=item.displayName; text.color=Color.white; text.font=Resources.GetBuiltinResource<Font>("Arial.ttf"); text.alignment=TextAnchor.MiddleCenter;
            var rt=label.GetComponent<RectTransform>(); rt.anchorMin=Vector2.zero; rt.anchorMax=Vector2.one; rt.offsetMin=Vector2.zero; rt.offsetMax=Vector2.zero;
            string capturedId=item.id;
            var button=go.GetComponent<Button>();
            button.onClick.AddListener(()=>Select(capturedId));
            var worldInteractable=go.AddComponent<QuestWorldInteractable>();
            worldInteractable.onInteract.AddListener(()=>button.onClick.Invoke());
            generatedButtons.Add(button);
        }
    }

    public void Select(string id)
    {
        if(workbench==null || !workbench.SelectItem(id)) return;
        var item=workbench.SelectedItem;
        if(details!=null) details.text=$"{item.displayName}\n{item.description}\nSize: {item.dimensions}";
    }
    public void SetMaterial(int index) { if(index>=0 && index<=5 && workbench!=null) workbench.selectedMaterial=(BuildMaterial)index; }
    public void Manufacture() { if(workbench!=null) workbench.BeginFabrication(); }
}
