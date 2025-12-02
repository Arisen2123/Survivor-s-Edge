using System;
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
    
    
    public InputActionAsset inputActionAsset;
    private void OnEnable()
    {
        inputActionAsset.FindActionMap("Player").Enable();
    }

    private void OnDisable()
    {
        inputActionAsset.FindActionMap("Player").Disable();
    }

    void Awake()
    {
        if (String.IsNullOrEmpty(PlayerPrefs.GetString("ControlScheme")))
        {
            Debug.LogError("Control scheme not found, setting default.");
            PlayerPrefs.SetString("ControlScheme", "Keyboard");
            return;
        }
        
        string m_MouseControlled = PlayerPrefs.GetString("ControlScheme");
        if (m_MouseControlled == "Mouse")
        {
            GetComponent<Movement>().enabled = false;
            GetComponent<PlayerMouseControll>().enabled = true;
            GetComponent<NavMeshAgent>().enabled = true;
        }
        else if (m_MouseControlled == "Keyboard")
        {
            GetComponent<Movement>().enabled = true;
            GetComponent<PlayerMouseControll>().enabled = false;
            GetComponent<NavMeshAgent>().enabled = false;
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
        
        ResourceLevel = Instantiate(HUDPrefab);
        ResourceLevel.character = this;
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

    private void addMana(int amount)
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

    private void addExperience(int amount)
    {
        if (playerExperience.value + amount <= playerExperience.maxValue)
        {
            playerExperience.value += amount;
        }
        else
        {
            if (playerExperience.level+1 <= playerExperience.maxLevel)
            {
                playerExperience.value = (playerExperience.value + amount) - playerExperience.maxValue;
                playerExperience.maxValue = (int)(playerExperience.maxValue * 1.2f);
                playerExperience.level++;
                playerExperience.abilityPoints++;
            }
        }
    }
}
