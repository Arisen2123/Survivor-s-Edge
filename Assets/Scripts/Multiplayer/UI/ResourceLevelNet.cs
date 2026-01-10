using System;
using System.Dynamic;
using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class ResourceLevelNet : MonoBehaviour
{
    [Header("UI")] [SerializeField] private Image healthMask;
    [SerializeField] private TextMeshProUGUI healthText;
    [SerializeField] private Image manaMask;
    [SerializeField] private TextMeshProUGUI manaText;
    [SerializeField] private Image experienceMask;
    [SerializeField] private TextMeshProUGUI experienceText;

    private PlayerNetStats playerNetStats;

    private void OnEnable()
    {
        TryBindLocalPlayer();
    }

    private void OnDisable()
    {
        Unbind();
    }

    public void TryBindLocalPlayer()
    {
        Debug.Log("TryBindLocalPlayer");
        if (NetworkManager.Singleton == null || !NetworkManager.Singleton.IsListening) return;
        Debug.Log("TryBindLocalPlayer has started");

        var localClient = NetworkManager.Singleton.LocalClient;
        if (localClient == null || localClient.PlayerObject == null)
        {
            Invoke(nameof(TryBindLocalPlayer), 0f);
            return;
        }

        playerNetStats = localClient.PlayerObject.GetComponent<PlayerNetStats>();
        if (playerNetStats == null)
        {
            Debug.LogError("ResourceLevelNet: PlayerNetStats missing on local player.");
            return;
        }

        playerNetStats.Health.OnValueChanged += OnHealthChanged;
        playerNetStats.MaxHealth.OnValueChanged += OnMaxHealthChanged;
        playerNetStats.Mana.OnValueChanged += OnManaChanged;
        playerNetStats.MaxMana.OnValueChanged += OnMaxManaChanged;
        playerNetStats.Experience.OnValueChanged += OnExperienceChanged;
        playerNetStats.MaxExperience.OnValueChanged += OnMaxExperienceChanged;

        RefreshAll();
    }

    private void Unbind()
    {
        if (playerNetStats == null) return;

        playerNetStats.Health.OnValueChanged -= OnHealthChanged;
        playerNetStats.MaxHealth.OnValueChanged -= OnMaxHealthChanged;
        playerNetStats.Mana.OnValueChanged -= OnManaChanged;
        playerNetStats.MaxMana.OnValueChanged -= OnMaxManaChanged;
        playerNetStats.Experience.OnValueChanged -= OnExperienceChanged;
        playerNetStats.MaxExperience.OnValueChanged -= OnMaxExperienceChanged;

        playerNetStats = null;
    }

    public void BindTo(PlayerNetStats stats)
    {
        playerNetStats = stats;
    }

    private void OnHealthChanged(int _, int __) => RefreshHealth();
    private void OnMaxHealthChanged(int _, int __) => RefreshHealth();
    private void OnManaChanged(int _, int __) => RefreshMana();
    private void OnMaxManaChanged(int _, int __) => RefreshMana();
    private void OnExperienceChanged(int _, int __) => RefreshExperience();
    private void OnMaxExperienceChanged(int _, int __) => RefreshExperience();

    private void RefreshAll()
    {
        RefreshMana();
        RefreshHealth();
        RefreshExperience();
        Invoke("RefreshAll", 0f);
    }

    private void RefreshAllDelayed()
    {
        RefreshMana();
        RefreshHealth();
        RefreshExperience();
    }

    private void RefreshMana()
    {
        if (playerNetStats == null) return;

        int mp = playerNetStats.Mana.Value;
        int max = Mathf.Max(1, playerNetStats.MaxMana.Value);

        if (manaMask != null) manaMask.fillAmount = (float)mp / max;
        if (manaText != null) manaText.text = $"{mp} / {max}";
    }

    private void RefreshHealth()
    {
        if (playerNetStats == null) return;
        
        int hp  = playerNetStats.Health.Value;
        int max = Mathf.Max(1, playerNetStats.MaxHealth.Value);
        
        Debug.Log($"{hp} / {max}");
        
        if (healthMask != null) healthMask.fillAmount = (float)hp / max;
        if (healthText != null) healthText.text = $"{hp} / {max}";
    }

    private void RefreshExperience()
    {
        if (playerNetStats == null) return;
        
        int exp = playerNetStats.Experience.Value;
        int max = Mathf.Max(1, playerNetStats.MaxExperience.Value);
        
        Debug.Log($"{exp} / {max}");
        
        if (experienceMask != null) experienceMask.fillAmount = (float)exp / max;
        if (experienceText != null) experienceText.text = $"{exp} / {max}";
    }

}
