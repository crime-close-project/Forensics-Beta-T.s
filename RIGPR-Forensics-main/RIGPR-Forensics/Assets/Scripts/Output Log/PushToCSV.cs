using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.IO;

public class PushToCSV : MonoBehaviour
{
    string filename = "";

    public List<EvidenceItem> evidenceItems = new List<EvidenceItem>();
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        filename = Application.dataPath + "/test.csv";
    }
    public void findallevidenceobjects()
    {
        //needs to be changed to find all objects in inventory
        // then, there needs to be a second list for objects that were not put in inventory
        foreach (GameObject obj in UnityEngine.GameObject.FindGameObjectsWithTag("Evidence"))
        {
            string itemName = obj.GetComponent<GetEvidenceType>().itemName;
            int itemWeight = obj.GetComponent<GetEvidenceType>().itemWeight;
            bool needsKnifeTube = obj.GetComponent<GetEvidenceType>().needsKnifeTube;
            string locationFound = obj.GetComponent<GetEvidenceType>().locationFound;
            bool isBagged = obj.GetComponent<GetEvidenceType>().isBagged;
            bool uncontaminated = obj.GetComponent<GetEvidenceType>().uncontaminated;
            string evidenceTag = obj.GetComponent<GetEvidenceType>().evidenceTag;
            int baggedID = obj.GetComponent<GetEvidenceType>().baggedID;
            List<string> interactions = obj.GetComponent<GetEvidenceType>().interactions;

            evidenceItems.Add(new EvidenceItem(itemName, itemWeight, needsKnifeTube, locationFound, isBagged, uncontaminated, evidenceTag, baggedID, interactions));
            UnityEngine.Debug.Log("Added evidence item: " + itemName + " to the list to be written to CSV.");
        }
        UnityEngine.Debug.Log("Total evidence items found: " + evidenceItems.Count);
        UnityEngine.Debug.Log("Preparing to write evidence items to CSV.");
    }
    
    public void WriteCSV()
    {
        TextWriter tw = new StreamWriter(filename, false);
        tw.WriteLine("Name,Weight,Knife Tube Needed,Location found in,Was Bagged,Uncontaminated (clean gloves used),Evidence Tag,Bagged ID,Interactions");
        tw.Close();

        tw = new StreamWriter(filename, true);
        for (int i = 0; i < evidenceItems.Count; i++)
        {
            tw.WriteLine(evidenceItems[i].itemName + "," + evidenceItems[i].itemWeight + "," + evidenceItems[i].needsKnifeTube + "," + evidenceItems[i].locationFound + "," + evidenceItems[i].isBagged + "," + evidenceItems[i].uncontaminated + "," + evidenceItems[i].evidenceTag + "," + evidenceItems[i].baggedID + "," + string.Join(";", evidenceItems[i].interactions)  );
        }
        tw.Close();
        UnityEngine.Debug.Log("CSV file written to: " + filename);
    
    }

    /*public void WriteLocationsCSV()
    {
        TextWriter tw = new StreamWriter(filename, false);
        tw.WriteLine("Location, Time Entered, Time Exited");
        tw.Close();
        for (int i = 0; i < locations.Count; i++)
        {
            tw.WriteLine("boo");
        }
    }*/
}
