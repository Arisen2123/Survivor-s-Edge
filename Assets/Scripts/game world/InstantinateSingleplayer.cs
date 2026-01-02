using System;
using Unity.Cinemachine;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.AI;

public class InstantinateSingleplayer : MonoBehaviour
{
    public GameObject hunterPrefab;
    public GameObject magePrefab;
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
                player = Instantiate(hunterPrefab);
                player.name = "Player";
            }
            else
            {
                player = Instantiate(magePrefab);
                player.name = "Player";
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
        }
        else
        {
            player = GameObject.Find("Player *");
        }
        
        FindFirstObjectByType<CinemachineCamera>().Target.TrackingTarget = player.transform;
    }
}
