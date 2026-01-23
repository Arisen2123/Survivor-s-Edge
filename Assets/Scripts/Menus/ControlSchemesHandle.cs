using System;
using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class ControlSchemesHandle : MonoBehaviour
{
    [SerializeField] private GameObject player;
    [SerializeField] private GameObject controlsKeyboard;
    [SerializeField] private GameObject controlsMouse;
    [SerializeField] private TMP_Text text;
    [SerializeField] private Image previous;
    [SerializeField] private Image next;
    private string controlScheme;

    void Awake()
    {
        bool ngoRunning = NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;
        
        if (ngoRunning)
        {
            ChangeColors(previous, 20);
            ChangeColors(next, 20);
            return;
        }
        
        if (PlayerPrefs.GetString("ControlScheme") == String.Empty ||
            PlayerPrefs.GetString("ControlScheme") == null) return;
        
        controlScheme = PlayerPrefs.GetString("ControlScheme");
        
        if (controlScheme == "Keyboard")
        {
            controlsKeyboard.SetActive(true);
            controlsMouse.SetActive(false);
            
            ChangeColors(next,20);
            ChangeColors(previous,255);
        }
        else if (controlScheme == "Mouse")
        {
            controlsMouse.SetActive(true);
            controlsKeyboard.SetActive(false);
            
            ChangeColors(previous, 20);
            ChangeColors(next, 255);
        }
        text.text = controlScheme;
    }

    public void ChangeCurrentControlScheme(string scheme)
    {
        bool ngoRunning = NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;
        player = GameObject.Find("Player");
        
        if (!ngoRunning)
        {
            if (scheme == "Keyboard")
            {
                PlayerPrefs.SetString("ControlScheme", scheme);
                text.text = scheme;
                if (player != null)
                {
                    player.GetComponent<Movement>().enabled = true;
                    player.GetComponent<PlayerMouseControll>().enabled = false;
                    player.GetComponent<NavMeshAgent>().enabled = false;
                }
                controlsKeyboard.SetActive(true);
                controlsMouse.SetActive(false);
            
                ChangeColors(next,20);
                ChangeColors(previous,255);
            }

            if (scheme == "Mouse")
            {
                PlayerPrefs.SetString("ControlScheme", scheme);
                text.text = scheme;
                if (player != null)
                {
                    player.GetComponent<Movement>().enabled = false;
                    player.GetComponent<PlayerMouseControll>().enabled = true;
                    player.GetComponent<NavMeshAgent>().enabled = true;
                }
                controlsKeyboard.SetActive(false);
                controlsMouse.SetActive(true);
            
                ChangeColors(previous, 20);
                ChangeColors(next, 255);
            }
        }
        else
        {
            ChangeColors(previous, 20);
            ChangeColors(next, 20);
        }
    }

    private void ChangeColors(Image image, int alpha)
    {
        Color c = image.color;
        c.a = alpha/255f;
        image.color = c;
    }
}
