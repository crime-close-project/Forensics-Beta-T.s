using System;
using System.Collections.Generic;
using UnityEngine;

public class StoredItemScript : MonoBehaviour
{
    [Serializable]
    public class StoredItemData // creates a clas to store data of the item 
    {
        public string itemName;
        public int itemWeight;
        public bool needsKnifeTube;
        public string locationFound;
        public bool isBagged;
        public bool uncontaminated;
        public string evidenceTag;
        public int baggedID;
        public List<string> interactions;
        public GameObject prefab; 
        public Sprite icon;       

        public StoredItemData() // defult constructor 
        {
            interactions = new List<string>();
            locationFound = "Unknown";
            evidenceTag = "Untagged";
            uncontaminated = true;
        }

        public static StoredItemData FromGameObject(GameObject go, string customName = null, int? overrideWeight = null, Sprite icon = null)
        {
            var data = new StoredItemData
            {
                prefab = go,
                icon = icon
            };

            if (go != null)
            {
                var ev = go.GetComponent<EvidenceVarList>();
                if (ev != null)
                {
                    data.itemName = string.IsNullOrWhiteSpace(customName) ? ev.itemName : customName;
                    data.itemWeight = overrideWeight ?? ev.itemWeight;
                    data.needsKnifeTube = ev.needsKnifeTube;
                    data.locationFound = ev.locationFound;
                    data.isBagged = ev.isBagged;
                    data.uncontaminated = ev.uncontaminated;
                    data.evidenceTag = ev.evidenceTag;
                    data.baggedID = ev.baggedID;
                    data.interactions = new List<string>(ev.interactions ?? new List<string>());
                }
                else
                {
                    data.itemName = string.IsNullOrWhiteSpace(customName) ? go.name : customName;
                    data.itemWeight = overrideWeight ?? 0;
                }
            }
            else
            {
                data.itemName = customName ?? "Unknown";
                data.itemWeight = overrideWeight ?? 0;
            }

            return data;
        }
    }

    [SerializeField]
    private List<StoredItemData> items = new List<StoredItemData>(); // list and stuff 

    public IReadOnlyList<StoredItemData> Items => items.AsReadOnly();
    public int Count => items.Count;

    public void AddItem(StoredItemData data)
    {
        if (data == null)
        {
            Debug.LogWarning("StoredItemScript.AddItem called with null data.");
            return;
        }

        items.Add(data);
        Debug.Log($"StoredItemScript: Stored item '{data.itemName}'. Total items: {items.Count}");
    }

    public void AddItem(GameObject item, string customLabel = null, int? overrideWeight = null, Sprite icon = null)
    {
        if (item == null)
        {
            Debug.LogWarning("StoredItemScript.AddItem called with null GameObject.");
            return;
        }

        var data = StoredItemData.FromGameObject(item, customLabel, overrideWeight, icon);
        AddItem(data);
    }

    public bool RemoveAt(int index)
    {
        if (index < 0 || index >= items.Count)
        {
            Debug.LogWarning($"StoredItemScript.RemoveAt: Invalid index {index}. No item removed.");
            return false;
        }

        var removedItem = items[index];
        items.RemoveAt(index);
        Debug.Log($"StoredItemScript: Removed item '{removedItem.itemName}' at index {index}. Total items: {items.Count}");
        return true;
    }

    public void Clear()
    {
        items.Clear();
    }
}


