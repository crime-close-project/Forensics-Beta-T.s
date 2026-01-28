using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.IO;

public class LocationPushToCSV : MonoBehaviour
{
    static string filename;
    static bool Initialised = false;
    void Start()
    {
        filename = Application.dataPath + "/locations.csv";
        Initialised = true;
    }

    public static void WriteCSV()
    {
        if (!Initialised)
        {
            UnityEngine.Debug.LogError("LocationPushToCSV not initialised. Cannot write CSV.");
            return;
        }
        if (LocationManager.Instance == null)
        {
            UnityEngine.Debug.LogError("LocationManager instance is null. Cannot write CSV.");
            return;
        }
        List<Locations> allLocations = LocationManager.Instance.GetVisitedLocations();
        TextWriter tw = new StreamWriter(filename, false);
        tw.WriteLine("Location, Time Spent");
        tw.Close();

        tw = new StreamWriter(filename, true);
        for (int i = 0; i < allLocations.Count; i++)
        {
            tw.WriteLine(allLocations[i].locationName + "," + HourMinutesSeconds(allLocations[i].timeStampExit));
        }
        tw.Close();
        UnityEngine.Debug.Log("CSV file written to: " + filename);

    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            LocationManager.Instance.StopTimer();
            LocationManager.Instance.LogTimeSpent(LocationManager.Instance.elapsedTime);
            Debug.Log($"Player entered {gameObject.name}");
            WriteCSV();
        }
    }
    
    public static string HourMinutesSeconds(float totalSeconds)
    {
        int hours = Mathf.FloorToInt(totalSeconds / 3600f);
        int minutes = Mathf.FloorToInt((totalSeconds % 3600f) / 60f);
        int seconds = Mathf.FloorToInt(totalSeconds % 60f);

        UnityEngine.Debug.Log($"Time Spent: {hours}h {minutes}m {seconds}s");

        return $"{hours}:{minutes}:{seconds}";
    }
    
}
