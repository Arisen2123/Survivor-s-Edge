using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DeleteSaveFiles : MonoBehaviour
{
    public void DeleteSaveFile(string className)
    {
        string path = Application.persistentDataPath + $"/{className}_save.json";
        
        if (File.Exists(path))
        {
            File.Delete(path);
            Debug.Log($"Save file deleted: {path}");
        }
        else
        {
            Debug.LogWarning($"Save file not found: {path}");
        }
    }
    
    public void DeleteCurrentClassSaveFile()
    {
        string className = PlayerPrefs.GetString("CurrentClass", "");
        
        if (string.IsNullOrEmpty(className))
        {
            Debug.LogWarning("CurrentClass not found in PlayerPrefs");
            return;
        }
        
        DeleteSaveFile(className);
    }
    
    public void DeleteAllSaveFiles()
    {
        string[] classNames = { "Hunter", "Mage", "Knight" };
        
        foreach (string className in classNames)
        {
            DeleteSaveFile(className);
        }
        
        Debug.Log("All save files deleted");
    }
    
    public bool SaveFileExists(string className)
    {
        string path = Application.persistentDataPath + $"/{className}_save.json";
        return File.Exists(path);
    }
    
    public void ResetAllGameData()
    {
        DeleteAllSaveFiles();
        
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
        
        Debug.Log("All game data reset");
    }

    public void ResetCurrentScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
