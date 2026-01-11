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
        if (NetworkManager.Singleton == null || !NetworkManager.Singleton.IsListening) return;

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

    private void OnHealthChanged(float _, float __) => RefreshHealth();
    private void OnMaxHealthChanged(float _, float __) => RefreshHealth();
    private void OnManaChanged(float _, float __) => RefreshMana();
    private void OnMaxManaChanged(float _, float __) => RefreshMana();
    private void OnExperienceChanged(int _, int __) => RefreshExperience();
    private void OnMaxExperienceChanged(int _, int __) => RefreshExperience();

    private void RefreshAll()
    {
        RefreshMana();
        RefreshHealth();
        RefreshExperience();
        Invoke("RefreshAllDelayed", 0f);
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

        float mp = playerNetStats.Mana.Value;
        float max = Mathf.Max(1, playerNetStats.MaxMana.Value);

        if (manaMask != null) manaMask.fillAmount = (float)mp / max;
        if (manaText != null) manaText.text = $"{(int)mp} / {(int)max}";
    }

    private void RefreshHealth()
    {
        if (playerNetStats == null) return;
        
        float hp  = playerNetStats.Health.Value;
        float max = Mathf.Max(1, playerNetStats.MaxHealth.Value);
        
        if (healthMask != null) healthMask.fillAmount = hp / max;
        if (healthText != null) healthText.text = $"{(int)hp} / {(int)max}";
    }

    private void RefreshExperience()
    {
        if (playerNetStats == null) return;
        
        int exp = playerNetStats.Experience.Value;
        int max = Mathf.Max(1, playerNetStats.MaxExperience.Value);
        
        if (experienceMask != null) experienceMask.fillAmount = (float)exp / max;
        if (experienceText != null) experienceText.text = $"{(int)exp} / {(int)max}";
    }

}
