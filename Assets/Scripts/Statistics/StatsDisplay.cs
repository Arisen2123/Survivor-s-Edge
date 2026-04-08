using System;
using TMPro;
using UnityEngine;

public class StatsDisplay : MonoBehaviour
{
    [SerializeField] private BaseStatistic stats;
    
    [SerializeField] private TMP_Text vitText;
    [SerializeField] private TMP_Text strText;
    [SerializeField] private TMP_Text dexText;
    [SerializeField] private TMP_Text intText;
    [SerializeField] private TMP_Text critText;

    private void OnEnable()
    {
        vitText.text = $"Vitality:\t   {stats.baseVit}";
        strText.text = $"Strength:\t   {stats.baseStr}";
        dexText.text = $"Dexterity:\t   {stats.baseDex}";
        intText.text = $"Intelligence:\t   {stats.baseInt}";
        critText.text = $"Crit Chance:\t   {stats.BaseCrit * 10}";
    }
}
