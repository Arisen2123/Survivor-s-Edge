using System;
using Unity.Cinemachine;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.AI;

public class InstantinateSingleplayer : MonoBehaviour
{
    public GameObject hunter;
    public GameObject mage;
    private string controlScheme;
    void Awake()
    {
        bool ngoRunning = NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;

        GameObject player;
        
        if (!ngoRunning)
        {
            string className = PlayerPrefs.GetString("CurrentClass");
            if (className == "Hunter")
            {
                // player = Instantiate(hunter);
                // player.name = "Player";
                hunter.SetActive(true);
                player = hunter;
            }
            else
            {
                // player = Instantiate(mage);
                // player.name = "Player";
                mage.SetActive(true);
                player = mage;
            }
            
            if (PlayerPrefs.GetString("ControlScheme") == String.Empty ||
                PlayerPrefs.GetString("ControlScheme") == null) return;
        
            controlScheme = PlayerPrefs.GetString("ControlScheme");
            
            if (controlScheme == "Keyboard")
            {
                if (player != null)
                {
                    player.GetComponent<Movement>().enabled = true;
                    player.GetComponent<PlayerMouseControll>().enabled = false;
                    player.GetComponent<NavMeshAgent>().enabled = false;
                }
            }
            else if (controlScheme == "Mouse")
            {
                if (player != null)
                {
                    player.GetComponent<Movement>().enabled = false;
                    player.GetComponent<PlayerMouseControll>().enabled = true;
                    player.GetComponent<NavMeshAgent>().enabled = true;
                }
            }
            FindFirstObjectByType<CinemachineCamera>().Target.TrackingTarget = player.transform;
        }
    }
}
