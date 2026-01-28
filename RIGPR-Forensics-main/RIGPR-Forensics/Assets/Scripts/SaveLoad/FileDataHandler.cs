using UnityEngine;
using System;
using System.IO;
using System.Collections.Generic;
public class FileDataHandler
{
    private string dataDirPath = "";
    private string dataFileName = "";

    public FileDataHandler(string dataDirPath, string dataFileName)
    {
        this.dataDirPath = dataDirPath;
        this.dataFileName = dataFileName;
    }

    public SceneData Load(string profileId)
    {
        string fullPath = Path.Combine(dataDirPath, profileId, dataFileName);
        SceneData loadedData = null;

        if (File.Exists(fullPath))
        {
            try
            {
                //load serialized data from file
                string dataToLoad = "";
                using (FileStream stream = new FileStream(fullPath, FileMode.Open))
                {
                    using (StreamReader reader = new StreamReader(stream))
                    {
                        dataToLoad = reader.ReadToEnd();
                    }
                }

                //deserialize data from Json back to C# object
                loadedData = JsonUtility.FromJson<SceneData>(dataToLoad);
            }
            catch (Exception e) 
            {
                Debug.LogError("Error occured when loading data from file: " +  fullPath + "\n" + e); 
            }
        }
        return loadedData;
    }

    public void Save(SceneData data, string profileId)
    {
        string fullPath = Path.Combine(dataDirPath, profileId, dataFileName);
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath));

            //serialize C# game data into Json
            string dataToStore = JsonUtility.ToJson(data);

            using (FileStream stream = new FileStream(fullPath, FileMode.Create))
            {
                using (StreamWriter writer = new StreamWriter(stream))
                {
                    writer.Write(dataToStore);
                }
            }
        }
        catch (Exception e)
        {
            Debug.Log("Error occured when saving data to file: " + fullPath + "\n" + e);
        }
    }

    public Dictionary<string, SceneData> LoadAllProfiles() 
    { 
        Dictionary<string, SceneData> profileDictionary = new Dictionary<string, SceneData>();

        IEnumerable<DirectoryInfo> dirInfos = new DirectoryInfo(dataDirPath).EnumerateDirectories();
        foreach (DirectoryInfo dirInfo in dirInfos)
        {
            string profileId = dirInfo.Name;

            string fullPath = Path.Combine(dataDirPath, profileId, dataFileName);
            if(!File.Exists(fullPath))
            {
                Debug.LogWarning("directory does not contain data" + profileId);
                continue;
            }   
            
            SceneData profileData = Load(profileId);

            if (profileData != null)
            {
                profileDictionary.Add(profileId, profileData);
            }
            else 
            {
                Debug.LogError("something went wrong while loading profile");
            }
        }

        return profileDictionary;
    }
}
