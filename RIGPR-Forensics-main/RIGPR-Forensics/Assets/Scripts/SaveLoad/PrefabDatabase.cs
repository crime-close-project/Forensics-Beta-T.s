using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "PrefabDatabase", menuName = "Saving/PrefabDatabase")]
public class PrefabDatabase: ScriptableObject
{
    [System.Serializable]
    public struct PrefabMapping
    {
        public string prefabId;
        public GameObject prefab;
    }

    public List<PrefabMapping> prefabMappings = new List<PrefabMapping>();

    public GameObject GetPrefab(string id)
    {
        foreach (var mapping in prefabMappings)
        {
            if (mapping.prefabId == id)
            {
                return mapping.prefab;
            }
        }
        return null;
    }
}
