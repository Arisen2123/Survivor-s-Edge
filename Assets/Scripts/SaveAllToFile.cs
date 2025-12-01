using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class SaveAllToFile : MonoBehaviour
{
    public List<ScriptableObject> objectsToSave;

    private string path;

    void Start()
    {
        LoadAll();
    }

    void OnDisable()
    {
        SaveAll();
    }

    public void SaveAll()
    {
        if (objectsToSave == null || objectsToSave.Count == 0) return;
        
        path = Application.persistentDataPath + $"/{PlayerPrefs.GetString("CurrentClass")}.json";

        // Create wrapper to hold all serialized objects
        SaveDataWrapper wrapper = new SaveDataWrapper();
        
        foreach (ScriptableObject so in objectsToSave)
        {
            if (so != null)
            {
                string jsonData = JsonUtility.ToJson(so, true);
                
                // Create entry with name and data
                SaveDataEntry entry = new SaveDataEntry
                {
                    objectName = so.name,
                    jsonData = jsonData
                };
                
                wrapper.entries.Add(entry);
            }
        }
        
        // Serialize wrapper and save to file
        string finalJson = JsonUtility.ToJson(wrapper, true);
        File.WriteAllText(path, finalJson);
        
        Debug.Log($"Saved {wrapper.entries.Count} objects to {path}");
    }
    
    public void LoadAll()
    {
        path = Application.persistentDataPath + $"/{PlayerPrefs.GetString("CurrentClass")}.json";
    
        if (!File.Exists(path))
        {
            Debug.LogWarning($"Save file not found at {path}");
            return;
        }
    
        // Read and deserialize the wrapper
        string fileContent = File.ReadAllText(path);
        SaveDataWrapper wrapper = JsonUtility.FromJson<SaveDataWrapper>(fileContent);
    
        if (wrapper == null || wrapper.entries == null)
        {
            Debug.LogError("Failed to load save data");
            return;
        }
    
        // Load each object by matching names
        foreach (SaveDataEntry entry in wrapper.entries)
        {
            ScriptableObject targetObject = objectsToSave.Find(so => so.name == entry.objectName);
        
            if (targetObject != null)
            {
                JsonUtility.FromJsonOverwrite(entry.jsonData, targetObject);
            }
            else
            {
                Debug.LogWarning($"Could not find object named '{entry.objectName}' to load data into");
            }
        }
    
        Debug.Log($"Loaded {wrapper.entries.Count} objects from {path}");
    }
}


[System.Serializable]
public class SaveDataWrapper
{
    public List<SaveDataEntry> entries = new List<SaveDataEntry>();
}

[System.Serializable]
public class SaveDataEntry
{
    public string objectName;
    public string jsonData;
}
