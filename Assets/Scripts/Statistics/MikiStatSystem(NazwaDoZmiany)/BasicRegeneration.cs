using Unity.Netcode;
using UnityEngine;

public class BasicRegeneration : NetworkBehaviour
{
    public float manaRegenRate;
    public float healthRegenRate;
    [SerializeField] private PlayerResource playerHealth;
    [SerializeField] private PlayerResource playerMana;
    [SerializeField] private float regenerationCooldown;
    private float lastManaRegenerationTime;
    private float lastHealthRegenerationTime;

    [SerializeField] private PlayerStatsFacade stats;
    
    private bool IsNgoRunnging => NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;

    void Start()
    {
        lastManaRegenerationTime = Time.time;
        lastHealthRegenerationTime = Time.time;
        stats = GetComponent<PlayerStatsFacade>();
    }

    void LateUpdate()
    {
        RegenerateHealth();
        RegenerateMana();
    }

    private void RegenerateMana()
    {
        if (Time.time - lastManaRegenerationTime > manaRegenRate)
        {
            if (stats == null) stats = GetComponent<PlayerStatsFacade>();
            stats.AddMana(manaRegenRate);
            lastManaRegenerationTime = Time.time;
            Debug.Log($"{gameObject.name}: Regenerated {manaRegenRate} Mana");
            
        }
    }

    private void RegenerateHealth()
    {
        if (Time.time - lastHealthRegenerationTime > regenerationCooldown)
        {
            if (stats == null) stats = GetComponent<PlayerStatsFacade>();
            
            stats.Heal(healthRegenRate);
            lastHealthRegenerationTime = Time.time;
            Debug.Log($"{gameObject.name}: Regenerated {healthRegenRate} Health");
            
        }
        
    }
}
