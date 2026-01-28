using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using UnityEngine.SceneManagement;

public class DataManager : MonoBehaviour
{
    [Header("File Storage Config")]
    [SerializeField] private string fileName;

    [Header("Data Config")]
    [SerializeField] private PrefabDatabase prefabDatabase;

    private SceneData sceneData;
    private List<IData> dataObjects;
    private FileDataHandler dataHandler;
    private string selectedProfileId = "";

    public static DataManager instance { get; private set; }

    private void Awake()
    {
        //make sure only 1 data manager exists at a time
        if (instance != null)
        {
            if (instance != this)
            {
            Debug.LogError("More than one DataManager in Scene");
            Destroy(this.gameObject);
            return;
            }
        }
        instance = this;
        DontDestroyOnLoad(this.gameObject);

        this.dataHandler = new FileDataHandler(Application.persistentDataPath, fileName);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded; 
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "Main Menu")
        {
            this.sceneData = null;
            this.selectedProfileId = "";
            return;
        }
        this.dataObjects = FindAllDataObjects();
        LoadScene();
    }

    private void OnApplicationQuit()
    {
        SaveScene();
    }

    public void ChangeSelectedProfileId(string newProfileId)
    {
        this.selectedProfileId = newProfileId;
    }

    public void NewScene()
    {
        //destroys all objects with persistentObject script
        this.sceneData = new SceneData();
        DestroyAllPersistentObjects();
        dataHandler.Save(this.sceneData, selectedProfileId);
    }

    public void LoadScene()
    {
        //load saved data using data handler
        this.sceneData = dataHandler.Load(selectedProfileId);

        //if no data can be found, load new scene
        if (this.sceneData == null)
        {
            Debug.Log("No Data Was Found");
            return;
        }

        //destroy objects so they're not in the scene twice
        DestroyAllPersistentObjects();

        List<PersistentObject> spawnedObject = new List<PersistentObject>();

        //instantiate every object in data file back into the scene
        foreach (ObjectSaveData objData in this.sceneData.savedObjects)
        {
            GameObject prefab = prefabDatabase.GetPrefab(objData.prefabId);

            if (prefab != null)
            {
                GameObject newInstance = Instantiate(prefab);

                PersistentObject persistentComp = newInstance.GetComponent<PersistentObject>();
                if (persistentComp != null)
                {
                    persistentComp.SetInstanceId(objData.id);
                    spawnedObject.Add(persistentComp);
                }
            }
        }

        foreach (PersistentObject obj in spawnedObject)
        {
            obj.LoadData(this.sceneData);
        }
    }

    public void SaveScene()
    {
        if (this.sceneData == null)
        {
            this.sceneData = new SceneData();
        }

        List<IData> dataObjects = FindAllDataObjects();

        //clear old save data
        this.sceneData.savedObjects.Clear();

        //pass data to other scripts so they can update it
        foreach (IData dataObj in dataObjects)
        {
            dataObj.SaveData(sceneData);
        }

        //save data tp file using data handler
        dataHandler.Save(sceneData, selectedProfileId);
        Debug.Log($"Scene Saved to: {Application.persistentDataPath}/{selectedProfileId}/{fileName}");
        Debug.Log("SceneSaved");
    }

    private List<IData> FindAllDataObjects()
    {
        IEnumerable<IData> dataObjects = FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None).OfType<IData>();

        return new List<IData>(dataObjects); 
    }

    private void DestroyAllPersistentObjects()
    {
        List<IData> allObjects = FindAllDataObjects();

        foreach (IData dataObj in allObjects)
        {
            MonoBehaviour monoBeh = dataObj as MonoBehaviour;
            if ( monoBeh != null )
            {
                Destroy(monoBeh.gameObject);
            }
        }
    }

    public bool HasSceneData()
    {
        return sceneData != null;
    }

    public Dictionary<string, SceneData> GetAllProfilesSceneData()
    {
        return dataHandler.LoadAllProfiles();
    }
}
