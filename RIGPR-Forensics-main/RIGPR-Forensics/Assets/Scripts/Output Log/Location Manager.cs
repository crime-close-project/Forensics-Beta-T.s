using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Diagnostics;

public class LocationManager : MonoBehaviour
{
    public static LocationManager Instance;
    public List<Locations> availableLocations = new List<Locations>();
    public List<Locations> visitedLocations = new List<Locations>();

    bool isTimerRunning = false;
    public float elapsedTime = 0f;



    void Update()
    {
        if (isTimerRunning)
        {
            elapsedTime += Time.deltaTime;
        }
    }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        availableLocations.Add(new Locations("Kitchen Area",0f));

        availableLocations.Add(new Locations("Living Area",0f));

        availableLocations.Add(new Locations("Bedroom Area",0f));

        availableLocations.Add(new Locations("Walkway Area",0f));
    }


    public void StartTimer()
    {
        elapsedTime = 0f;
        isTimerRunning = true;
    }
    public void StopTimer()
    {
        isTimerRunning = false;
    }


    public void LogTimeSpent(float elapsedTime)
    {
        if (visitedLocations.Count == 0)
        {
            return;
        }
        Locations last = visitedLocations[visitedLocations.Count - 1];
        last.timeStampExit = elapsedTime;

        UnityEngine.Debug.Log($"Time spent in {last.locationName}: {elapsedTime} seconds");
    }

    public List<Locations> GetVisitedLocations()
    {
        return visitedLocations;
    }

    public void AddVisitedLocation(Locations location)
    {
        visitedLocations.Add(location);
    }
    
}
