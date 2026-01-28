using UnityEngine;
using System.IO;
using System.Collections.Generic;
using System.Collections;

[System.Serializable]
public class Locations
{
    public string locationName;
    public float timeStampExit;

    public Locations(string locationName, float timeStampExit)
    {
        this.locationName = locationName;
        this.timeStampExit = timeStampExit;
    }

}
