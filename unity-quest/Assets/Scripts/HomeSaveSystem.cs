using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable] public class SavedHomePart
{
    public string catalogItemId;
    public BuildMaterial material;
    public float durability;
    public bool indestructible;
    public Vector3 position, rotationEuler, dimensions;
}

[Serializable] public class HomeSaveData { public List<SavedHomePart> parts=new List<SavedHomePart>(); }

public sealed class HomeSaveSystem : MonoBehaviour
{
    public Transform homeRoot;
    public GameObject genericRestoredPartPrefab;
    string SavePath => Path.Combine(Application.persistentDataPath,"kindle-fall-home.json");

    public void SaveHome()
    {
        var data=new HomeSaveData();
        if(homeRoot!=null) foreach(var part in homeRoot.GetComponentsInChildren<PlaceableBuildingPart>(true))
        {
            data.parts.Add(new SavedHomePart { catalogItemId=part.catalogItemId,material=part.material,durability=part.indestructible ? -1f : part.durability,
                indestructible=part.indestructible,position=part.transform.localPosition,rotationEuler=part.transform.localEulerAngles,dimensions=part.dimensions });
        }
        File.WriteAllText(SavePath,JsonUtility.ToJson(data,true));
    }

    public void LoadHome()
    {
        if(homeRoot==null || !File.Exists(SavePath)) return;
        var data=JsonUtility.FromJson<HomeSaveData>(File.ReadAllText(SavePath));
        if(data==null || data.parts==null) return;
        foreach(var saved in data.parts)
        {
            GameObject go=genericRestoredPartPrefab!=null?Instantiate(genericRestoredPartPrefab,homeRoot):GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.transform.SetParent(homeRoot,false);
            go.transform.localPosition=saved.position; go.transform.localEulerAngles=saved.rotationEuler; go.transform.localScale=saved.dimensions;
            var part=go.GetComponent<PlaceableBuildingPart>() ?? go.AddComponent<PlaceableBuildingPart>();
            part.catalogItemId=saved.catalogItemId; part.material=saved.material; part.durability=saved.durability;
            part.indestructible=saved.indestructible; part.durability=saved.indestructible ? float.PositiveInfinity : saved.durability; part.dimensions=saved.dimensions;
        }
    }
}
