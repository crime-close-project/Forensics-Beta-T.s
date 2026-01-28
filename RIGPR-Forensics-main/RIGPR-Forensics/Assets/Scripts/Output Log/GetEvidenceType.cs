using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Diagnostics;

public class GetEvidenceType : MonoBehaviour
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

    public GameObject gameObject;

    EvidenceItem[] allEvidenceItems = EvidenceItem.GetAvailableEvidenceTypes();

    public void FindCorrectClass()
    {
        foreach (EvidenceItem evidence in allEvidenceItems)
        {
            if (evidence.itemName == gameObject.name)
            {
                itemName = evidence.itemName;
                itemWeight = evidence.itemWeight;
                needsKnifeTube = evidence.needsKnifeTube;
                locationFound = evidence.locationFound;
                isBagged = evidence.isBagged;
                uncontaminated = evidence.uncontaminated;
                evidenceTag = evidence.evidenceTag;
                baggedID = evidence.baggedID;
                interactions = evidence.interactions;
                UnityEngine.Debug.Log("Found evidence: " + itemName + ", Weight: " + itemWeight + ", Needs Knife Tube: " + needsKnifeTube);
                return;
            }
        }
        UnityEngine.Debug.LogWarning("No matching evidence found for: " + gameObject.name);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        FindCorrectClass();
    }

}
