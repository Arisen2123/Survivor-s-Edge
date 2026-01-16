using System;
using System.Collections.Generic;
using Unity.Cinemachine;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CameraBinder : NetworkBehaviour
{
    [SerializeField] private CinemachineCamera cinemachineCam;

    public override void OnNetworkSpawn()
    {
        if (!IsOwner) return;
        
        BindCamera();

        if (NetworkManager.Singleton != null && NetworkManager.Singleton.SceneManager != null)
        {
            NetworkManager.Singleton.SceneManager.OnLoadEventCompleted += OnLoadEventCompleted;
        }
    }

    public override void OnNetworkDespawn()
    {
        if (NetworkManager.Singleton != null && NetworkManager.Singleton.SceneManager != null)
        {
            NetworkManager.Singleton.SceneManager.OnLoadEventCompleted -= OnLoadEventCompleted;
        }
    }
    
    private void OnLoadEventCompleted(string sceneName, LoadSceneMode mode,
        List<ulong> clientsCompleted, List<ulong> clientsTimedOut)
    {
        if (!IsOwner) return;

        cinemachineCam = null;
        
        BindCamera();
    }

    private void BindCamera()
    {
        if (cinemachineCam == null) cinemachineCam = FindFirstObjectByType<CinemachineCamera>();
            
        if (cinemachineCam != null) cinemachineCam.Target.TrackingTarget = transform;
    }
}
