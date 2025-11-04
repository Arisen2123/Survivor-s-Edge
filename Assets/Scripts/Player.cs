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
        string m_MouseControlled = PlayerPrefs.GetString("ControlScheme");
        if (String.IsNullOrEmpty(m_MouseControlled))
        {
            Debug.LogError("Control scheme not found, setting default.");
            this.GetComponent<Movement>().enabled = true;
            this.GetComponent<NavMeshAgent>().enabled = false;
            return;
        }

        if (m_MouseControlled == "Mouse")
        {
            this.GetComponent<Movement>().enabled = false;
            this.GetComponent<PlayerMouseControll>().enabled = true;
            this.GetComponent<NavMeshAgent>().enabled = true;
        }
        else if (m_MouseControlled == "Keyboard")
        {
            this.GetComponent<Movement>().enabled = true;
            this.GetComponent<PlayerMouseControll>().enabled = false;
            this.GetComponent<NavMeshAgent>().enabled = false;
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
            playerExperience.value = (playerExperience.value + amount) - playerExperience.maxValue;
            if (playerExperience.level++ <= playerExperience.maxLevel)
            {
                playerExperience.level++;
            }
        }
    }
}
