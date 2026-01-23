using System;
using Unity.Netcode;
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
    
    private PlayerNetUnlocks netUnlocks;

    private bool IsNgoRunning => NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;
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


        if (icon != null)
        {
            icon.gameObject.SetActive(true);
            ability.SetIcon(icon);
        }
        
        currentClass = PlayerPrefs.GetString("CurrentClass");

        if (IsNgoRunning)
        {
            var po = NetworkManager.Singleton.LocalClient?.PlayerObject;
            if (po != null) netUnlocks = po.GetComponent<PlayerNetUnlocks>();
        }
    }

    void Update()
    {
        if (unlockMask == null || ability == null) return;

        if (!IsNgoRunning)
        {
            if (currentClass == "Mage" && mageAbilities != null)
            {
                if (mageAbilities.unlockedAbilities.Contains(ability))
                {
                    unlockMask.gameObject.SetActive(true);
                }
                else
                {
                    unlockMask.gameObject.SetActive(false);
                }
            }
            else if (currentClass == "Hunter" && hunterAbilities != null)
            {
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
        else
        {
            bool unlocked = netUnlocks != null && netUnlocks.HasUnlocked(ability.abilityId);
            unlockMask.gameObject.SetActive(unlocked);
        }
        
    }
}
