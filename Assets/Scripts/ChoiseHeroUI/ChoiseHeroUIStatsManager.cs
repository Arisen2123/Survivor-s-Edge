using System;
using System.IO;
using UnityEngine;
using TMPro;


public class ChoiseHeroUIStatsManager : MonoBehaviour
{
    [SerializeField] private TMP_Text Vit;
    [SerializeField] private TMP_Text Str;
    [SerializeField] private TMP_Text Dex;
    [SerializeField] private TMP_Text Int;
    [SerializeField] private TMP_Text Pen;
    [SerializeField] private TMP_Text Level;
    [SerializeField] private BaseStatistic BaseStatistic;
    private PlayerStats stats;
    private string currentClassName;

    private void Awake()
    {
        GetStatsClass("Hunter");
    }

    public void RefreshStats()
    {
        GetStatsClass(currentClassName);
    }

    public void GetStatsClass(string className)
    {
        currentClassName = className;
        
        string path = Application.persistentDataPath + $"/{className}_save.json";
        
        if (!File.Exists(path))
        {
            DisplayStats(BaseStatistic.baseVit, BaseStatistic.baseStr, BaseStatistic.baseDex, 
                        BaseStatistic.baseInt, BaseStatistic.BaseCrit, 1);
        }
        else
        {
            string json = File.ReadAllText(path);
            SaveDataWrapper wrapper = JsonUtility.FromJson<SaveDataWrapper>(json);
            
            if (wrapper != null && wrapper.entries != null)
            {
                var statsEntry = wrapper.entries.Find(e => e.objectName == "PlayerStats");
                
                var expEntry = wrapper.entries.Find(e => e.objectName == "PlayerExperience");
                
                int playerLevel = 1;
                if (expEntry != null)
                {
                    try
                    {
                        PlayerExperienceData expData = JsonUtility.FromJson<PlayerExperienceData>(expEntry.jsonData);
                        playerLevel = expData.level;
                    }
                    catch (Exception e)
                    {
                        Debug.LogWarning($"Failed to parse PlayerExperience: {e.Message}");
                    }
                }
                
                if (statsEntry != null)
                {
                    stats = JsonUtility.FromJson<PlayerStats>(statsEntry.jsonData);
                    DisplayStats(
                        BaseStatistic.baseVit + stats.bonusVit,
                        BaseStatistic.baseStr + stats.bonusStr,
                        BaseStatistic.baseDex + stats.bonusDex,
                        BaseStatistic.baseInt + stats.bonusInt,
                        BaseStatistic.BaseCrit + stats.bonusCrit,
                        playerLevel
                    );
                }
                else
                {
                    DisplayStats(BaseStatistic.baseVit, BaseStatistic.baseStr, BaseStatistic.baseDex, 
                                BaseStatistic.baseInt, BaseStatistic.BaseCrit, playerLevel);
                }
            }
            else
            {
                DisplayStats(BaseStatistic.baseVit, BaseStatistic.baseStr, BaseStatistic.baseDex, 
                            BaseStatistic.baseInt, BaseStatistic.BaseCrit, 1);
            }
        }
    }
    
    public void RefreshStatsFromPlayerPrefs()
    {
        string className = PlayerPrefs.GetString("CurrentClass", "Hunter");
        GetStatsClass(className);
    }

    private void DisplayStats(int vit, int str, int dex, int intel, int crit, int level)
    {
        Vit.text = $"Vitality {vit}";
        Str.text = $"Strenght {str}";
        Dex.text = $"Dexterity {dex}";
        Int.text = $"Inteligent {intel}";
        Pen.text = $"Critical chance {crit}";
        
        if (Level != null)
        {
            Level.text = $"Level {level}";
        }
    }
    
    [System.Serializable]
    public class PlayerExperienceData
    {
        public int level = 1;
        public int experience = 0;
        public int abilityPoints = 0;
    }
}
