using UnityEngine;
using System.Collections.Generic;


public class GetEvidenceType : MonoBehaviour
{
    public GameObject targetObject; 

    
    public string itemName;
    public int itemWeight;
    public bool needsKnifeTube;
    public string locationFound;
    public bool isBagged;
    public bool uncontaminated;
    public string evidenceTag;
    public int baggedID;
    public List<string> interactions;

    EvidenceItem[] allEvidenceItems = EvidenceItem.GetAvailableEvidenceTypes();

    public void FindCorrectClass()
    {
        GameObject obj = targetObject != null ? targetObject : this.gameObject;

        
        var comp = obj.GetComponent<EvidenceVarList>();
        if (comp != null)
        {
            itemName = comp.itemName;
            itemWeight = comp.itemWeight;
            needsKnifeTube = comp.needsKnifeTube;
            locationFound = comp.locationFound;
            isBagged = comp.isBagged;
            uncontaminated = comp.uncontaminated;
            evidenceTag = comp.evidenceTag;
            baggedID = comp.baggedID;
            interactions = new List<string>(comp.interactions);
            Debug.Log("Found evidence via EvidenceComponent: " + itemName);
            return;
        }

        
        foreach (EvidenceItem evidence in allEvidenceItems)
        {
            if (evidence.itemName == obj.name)
            {
                itemName = evidence.itemName;
                itemWeight = evidence.itemWeight;
                needsKnifeTube = evidence.needsKnifeTube;
                locationFound = evidence.locationFound;
                isBagged = evidence.isBagged;
                uncontaminated = evidence.uncontaminated;
                evidenceTag = evidence.evidenceTag;
                baggedID = evidence.baggedID;
                interactions = new List<string>(evidence.interactions ?? new List<string>());
                Debug.Log("Found evidence via table: " + itemName);
                return;
            }
        }
        Debug.LogWarning("No matching evidence found for: " + obj.name);
    }
    void Start()
    {
        FindCorrectClass();
    }
}
