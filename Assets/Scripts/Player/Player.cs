using System;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public PlayerResource playerHealth;
    public PlayerResource playerMana;
    public PlayerExperience playerExperience;
    [HideInInspector] public ResourceLevel ResourceLevel;

    public ResourceLevel HUDPrefab;
    
    void Awake()
    {
        var netObj = GetComponent<NetworkObject>();
        bool ngoRunning = NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;
        
        if (String.IsNullOrEmpty(PlayerPrefs.GetString("ControlScheme")))
        {
            Debug.LogError("Control scheme not found, setting default.");
            PlayerPrefs.SetString("ControlScheme", "Keyboard");
            return;
        }

        if (ngoRunning)
        {
            string m_MouseControlled = PlayerPrefs.GetString("ControlScheme");
            // if (m_MouseControlled == "Mouse")
            // {
            //     GetComponent<Movement>().enabled = false;
            //     GetComponent<PlayerMouseControll>().enabled = true;
            //     GetComponent<NavMeshAgent>().enabled = true;
            // }
            // else if (m_MouseControlled == "Keyboard")
            // {
            //     GetComponent<Movement>().enabled = true;
            //     GetComponent<PlayerMouseControll>().enabled = false;
            //     GetComponent<NavMeshAgent>().enabled = false;
            // }
            if (NetworkManager.Singleton.IsServer)
            {
                GetComponent<Movement>().enabled = true;
                GetComponent<PlayerMouseControll>().enabled = false;
                GetComponent<NavMeshAgent>().enabled = false;
            }
            
            if (!netObj.IsOwner)
            {
                // GetComponent<PlayerMouseControll>().enabled = true;
            }
        }
        else
        {
            ResourceLevel = Instantiate(HUDPrefab);
            ResourceLevel.character = this;
        }
        
        
        
        if (String.IsNullOrEmpty(PlayerPrefs.GetString("AttackScheme")))
        {
            Debug.LogError("Attack scheme not found, setting default.");
            PlayerPrefs.SetString("AttackScheme", "Mouse");
            return;
        }

        string attackScheme = PlayerPrefs.GetString("AttackScheme");
        if (attackScheme == "Mouse")
        {
            GetComponent<MouseAttack>().enabled = true;
            GetComponent<AutoAttack>().enabled = false;
        }
        else if (attackScheme == "Auto")
        {
            GetComponent<MouseAttack>().enabled = false;
            GetComponent<AutoAttack>().enabled = true;
        }
    }

    public void AddHealth(float amount)
    {
        if ((int)(playerHealth.value + amount) <= playerHealth.maxValue)
        {
            playerHealth.value += amount;
        }
        else
        {
            playerHealth.value = playerHealth.maxValue;
        }
    }

    public void addMana(int amount)
    {
        if ((int)(playerMana.value + amount) <= playerMana.maxValue)
        {
            playerMana.value += amount; 
        }
        else
        {
            playerMana.value = playerMana.maxValue;
        }
    }

    public void addExperience(int amount)
    {
        playerExperience.value += amount;

        while (playerExperience.value >= playerExperience.maxValue &&
               playerExperience.level < playerExperience.maxLevel)
        {
            RaiseLevel();
        }

        if (playerExperience.level >= playerExperience.maxLevel)
        {
            playerExperience.value = Mathf.Min(playerExperience.maxValue, playerExperience.value);
        }
    }

    private void RaiseLevel()
    {
        int overflow = playerExperience.value - playerExperience.maxValue;

        playerExperience.level++;
        playerExperience.abilityPoints++;

        playerExperience.maxValue = (int)(playerExperience.maxValue * 1.2f);
        
        playerExperience.value = Mathf.Max(0, overflow);
    }
}
