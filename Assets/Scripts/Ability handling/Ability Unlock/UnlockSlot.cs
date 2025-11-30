using System;
using UnityEngine;
using UnityEngine.UI;

public class UnlockSlot : MonoBehaviour
{
    [HideInInspector] public Image unlockMask;
    public Ability ability;
    public GlobalAbilities mageAbilities;
    public GlobalAbilities hunterAbilities;
    private Image icon;
    private String currentClass;
    void Start()
    {
        if (ability == null) return;
        foreach (Image img in gameObject.GetComponentsInChildren<Image>(true))
        {
            if (img.gameObject.name == "Icon")
            {
                icon = img;
            }
            else if (img.gameObject.name == "UnlockedMask")
            {
                unlockMask = img;
            }
        }

        if (icon == null) return;
        icon.gameObject.SetActive(true);
        ability.SetIcon(icon);

        
        currentClass = PlayerPrefs.GetString("CurrentClass");
    }

    void Update()
    {
        if (currentClass == "Mage")
        {
            if (mageAbilities == null) return;
            if (mageAbilities.unlockedAbilities.Contains(ability))
            {
                unlockMask.gameObject.SetActive(true);
            }
            else
            {
                unlockMask.gameObject.SetActive(false);
            }
        }
        else if (currentClass == "Hunter")
        {
            if (hunterAbilities == null) return;
            if (hunterAbilities.unlockedAbilities.Contains(ability))
            {
                unlockMask.gameObject.SetActive(true);
            }
            else
            {
                unlockMask.gameObject.SetActive(false);
            }
        }
    }
}
