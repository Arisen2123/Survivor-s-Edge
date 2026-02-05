using System.Collections.Generic;
using System.IO;
using Unity.Netcode;
using UnityEngine;

public class SaveAllToFile : MonoBehaviour
{
    public List<ScriptableObject> objectsToSave;
    private SaveDataWrapper runtimeData = new SaveDataWrapper();
    private string path;
    
    [SerializeField] private PlayerExperience playerExperience;
    [SerializeField] private PlayerResource playerHealth;
    [SerializeField] private PlayerResource playerMana;
    [SerializeField] private HUDAbilities mageHUD;
    [SerializeField] private HUDAbilities hunterHUD;

    void Awake()
    {
        bool ngoRunning = NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;
        
        if (ngoRunning) return;
        path = Application.persistentDataPath + $"/{PlayerPrefs.GetString("CurrentClass")}_save.json";
        LoadAll();
    }

    void OnDisable()
    {
        bool ngoRunning = NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;
        
        if (ngoRunning) return;
        SaveAll();
    }

    public void SaveAll()
    {
        bool ngoRunning = NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;
        
        if (ngoRunning) return;
        
        if (objectsToSave == null || objectsToSave.Count == 0 && runtimeData.entries.Count == 0) return;

        SaveDataWrapper wrapper = new SaveDataWrapper();
        
        foreach (ScriptableObject so in objectsToSave)
        {
            if (so != null)
            {
                string jsonData = JsonUtility.ToJson(so, true);
                SaveDataEntry entry = new SaveDataEntry
                {
                    objectName = so.name,
                    jsonData = jsonData
                };
                wrapper.entries.Add(entry);
            }
        }
        
        foreach (var runtimeEntry in runtimeData.entries)
        {
            wrapper.entries.Add(runtimeEntry);
        }
        
        string finalJson = JsonUtility.ToJson(wrapper, true);
        File.WriteAllText(path, finalJson);
        
        Debug.Log($"Saved {wrapper.entries.Count} objects to {path}");
    }
    
    public void LoadAll()
    {
        bool ngoRunning = NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;
        
        if (ngoRunning) return;
        
        runtimeData.entries.Clear();
        
        if (!File.Exists(path))
        {
            ResetToBasicParams();
            Debug.LogWarning($"Save file not found at {path}");
            return;
        }
    
        string fileContent = File.ReadAllText(path);
        SaveDataWrapper wrapper = JsonUtility.FromJson<SaveDataWrapper>(fileContent);
    
        if (wrapper == null || wrapper.entries == null)
        {
            Debug.LogError("Failed to load save data");
            return;
        }
    
        foreach (SaveDataEntry entry in wrapper.entries)
        {
            ScriptableObject targetObject = objectsToSave.Find(so => so.name == entry.objectName);
        
            if (targetObject != null)
            {
                JsonUtility.FromJsonOverwrite(entry.jsonData, targetObject);
            }
            else
            {
                runtimeData.entries.Add(entry);
            }
        }
    
        Debug.Log($"Loaded {wrapper.entries.Count} objects from {path}");
    }

    public void SaveSpecificData<T>(string dataName, T data)
    {
        bool ngoRunning = NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;
        
        if (ngoRunning) return;
        
        string jsonData = JsonUtility.ToJson(data, true);
        
        var existingEntry = runtimeData.entries.Find(e => e.objectName == dataName);
        if (existingEntry != null)
        {
            existingEntry.jsonData = jsonData;
        }
        else
        {
            runtimeData.entries.Add(new SaveDataEntry
            {
                objectName = dataName,
                jsonData = jsonData
            });
        }
        
        SaveAll();
    }
    
    public T LoadSpecificData<T>(string dataName) where T : new()
    {
        var entry = runtimeData.entries.Find(e => e.objectName == dataName);
        if (entry != null)
        {
            return JsonUtility.FromJson<T>(entry.jsonData);
        }
        return default(T);
    }
    
    public void DeleteSpecificData(string dataName)
    {
        runtimeData.entries.RemoveAll(e => e.objectName == dataName);
        SaveAll();
    }

    private void ResetToBasicParams()
    {
        playerExperience.abilityPoints = 0;
        playerExperience.level = 1;
        playerExperience.maxLevel = 12;
        playerExperience.maxValue = 150;
        playerExperience.value = 0;

        playerHealth.value = 90;
        playerHealth.maxValue = 90;
        playerHealth.baseMaxValue = 90;

        playerMana.value = 100;
        playerMana.maxValue = 100;
        playerMana.baseMaxValue = 100;

        for (int i = 0; i < mageHUD.abilities.Count; i++)
        {
            mageHUD.abilities[i] = null;
        }

        for (int i = 0; i < hunterHUD.abilities.Count; i++)
        {
            hunterHUD.abilities[i] = null;
        }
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
