using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.IO;

public class LocationTrigger : MonoBehaviour
{
    
    private void OnTriggerEnter(Collider other)
    {
        if (LocationManager.Instance.visitedLocations.Count < 1 && other.CompareTag("Player"))
        {
            Debug.Log($"Player entered {gameObject.name}");
            LocationManager.Instance.AddVisitedLocation(new Locations(gameObject.name, 0f));
            LocationManager.Instance.StartTimer();
            return;
        }
        if (other.CompareTag("Player"))
        {
            LocationManager.Instance.StopTimer();
            LocationManager.Instance.LogTimeSpent(LocationManager.Instance.elapsedTime);
            Debug.Log($"Player entered {gameObject.name}");
            LocationManager.Instance.AddVisitedLocation(new Locations(gameObject.name, 0f));
            LocationManager.Instance.StartTimer();
        }
    }

}