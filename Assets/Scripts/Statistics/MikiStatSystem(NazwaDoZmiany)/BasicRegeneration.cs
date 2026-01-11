using Unity.Netcode;
using UnityEngine;

public class BasicRegeneration : MonoBehaviour
{
    public float manaRegenRate;
    public float healthRegenRate;
    [SerializeField] private PlayerResource playerHealth;
    [SerializeField] private PlayerResource playerMana;
    [SerializeField] private float regenerationCooldown;
    private float lastManaRegenerationTime;
    private float lastHealthRegenerationTime;

    private PlayerNetStats netStats;
    private bool IsNgoRunnging => NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;

    void Start()
    {
        lastManaRegenerationTime = Time.time;
        lastHealthRegenerationTime = Time.time;
        netStats = NetworkManager.Singleton.LocalClient?.PlayerObject.GetComponent<PlayerNetStats>();
    }

    void LateUpdate()
    {
        RegenerateHealth();
        RegenerateMana();
    }

    private void RegenerateMana()
    {
        if (IsNgoRunnging)
        {
            if (Time.time - lastManaRegenerationTime > manaRegenRate)
            {
                if (netStats == null) netStats = NetworkManager.Singleton.LocalClient?.PlayerObject.GetComponent<PlayerNetStats>();
                
                netStats.ServerAddMana(manaRegenRate);
                lastManaRegenerationTime = Time.time;
            }
        }
        else
        {
            if (Time.time - lastManaRegenerationTime > regenerationCooldown)
            {
                if (playerMana.value + manaRegenRate <= playerMana.maxValue)
                {
                    playerMana.value += manaRegenRate;
                }
                else
                {
                    playerMana.value = playerMana.maxValue;
                }
                lastManaRegenerationTime = Time.time;
            }
        }
        
    }

    private void RegenerateHealth()
    {
        if (IsNgoRunnging)
        {
            if (Time.time - lastHealthRegenerationTime > regenerationCooldown)
            {
                if (netStats == null) netStats = NetworkManager.Singleton.LocalClient?.PlayerObject.GetComponent<PlayerNetStats>();
                
                netStats.ServerHeal(healthRegenRate);
                lastHealthRegenerationTime = Time.time;
            }
        }
        else
        {
            if (Time.time - lastHealthRegenerationTime > regenerationCooldown)
            {
                if (playerHealth.value + healthRegenRate <= playerHealth.maxValue)
                {
                    playerHealth.value += healthRegenRate;
                }
                else
                {
                    playerHealth.value = playerHealth.maxValue;
                }
                lastHealthRegenerationTime = Time.time;
            }
        }
    }
}
