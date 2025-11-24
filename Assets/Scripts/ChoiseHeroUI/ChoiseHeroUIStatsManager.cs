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
    [SerializeField] private BaseStatistic BaseStatistic;
    private PlayerStats stats;

    private void Awake()
    {
        GetStatsClass("Hunter");
    }

    public void GetStatsClass(string className)
    {
        string path = Application.persistentDataPath + $"/{className}.json";
        if (!File.Exists(path))
        {
            Vit.text = $"Vitality {BaseStatistic.baseVit}";
            Str.text = $"Strenght {BaseStatistic.baseStr}";
            Dex.text = $"Dexterity {BaseStatistic.baseDex}";
            Int.text = $"Inteligent {BaseStatistic.baseInt}";
            Pen.text = $"Penetration {BaseStatistic.BasePen}";
        }
        else
        {
            string json = File.ReadAllText(path);
            stats = JsonUtility.FromJson<PlayerStats>(json);
            Vit.text = $"Vitality {stats.bonusVit}";
            Str.text = $"Strenght {stats.bonusStr}";
            Dex.text = $"Dexterity {stats.bonusDex}";
            Int.text = $"Inteligent {stats.bonusInt}";
            Pen.text = $"Penetration {stats.bonusPen}";
        }
    }
}
