using Unity.Cinemachine;
using Unity.Netcode;
using UnityEngine;

public class InstantinateSingleplayer : MonoBehaviour
{
    public GameObject playerPrefab;
    void Awake()
    {
        bool ngoRunning = NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;

        GameObject player;
        
        if (!ngoRunning)
        {
            player = Instantiate(playerPrefab);
            player.name = "Player";
            
        }
        else
        {
            player = GameObject.Find("Player *");
        }
        
        GameObject.Find("CinemachineCamera").GetComponent<CinemachineCamera>().Target.TrackingTarget = player.transform;
    }
}
