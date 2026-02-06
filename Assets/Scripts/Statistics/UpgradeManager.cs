using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using Unity.Netcode;
using UnityEngine.Rendering;

public class UpgradeManager : MonoBehaviour
{
    public PlayerExperience playerExperience;
    
    [SerializeField] private List<Transform> Panels;
    [SerializeField] private BaseStatistic BaseStatistic;
    [SerializeField] private BaseStatistic CurrentStatistics;
    [SerializeField] private GameObject StatsUpgadeUI;
    [SerializeField] private TMP_Text AvailablePoint;
    
    private List<int> StartStats = Enumerable.Repeat(0, 5).ToList();
    private List<Toggle> CheckboxStat;
    private TMP_Text PercentStats;

    private SaveAllToFile saveManager;
    PlayerStats stats = new PlayerStats();
    private bool isInitialized = false;
    private int lastKnownAbilityPoints = -1;

    private PlayerNetStats netStats;
    private PlayerNetStatUpgrades netStatUpgrades;

    private bool mpHooked;
    private readonly int[] mpSpentPerStat = new int[5];
    private bool mpUiDirty;

    private bool IsNgoRunning => NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;
    
    void Start()
    {
        if (IsNgoRunning)
        {
            InitializeStats();
            return;
        }
        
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
        if (!isInitialized) return;
        if (!IsNgoRunning)
        {
            if (playerExperience != null && lastKnownAbilityPoints != playerExperience.abilityPoints)
            {
                UpdateAvailablePointsDisplay_Singleplayer();
                lastKnownAbilityPoints = playerExperience.abilityPoints;
            }
        }
        else
        {
            TryBindMultiplayer();

            if (mpUiDirty)
            {
                mpUiDirty = false;
                RefreshMultiplayerUiFromNetwork();
            }
            
            if (netStats != null && lastKnownAbilityPoints != netStats.AbilityPoints.Value)
            {
                lastKnownAbilityPoints = netStats.AbilityPoints.Value;
            }
        }
        
    }
    
    void OnEnable()
    {
        if (!isInitialized) return;

        if (!IsNgoRunning)
        {
            UpdateAvailablePointsDisplay_Singleplayer();
        }
        else
        {
            TryBindMultiplayer();
            mpUiDirty = true;
        }
    }

    void OnDisable()
    {
        if (!IsNgoRunning) return;
        if (!mpHooked) return;

        if (netStats != null) netStats.AbilityPoints.OnValueChanged -= OnMpAnyValueChanged;

        if (netStatUpgrades != null)
        {
            netStatUpgrades.SpentPoints.OnValueChanged -= OnMpAnyValueChanged;
            netStatUpgrades.BonusVit.OnValueChanged -= OnMpAnyValueChanged;
            netStatUpgrades.BonusStr.OnValueChanged -= OnMpAnyValueChanged;
            netStatUpgrades.BonusDex.OnValueChanged -= OnMpAnyValueChanged;
            netStatUpgrades.BonusInt.OnValueChanged -= OnMpAnyValueChanged;
            netStatUpgrades.BonusCrit.OnValueChanged -= OnMpAnyValueChanged;
        }

        mpHooked = false;
        netStats = null;
        netStatUpgrades = null;
    }

    private void TryBindMultiplayer()
    {
        if (netStats != null && netStatUpgrades != null) return;
        if (NetworkManager.Singleton == null) return;
        if (NetworkManager.Singleton.LocalClient == null) return;
        if (NetworkManager.Singleton.LocalClient.PlayerObject == null) return;

        var po = NetworkManager.Singleton.LocalClient.PlayerObject;
        netStats = po.GetComponent<PlayerNetStats>();
        netStatUpgrades = po.GetComponent<PlayerNetStatUpgrades>();

        if (netStatUpgrades == null || netStats == null) return;
        
        if (mpHooked) return;
        mpHooked = true;
        
        netStats.AbilityPoints.OnValueChanged += OnMpAnyValueChanged;

        netStatUpgrades.SpentPoints.OnValueChanged += OnMpAnyValueChanged;
        netStatUpgrades.BonusVit.OnValueChanged += OnMpAnyValueChanged;
        netStatUpgrades.BonusStr.OnValueChanged += OnMpAnyValueChanged;
        netStatUpgrades.BonusDex.OnValueChanged += OnMpAnyValueChanged;
        netStatUpgrades.BonusInt.OnValueChanged += OnMpAnyValueChanged;
        netStatUpgrades.BonusCrit.OnValueChanged += OnMpAnyValueChanged;

        mpUiDirty = true;
    }

    private void OnMpAnyValueChanged(int oldValue, int newValue)
    {
        mpUiDirty = true;
    }

