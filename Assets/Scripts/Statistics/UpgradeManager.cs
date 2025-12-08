using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEngine.Rendering;

public class UpgradeManager : MonoBehaviour
{
    public PlayerExperience playerExperience;
    [SerializeField] private List<Transform> Panels;
    [SerializeField] private BaseStatistic BaseStatistic;
    [SerializeField] private BaseStatistic CurrentStatistics;
    [SerializeField] private GameObject StatsUpgadeUI;
    private List<int> StartStats = Enumerable.Repeat(0, 5).ToList();
    private List<Toggle> CheckboxStat;
    private TMP_Text PercentStats;
    [SerializeField] private TMP_Text AvailablePoint;
    // private int PunktyDoswiadczenia;
    private string json;
    private string path;
    PlayerStats stats = new PlayerStats();
    
    void Start()
    {
        // PunktyDoswiadczenia = ;
        path = Application.persistentDataPath + $"/{CurrentStatistics.characterStats.ToString()}.json";
        Debug.Log(path);
        if (!File.Exists(path))
        {
            StartStats[0] = BaseStatistic.baseVit;
            StartStats[1] = BaseStatistic.baseStr;
            StartStats[2] = BaseStatistic.baseDex;
            StartStats[3] = BaseStatistic.baseInt;
            StartStats[4] = BaseStatistic.BasePen;
            
            CurrentStatistics.baseVit = BaseStatistic.baseVit;
            CurrentStatistics.baseStr = BaseStatistic.baseStr;
            CurrentStatistics.baseDex = BaseStatistic.baseDex;
            CurrentStatistics.baseInt = BaseStatistic.baseInt;
            CurrentStatistics.BasePen = BaseStatistic.BasePen;
            
            stats.bonusVit = StartStats[0];
            stats.bonusStr = StartStats[1];
            stats.bonusDex = StartStats[2];
            stats.bonusInt = StartStats[3];
            stats.bonusPen = StartStats[4];
            stats.MaxPoint = StartStats.Sum();
        }
        else
        {
            json = File.ReadAllText(path);
            stats = JsonUtility.FromJson<PlayerStats>(json);
            StartStats[0] = stats.bonusVit;
            StartStats[1] = stats.bonusStr;
            StartStats[2] = stats.bonusDex;
            StartStats[3] = stats.bonusInt;
            StartStats[4] = stats.bonusPen;
            //Debug.Log("plik odtworzony");
        }
        int j = 0;
        foreach (var panel in Panels)
        {
            CheckboxStat = new List<Toggle>(panel.GetComponentsInChildren<Toggle>());
            for (int i = 0; i < StartStats[j]; i++)
                CheckboxStat[i].isOn = true;
            PercentStats = panel.transform.Find("percent").GetComponent<TMP_Text>();
            PercentStats.text = (StartStats[j]).ToString();
            j++;
        }
        AvailablePoint.text = playerExperience.abilityPoints > 8 ? (13-stats.MaxPoint).ToString() : playerExperience.abilityPoints.ToString();
    }
    
    public void PlusStat(int PanelElement)
    {
        CheckboxStat = new List<Toggle>(Panels[PanelElement].GetComponentsInChildren<Toggle>());
        var plus = CheckboxStat.FirstOrDefault(u => u.isOn == false);
        if (plus == null || stats.MaxPoint > 12 || int.Parse(AvailablePoint.GetParsedText()) <= 0) return;
        plus.isOn = true;
        PercentStats = Panels[PanelElement].transform.Find("percent").GetComponent<TMP_Text>();
        PercentStats.text = (int.Parse(PercentStats.text) + 1).ToString();
        switch (PanelElement)
        {
            case 0:
                stats.bonusVit++;
                CurrentStatistics.baseVit++;
                break;
            case 1:
                stats.bonusStr++;
                CurrentStatistics.baseStr++;
                break;
            case 2:
                stats.bonusDex++;
                CurrentStatistics.baseDex++;
                break;
            case 3:
                stats.bonusInt++;
                CurrentStatistics.baseInt++;
                break;
            case 4:
                stats.bonusPen++;
                CurrentStatistics.BasePen++;
                break;
        }
        playerExperience.abilityPoints--;
        AvailablePoint.text = (int.Parse(AvailablePoint.text)-1).ToString();
        stats.MaxPoint++;
    }
    public void MinusStat(int PanelElement)
    {
        CheckboxStat = new List<Toggle>(Panels[PanelElement].GetComponentsInChildren<Toggle>());
        var plus = CheckboxStat.LastOrDefault(u => u.isOn == true);
        if (plus == null || int.Parse(AvailablePoint.GetParsedText()) >= 13) return;
        plus.isOn = false;
        PercentStats = Panels[PanelElement].transform.Find("percent").GetComponent<TMP_Text>();
        PercentStats.text = (int.Parse(PercentStats.text) - 1).ToString();
        switch (PanelElement)
        {
            case 0:
                stats.bonusVit--;
                CurrentStatistics.baseVit--;
                break;
            case 1:
                stats.bonusStr--;
                CurrentStatistics.baseStr--;
                break;
            case 2:
                stats.bonusDex--;
                CurrentStatistics.baseDex--;
                break;
            case 3:
                stats.bonusInt--;
                CurrentStatistics.baseInt--;
                break;
            case 4:
                stats.bonusPen--;
                CurrentStatistics.BasePen--;
                break;
        }
        playerExperience.abilityPoints++;
        AvailablePoint.text = (int.Parse(AvailablePoint.text)+1).ToString();
        stats.MaxPoint--;
    }

    public void SaveStats()
    {
        json = JsonUtility.ToJson(stats, true);
        File.WriteAllText(path, json);
        StatsUpgadeUI.SetActive(false);
    }
    public void ResetStats()
    {
        if (File.Exists(path))
        {
            json = File.ReadAllText(path);
            stats = JsonUtility.FromJson<PlayerStats>(json);
        }
        playerExperience.abilityPoints += stats.MaxPoint - 5;
        File.Delete(path);
        StartStats = null;
        StartStats = Enumerable.Repeat(0, 5).ToList();
        foreach (var panel in Panels)
        {
            var clearCheckbox = new List<Toggle>(panel.GetComponentsInChildren<Toggle>());
            foreach (var toggle in clearCheckbox)
            {
                toggle.isOn = false;
            }
                
        }
        //json = null;
        stats = new PlayerStats();
        Start();
    }
}
[System.Serializable]
public class PlayerStats
{
    public int bonusVit = 0;
    public int bonusStr = 0;
    public int bonusDex = 0;
    public int bonusInt = 0;
    public int bonusPen = 0;
    public int MaxPoint;
}