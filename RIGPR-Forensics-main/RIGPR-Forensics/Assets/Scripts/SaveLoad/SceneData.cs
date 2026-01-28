using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class TransformData
{
    public Vector3 position;
    public Quaternion rotation;
    public Vector3 localScale;
}

[System.Serializable]
public class ObjectSaveData
{
    public string id;
    public string prefabId;
    public TransformData transformData;
}

[System.Serializable]
public class SceneData
{
    //store all objects that need to be saved
    public List<ObjectSaveData> savedObjects;

    public SceneData()
    {
        savedObjects = new List<ObjectSaveData>();
    }
}


