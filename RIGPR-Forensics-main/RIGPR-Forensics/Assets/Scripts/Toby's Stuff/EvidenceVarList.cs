using System.Collections.Generic;
using UnityEngine;

public class EvidenceVarList : MonoBehaviour
{
    [Header("Evidence varible list")]
    public string itemName;
    public int itemWeight;
    public bool needsKnifeTube;
    public string locationFound = "Unknown";
    public bool isBagged;
    public bool uncontaminated = true;
    public string evidenceTag = "Untagged";
    public int baggedID;
    public List<string> interactions = new List<string>();

    public GameObject prefab;
    public Sprite icon;

    private void OnValidate()
    {
        if (string.IsNullOrEmpty(itemName) && gameObject != null)
            itemName = gameObject.name;
    }
}
