using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EndRunUI : MonoBehaviour
{
    private SaveAllToFile saveManager;
    public GameSummary SinglePlayerGameSummary;
    [SerializeField] private PlayerResource PlayerHealth;
    [SerializeField] private PlayerResource PlayerMana;
    
    [SerializeField] private TMP_Text results;
    [SerializeField] private TMP_Text timeValue;
    [SerializeField] private TMP_Text enemiesCounterValue;
    [SerializeField] private TMP_Text expValue;

    public bool isDefeat;
    private void Awake()
    {
        saveManager = GameObject.Find("Controller").GetComponent<SaveAllToFile>();
    }

    public void OnEnable()
    {
        results.text = isDefeat ? "Defeat" : "Victory";
        float time = TimeManager.Instance.GetTime();
        int minutes = Mathf.FloorToInt(time / 60);
        int sec = Mathf.FloorToInt(time % 60);
        int milSec = Mathf.FloorToInt((time * 100) % 100);
        timeValue.text = $"{minutes:00}:{sec:00}:{milSec:00}";
        enemiesCounterValue.text = SinglePlayerGameSummary.defeatedEnemies.ToString();
        expValue.text = SinglePlayerGameSummary.CollectedExp.ToString();
        TimeManager.Instance.StopTimer();
        TimeManager.Instance.ResetTimer();
    }
    
    public void BackToMenu()
    {
        PlayerHealth.value = PlayerHealth.baseMaxValue;
        PlayerMana.value = PlayerMana.baseMaxValue;
        SinglePlayerGameSummary.CollectedExp = 0;
        SinglePlayerGameSummary.defeatedEnemies = 0;
    }
    public void ContinueButton()
    {
        PlayerHealth.value = PlayerHealth.baseMaxValue;
        PlayerMana.value = PlayerMana.baseMaxValue;
        SinglePlayerGameSummary.CollectedExp = 0;
        SinglePlayerGameSummary.defeatedEnemies = 0;
        saveManager.SaveAll();
        SceneManager.LoadScene(1);
    }
}
