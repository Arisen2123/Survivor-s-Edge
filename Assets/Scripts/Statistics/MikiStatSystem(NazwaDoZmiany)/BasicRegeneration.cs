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

    void Start()
    {
        lastManaRegenerationTime = Time.time;
        lastHealthRegenerationTime = Time.time;
    }

    void LateUpdate()
    {
        RegenerateHealth();
        RegenerateMana();
    }

    private void RegenerateMana()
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

    private void RegenerateHealth()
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
