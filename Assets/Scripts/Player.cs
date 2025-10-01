using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public PlayerResource playerHealth;
    public PlayerResource playerMana;
    public PlayerExperience playerExperience;
    ResourceLevel ResourceLevel;

    public ResourceLevel HUDPrefab;
    
    
    public InputActionAsset inputActionAsset;
    void Start()
    {
        ResourceLevel = Instantiate(HUDPrefab);
        ResourceLevel.character = this;
    }
    
    void Update()
    {
        
    }

    private void addHealth(int amount)
    {
        if (playerHealth.value + amount <= playerHealth.maxValue)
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
        if (playerMana.value + amount <= playerMana.maxValue)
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
