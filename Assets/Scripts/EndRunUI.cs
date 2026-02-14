using System;
using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EndRunUI : NetworkBehaviour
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
    
    private bool IsNgoRunning => NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;
    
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
        if (!IsNgoRunning)
        {
            enemiesCounterValue.text = SinglePlayerGameSummary.defeatedEnemies.ToString();
            expValue.text = SinglePlayerGameSummary.CollectedExp.ToString();
            
            TimeManager.Instance.StopTimer();
            TimeManager.Instance.ResetTimer();
        }
        else
        {
            var enemiesKilled = NetworkManager.Singleton.LocalClient.PlayerObject.GetComponent<PlayerNetStats>()
                .EnemiesKilled.Value;
            var xpCollected = NetworkManager.Singleton.LocalClient.PlayerObject.GetComponent<PlayerNetStats>()
                .CollectedXP.Value;
            
            enemiesCounterValue.text = enemiesKilled.ToString();
            expValue.text = xpCollected.ToString();
            
            TimeManager.Instance.ResetTimer();
        }
        
    }
    
    public void BackToMenu()
    {
        if (IsNgoRunning)
        {
            if (isDefeat && !NetworkManager.Singleton.IsHost) return;
            
            NetworkManager.Singleton.LocalClient.PlayerObject.GetComponent<PlayerNetStats>().ResetSessionStats();
            
            GameObject.Find("Controller").GetComponent<PauseMenuControls>().ReturnToMenu();

            return;
        }
        PlayerHealth.value = PlayerHealth.baseMaxValue;
        PlayerMana.value = PlayerMana.baseMaxValue;
        SinglePlayerGameSummary.CollectedExp = 0;
        SinglePlayerGameSummary.defeatedEnemies = 0;
    }
    public void ContinueButton()
    {
        if (IsNgoRunning)
        {
            // if (isDefeat)
            // {
            //     gameObject.SetActive(false);
            //     isDefeat = false;
            //     NetworkManager.Singleton.LocalClient.PlayerObject.GetComponent<PlayerNetStats>().ResetSessionStats();
            //     return;
            // }
            
            if (NetworkManager.Singleton.IsHost)
            {
                foreach (var player in NetworkManager.Singleton.ConnectedClients.Values)
                {
                    player.PlayerObject.GetComponent<PlayerNetStats>().ResetSessionStats();
                }
                NetworkManager.SceneManager.LoadScene("StartingLocation", LoadSceneMode.Single);
            }
            
            NetworkManager.Singleton.LocalClient.PlayerObject.GetComponent<PlayerNetStats>().ResetSessionStats();
            return;
        }
        PlayerHealth.value = PlayerHealth.baseMaxValue;
        PlayerMana.value = PlayerMana.baseMaxValue;
        SinglePlayerGameSummary.CollectedExp = 0;
        SinglePlayerGameSummary.defeatedEnemies = 0;
        saveManager.SaveAll();
        SceneManager.LoadScene(1);
    }

    public void CloseButton()
    {
        if (IsNgoRunning)
        {
            if (isDefeat)
            {
                gameObject.SetActive(false);
                isDefeat = false;
                NetworkManager.Singleton.LocalClient.PlayerObject.GetComponent<PlayerNetStats>().ResetSessionStats();
                return;
            }
        }
    }
    
    
}
