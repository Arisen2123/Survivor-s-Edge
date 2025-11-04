using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ResourceLevel : MonoBehaviour
{
    public PlayerResource Mana;
    public PlayerResource Health;
    public PlayerExperience Experience;

    [HideInInspector] public Player character;
    
    public Image healthMask;
    public TextMeshProUGUI healthText;
    
    public Image manaMask;
    public TextMeshProUGUI manaText;
    
    public Image experienceMask;
    public TextMeshProUGUI experienceText;

    float maxHealth;
    float maxMana;
    float maxExperience;
    void Start()
    {
        maxHealth = Health.maxValue;
        maxMana = Mana.maxValue;
        maxExperience = Experience.maxValue;
    }
    void Update()
    {
        if (character != null)
        {
            
        }
        healthMask.fillAmount = Health.value / maxHealth;
        healthText.text = (int)Health.value + " / " + Health.maxValue;
        manaMask.fillAmount = Mana.value / maxMana;
        manaText.text = (int)Mana.value + " / " + Mana.maxValue;
        experienceMask.fillAmount = Experience.value / maxExperience;
        experienceText.text = Experience.value + " / " + Experience.maxValue;
        
    }
}
