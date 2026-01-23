using System;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class AttackSchemeHandle : MonoBehaviour
{
    [SerializeField] private GameObject player;
    [SerializeField] private TMP_Text text;
    [SerializeField] private Image previous;
    [SerializeField] private Image next;
    private string attackScheme;

    void Awake()
    {
        if (PlayerPrefs.GetString("AttackScheme") == String.Empty ||
            PlayerPrefs.GetString("AttackScheme") == null) return;
        
        attackScheme = PlayerPrefs.GetString("AttackScheme");
        
        if (attackScheme == "Auto")
        {
            
            ChangeColors(previous, 20);
            ChangeColors(next, 255);
        }
        else if (attackScheme == "Mouse")
        {
            ChangeColors(next,20);
            ChangeColors(previous,255);
        }
        text.text = attackScheme;
    }

    public void ChangeCurrentAttackScheme(string scheme)
    {
        player = GameObject.FindGameObjectWithTag("Hunter");
        if (player == null) player = GameObject.FindGameObjectWithTag("Mage");
        if (scheme == "Auto")
        {
            PlayerPrefs.SetString("AttackScheme", scheme);
            text.text = scheme;
            if (player != null)
            {
                player.GetComponent<AutoAttack>().enabled = true;
                player.GetComponent<MouseAttack>().enabled = false;
            }
            
            ChangeColors(previous, 20);
            ChangeColors(next, 255);
        }

        if (scheme == "Mouse")
        {
            PlayerPrefs.SetString("AttackScheme", scheme);
            text.text = scheme;
            if (player != null)
            {
                player.GetComponent<AutoAttack>().enabled = false;
                player.GetComponent<MouseAttack>().enabled = true;
            }
            
            ChangeColors(next,20);
            ChangeColors(previous,255);
        }
    }

    private void ChangeColors(Image image, int alpha)
    {
        Color c = image.color;
        c.a = alpha/255f;
        image.color = c;
    }
}
