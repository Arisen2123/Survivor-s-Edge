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

    private SaveAllToFile saveManager;
    PlayerStats stats = new PlayerStats();
    private bool isInitialized = false;
    private int lastKnownAbilityPoints = -1;
    
    void Start()
    {
        saveManager = FindAnyObjectByType<SaveAllToFile>();
        if (saveManager == null)
        {
            Debug.LogError("SaveAllToFile not found!");
            return;
        }
    
        if (BaseStatistic == null)
        {
            Debug.LogError("BaseStatistic not assigned!");
            return;
        }
    
        InitializeStats();
    }
    
    void Update()
    {
        if (isInitialized && playerExperience != null)
        {
            if (lastKnownAbilityPoints != playerExperience.abilityPoints)
            {
                UpdateAvailablePointsDisplay();
                lastKnownAbilityPoints = playerExperience.abilityPoints;
            }
        }
    }
    
    void OnEnable()
    {
        if (isInitialized && playerExperience != null)
        {
            UpdateAvailablePointsDisplay();
        }
    }
    
    private void UpdateAvailablePointsDisplay()
    {
        int usedPoints = stats.MaxPoint;
        int availablePoints = playerExperience.abilityPoints;
        int remainingSlots = 13 - usedPoints;
        
        //int displayPoints = Mathf.Min(availablePoints, remainingSlots);
        //displayPoints = Mathf.Max(0, displayPoints);
        //AvailablePoint.text = displayPoints.ToString();
        AvailablePoint.text = availablePoints > 8 ? remainingSlots.ToString() : availablePoints.ToString();
    }

    private void InitializeStats()
    {
        var loadedStats = saveManager.LoadSpecificData<PlayerStats>("PlayerStats");
    
        if (loadedStats != null && loadedStats.MaxPoint > 0)
        {
            stats = loadedStats;
        }
        else
        {
            stats.bonusVit = 0;
            stats.bonusStr = 0;
            stats.bonusDex = 0;
            stats.bonusInt = 0;
            stats.bonusCrit = 0;
            stats.MaxPoint = 5;
        }
        
        StartStats[0] = BaseStatistic.baseVit + stats.bonusVit;
        StartStats[1] = BaseStatistic.baseStr + stats.bonusStr;
        StartStats[2] = BaseStatistic.baseDex + stats.bonusDex;
        StartStats[3] = BaseStatistic.baseInt + stats.bonusInt;
        StartStats[4] = BaseStatistic.BaseCrit + stats.bonusCrit;
    
        CurrentStatistics.baseVit = BaseStatistic.baseVit + stats.bonusVit;
        CurrentStatistics.baseStr = BaseStatistic.baseStr + stats.bonusStr;
        CurrentStatistics.baseDex = BaseStatistic.baseDex + stats.bonusDex;
        CurrentStatistics.baseInt = BaseStatistic.baseInt + stats.bonusInt;
        CurrentStatistics.BaseCrit = BaseStatistic.BaseCrit + stats.bonusCrit;
    
        UpdateUI();
        isInitialized = true;
    
        if (playerExperience != null)
        {
            lastKnownAbilityPoints = playerExperience.abilityPoints;
        }
    }

    private void UpdateUI()
    {
        int j = 0;
        foreach (var panel in Panels)
        {
            CheckboxStat = new List<Toggle>(panel.GetComponentsInChildren<Toggle>());
            
            foreach (var toggle in CheckboxStat)
            {
                toggle.isOn = false;
            }
            
            for (int i = 0; i < StartStats[j] && i < CheckboxStat.Count; i++)
            {
                CheckboxStat[i].isOn = true;
            }
            
            PercentStats = panel.transform.Find("percent").GetComponent<TMP_Text>();
            PercentStats.text = StartStats[j].ToString();
            j++;
        }
        
        UpdateAvailablePointsDisplay();
    }
    
    public void PlusStat(int PanelElement)
    {
        if (!isInitialized || playerExperience == null) return;
    
        CheckboxStat = new List<Toggle>(Panels[PanelElement].GetComponentsInChildren<Toggle>());
        var plus = CheckboxStat.FirstOrDefault(u => u.isOn == false);
    
        int currentAvailable = int.Parse(AvailablePoint.text);
        if (plus == null || stats.MaxPoint >= 13 || currentAvailable <= 0) return;
    
        plus.isOn = true;
        PercentStats = Panels[PanelElement].transform.Find("percent").GetComponent<TMP_Text>();
        PercentStats.text = (int.Parse(PercentStats.text) + 1).ToString();
    
        switch (PanelElement)
        {
            case 0:
                stats.bonusVit++;
                CurrentStatistics.baseVit++;
                StartStats[0]++;
                break;
            case 1:
                stats.bonusStr++;
                CurrentStatistics.baseStr++;
                StartStats[1]++;
                break;
            case 2:
                stats.bonusDex++;
                CurrentStatistics.baseDex++;
                StartStats[2]++;
                break;
            case 3:
                stats.bonusInt++;
                CurrentStatistics.baseInt++;
                StartStats[3]++;
                break;
            case 4:
                stats.bonusCrit++;
                CurrentStatistics.BaseCrit++;
                StartStats[4]++;
                break;
        }
    
        playerExperience.abilityPoints--;
        stats.MaxPoint++;
    
        UpdateAvailablePointsDisplay();
        lastKnownAbilityPoints = playerExperience.abilityPoints;
    }
    
    public void MinusStat(int PanelElement)
    {
        if (!isInitialized || playerExperience == null) return;
    
        CheckboxStat = new List<Toggle>(Panels[PanelElement].GetComponentsInChildren<Toggle>());
        var minus = CheckboxStat.LastOrDefault(u => u.isOn == true);
    
        if (minus == null || StartStats[PanelElement] <= 0) return;
    
        minus.isOn = false;
        PercentStats = Panels[PanelElement].transform.Find("percent").GetComponent<TMP_Text>();
        PercentStats.text = (int.Parse(PercentStats.text) - 1).ToString();
    
        switch (PanelElement)
        {
            case 0:
                stats.bonusVit--;
                CurrentStatistics.baseVit--;
                StartStats[0]--;
                break;
            case 1:
                stats.bonusStr--;
                CurrentStatistics.baseStr--;
                StartStats[1]--;
                break;
            case 2:
                stats.bonusDex--;
                CurrentStatistics.baseDex--;
                StartStats[2]--;
                break;
            case 3:
                stats.bonusInt--;
                CurrentStatistics.baseInt--;
                StartStats[3]--;
                break;
            case 4:
                stats.bonusCrit--;
                CurrentStatistics.BaseCrit--;
                StartStats[4]--;
                break;
        }
    
        playerExperience.abilityPoints++;
        stats.MaxPoint--;
    
        UpdateAvailablePointsDisplay();
        lastKnownAbilityPoints = playerExperience.abilityPoints;
    }

    public void SaveStats()
    {
        if (!isInitialized) return;
        saveManager.SaveSpecificData("PlayerStats", stats);
        StatsUpgadeUI.SetActive(false);
    }
    
    public void ResetStats()
    {
        if (!isInitialized || playerExperience == null) return;
    
        int bonusPoints = stats.bonusVit + stats.bonusStr + stats.bonusDex + stats.bonusInt + stats.bonusCrit;

        playerExperience.abilityPoints += bonusPoints;
    
        foreach (var panel in Panels)
        {
            var clearCheckbox = new List<Toggle>(panel.GetComponentsInChildren<Toggle>());
            foreach (var toggle in clearCheckbox)
            {
                toggle.isOn = false;
            }
        }
    
        stats = new PlayerStats();
        stats.MaxPoint = 5;
        saveManager.DeleteSpecificData("PlayerStats");
    
        InitializeStats();
        lastKnownAbilityPoints = playerExperience.abilityPoints;
    }
}

[System.Serializable]
public class PlayerStats
{
    public int bonusVit = 0;
    public int bonusStr = 0;
    public int bonusDex = 0;
    public int bonusInt = 0;
    public int bonusCrit = 0;
    public int MaxPoint = 5;
}