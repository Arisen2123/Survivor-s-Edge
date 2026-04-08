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
    
    void Update()
    {
        if (character != null)
        {
            healthMask.fillAmount = Health.value / Health.maxValue;
            healthText.text = (int)Health.value + " / " + Health.maxValue;
            manaMask.fillAmount = Mana.value / Mana.maxValue;
            manaText.text = (int)Mana.value + " / " + Mana.maxValue;
            experienceMask.fillAmount = (float)Experience.value / Experience.maxValue;
            experienceText.text = Experience.value + " / " + Experience.maxValue;
        }
    }
}
