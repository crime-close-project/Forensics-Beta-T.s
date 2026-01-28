using UnityEngine;
using System.IO;
using System.Collections.Generic;
using System.Collections;

[System.Serializable]
public class EvidenceItem
{
    //general properties of evidence items
    public string itemName { get; set; }
    public int itemWeight { get; set; }
    public bool needsKnifeTube { get; set; } = false;
    public string locationFound { get; set; } = "Unknown";

    //interaction properties
    public bool isBagged { get; set; } = false;
    public bool uncontaminated { get; set; }
    public string evidenceTag { get; set; } = "Untagged";
    public int baggedID { get; set; } 
    public List<string> interactions {get; set;}

    // Constructor to initialize EvidenceItem
    public EvidenceItem(string itemName, int itemWeight, bool needsKnifeTube,string locationFound, bool isBagged, bool uncontaminated,string evidenceTag, int baggedID, List<string> interactions)
    {
        this.itemName = itemName;
        this.itemWeight = itemWeight;
        this.needsKnifeTube = needsKnifeTube;
        this.locationFound = locationFound;

        this.isBagged = isBagged;
        this.uncontaminated = uncontaminated;
        this.evidenceTag = evidenceTag;
        this.baggedID = baggedID;
        this.interactions = interactions;
    }

    public static EvidenceItem[] GetAvailableEvidenceTypes()
    {
        // order itemname, itemweight, needsknifetube, locationfound, isbagged, uncontaminated, evidenceTag, baggedID, interactions
        // Sample Items
        EvidenceItem Square = new EvidenceItem("Cube", 10, false," ",false,true," ",0, new List<string>{});
        EvidenceItem Capsule = new EvidenceItem("Capsule", 5, true," ",false,true," ",0, new List<string>{});
        EvidenceItem Sphere = new EvidenceItem("Sphere", 8, false," ",false,true," ",0, new List<string>{});
        EvidenceItem Cylinder = new EvidenceItem("Cylinder", 12, true," ",false,true," ", 0, new List<string>{});

        EvidenceItem[] availableEvidenceItems = new EvidenceItem[] { Square, Capsule, Sphere, Cylinder };
        return availableEvidenceItems;
    }

}

