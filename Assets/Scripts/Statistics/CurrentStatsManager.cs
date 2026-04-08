using System;
using System.IO;
using UnityEngine;

public class CurrentStatsManager : MonoBehaviour
{
    [SerializeField] private BaseStatistic CurrentStatistics;
    [SerializeField] private BaseStatistic BaseStatistic;
    private PlayerStats stats;
    private void Awake()
    {
        string path = Application.persistentDataPath + $"/{CurrentStatistics.characterStats.ToString()}.json";
        if (!File.Exists(path))
        {
            CurrentStatistics.baseVit = BaseStatistic.baseVit;
            CurrentStatistics.baseStr = BaseStatistic.baseStr;
            CurrentStatistics.baseDex = BaseStatistic.baseDex;
            CurrentStatistics.baseInt = BaseStatistic.baseInt;
            CurrentStatistics.BaseCrit = BaseStatistic.BaseCrit;
        }
        else
        {
            string json = File.ReadAllText(path);
            stats = JsonUtility.FromJson<PlayerStats>(json);
            CurrentStatistics.baseVit = stats.bonusVit;
            CurrentStatistics.baseStr = stats.bonusStr;
            CurrentStatistics.baseDex = stats.bonusDex;
            CurrentStatistics.baseInt = stats.bonusInt;
            CurrentStatistics.BaseCrit = stats.bonusCrit;
        }
    }
}
