using Unity.Cinemachine;
using Unity.Netcode;
using UnityEngine;

public class CameraBinder : NetworkBehaviour
{
    [SerializeField] private CinemachineCamera cinemachineCam; // scene camera reference

    public override void OnNetworkSpawn()
    {
        if (!IsOwner) return;

        if (cinemachineCam == null)
            cinemachineCam = FindFirstObjectByType<CinemachineCamera>();

        cinemachineCam.Target.TrackingTarget = transform;
    }
}
