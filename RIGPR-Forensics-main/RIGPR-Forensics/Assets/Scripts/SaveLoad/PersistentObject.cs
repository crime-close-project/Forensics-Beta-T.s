using UnityEngine;
using System.Linq;

public class PersistentObject : MonoBehaviour, IData
{
    [Header("Prefab ID")]
    [SerializeField] private string prefabId;
    [Header("Instance ID")]
    [SerializeField] private string instanceId;

    private void Awake()
    {
        if (string.IsNullOrEmpty(instanceId))
        {
            instanceId = System.Guid.NewGuid().ToString();
        }
    }

    public void SetInstanceId(string id)
    {
        this.instanceId = id;
    }

    public void LoadData(SceneData sceneData)
    {
        ObjectSaveData myData = sceneData.savedObjects.FirstOrDefault(obj =>obj.id == this.instanceId);

        if (myData.id != null)
        {
            this.transform.position = myData.transformData.position;
            this.transform.rotation = myData.transformData.rotation;
            this.transform.localScale = myData.transformData.localScale;
        }
    }

    public void SaveData(SceneData sceneData)
    {
        sceneData.savedObjects.RemoveAll(obj => obj.id == this.instanceId);

        ObjectSaveData myData = new ObjectSaveData
        {
            id = this.instanceId,
            prefabId = this.prefabId,
            transformData = new TransformData
            {
                position = this.transform.position,
                rotation = this.transform.rotation,
                localScale = this.transform.localScale
            }
        };

        sceneData.savedObjects.Add(myData);
    }
}