    private void RefreshMultiplayerUiFromNetwork()
    {
        if (netStats == null || netStatUpgrades == null) return;
        
        UpdateAvailablePointsDisplay_Multiplayer();

        mpSpentPerStat[0] = netStatUpgrades.BonusVit.Value;
        mpSpentPerStat[1] = netStatUpgrades.BonusStr.Value;
        mpSpentPerStat[2] = netStatUpgrades.BonusDex.Value;
        mpSpentPerStat[3] = netStatUpgrades.BonusInt.Value;
        mpSpentPerStat[4] = netStatUpgrades.BonusCrit.Value;

        for (int j = 0; j < Panels.Count & j < 5; j++)
        {
            var panel = Panels[j];
            var toggles = new List<Toggle>(panel.GetComponentsInChildren<Toggle>(true));

            foreach (var toggle in toggles)
            {
                toggle.isOn = false;
            }

            int onCount = Mathf.Clamp(mpSpentPerStat[j], 0, toggles.Count);
            for (int i = 0; i < onCount; i++)
            {
                toggles[i].isOn = true;
            }

            var percentText = panel.transform.Find("percent").GetComponent<TMP_Text>();
            if (percentText != null) percentText.text = mpSpentPerStat[j].ToString();
        }
    }
    
    private void UpdateAvailablePointsDisplay_Singleplayer()
    {
        int usedPoints = stats.MaxPoint;
        int availablePoints = playerExperience != null ? playerExperience.abilityPoints : 0;
        int remainingSlots = 13 - usedPoints;

        // int displayPoints = Mathf.Clamp(Mathf.Min(availablePoints, remainingSlots), 0, remainingSlots);
        
        // int displayPoints = Mathf.Min(availablePoints, remainingSlots);
        // displayPoints = Mathf.Max(0, displayPoints);
        // AvailablePoint.text = displayPoints.ToString();
        
        AvailablePoint.text = availablePoints > 8 ? remainingSlots.ToString() : availablePoints.ToString();
    }

    private void UpdateAvailablePointsDisplay_Multiplayer()
    {
        if (netStats == null || netStatUpgrades == null) return;

        int availablePoints = netStats.AbilityPoints.Value;
        int usedPoints = netStatUpgrades.SpentPoints.Value;

        int remainingSlots = PlayerNetStatUpgrades.MaxTotalSpent - usedPoints;
        remainingSlots = Mathf.Max(0, remainingSlots);

        int displayPoints = Mathf.Min(availablePoints, remainingSlots);
        displayPoints = Mathf.Max(0, displayPoints);

        AvailablePoint.text = (availablePoints > 8 ? remainingSlots : displayPoints).ToString();
    }

    private void InitializeStats()
    {
        if (!IsNgoRunning)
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
        }
        else
        {
            stats = new PlayerStats
            {
                bonusVit = 0, 
                bonusStr = 0, 
                bonusDex = 0, 
                bonusInt = 0, 
                bonusCrit = 0, 
                MaxPoint = 5
            };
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

        if (IsNgoRunning)
        {
            UpdateAvailablePointsDisplay_Multiplayer();
        }
        else
        {
            UpdateAvailablePointsDisplay_Singleplayer();
        }
    }
    
    
    
    public void PlusStat(int PanelElement)
    {
        if (!isInitialized) return;

        if (!IsNgoRunning)
        {
            if (playerExperience == null) return;
            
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
    
            UpdateAvailablePointsDisplay_Singleplayer();
            lastKnownAbilityPoints = playerExperience.abilityPoints;
        }
        else
        {
            TryBindMultiplayer();
            if (netStatUpgrades == null) return;
            netStatUpgrades.RequestChangeStatServerRpc(PanelElement, 1);
            UpdateAvailablePointsDisplay_Multiplayer();
        }
       
    }
    
    public void MinusStat(int PanelElement)
    {
        Debug.Log("MinusStat");
        if (!isInitialized) return;
        if (!IsNgoRunning)
        {
            if (playerExperience == null) return;
            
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
    
            UpdateAvailablePointsDisplay_Singleplayer();
            lastKnownAbilityPoints = playerExperience.abilityPoints;
        }
        else
        {
            TryBindMultiplayer();
            if (netStatUpgrades == null) return;
            
            netStatUpgrades.RequestChangeStatServerRpc(PanelElement, -1);
            UpdateAvailablePointsDisplay_Multiplayer();
        }
    
        
    }

    public void SaveStats()
    {
        if (!isInitialized) return;
        if (!IsNgoRunning)
        {
            saveManager.SaveSpecificData("PlayerStats", stats);
        }
        
        StatsUpgadeUI.SetActive(false);
    }
    
    public void ResetStats()
    {
        if (!isInitialized) return;

        if (!IsNgoRunning)
        {
            if (playerExperience == null) return;
            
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
        else
        {
            TryBindMultiplayer();
            if (netStatUpgrades == null || netStats == null) return;
            
            netStatUpgrades.ResetAllServerRpc();

            foreach (var panel in Panels)
            {
                var clearCheckbox = new List<Toggle>(panel.GetComponentsInChildren<Toggle>());
                foreach (var toggle in clearCheckbox) toggle.isOn = false;
            }
            
            stats = new PlayerStats { MaxPoint = 5 };
            lastKnownAbilityPoints = netStats.AbilityPoints.Value;
            mpUiDirty = true;
        }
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