using System.Linq;
using Unity.Cinemachine;
using Unity.Netcode;
using UnityEngine;

[RequireComponent(typeof(NetworkObject))]
public class MultiplayerSpectatorCamera : MonoBehaviour
{
    [SerializeField] private CinemachineCamera cam;

    private NetworkObject netObj;
    private bool spectating;

    private bool IsNgoRunning =>
        NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;

    private void Awake()
    {
        netObj = GetComponent<NetworkObject>();
    }

    private void EnsureCam()
    {
        if (cam == null)
            cam = Object.FindFirstObjectByType<CinemachineCamera>(FindObjectsInactive.Include);
    }

    public void EnterSpectator()
    {
        if (!IsNgoRunning || netObj == null || !netObj.IsOwner) return;

        spectating = true;
        EnsureCam();
        PickAndFollow();
    }

    public void ExitSpectator()
    {
        if (!IsNgoRunning || netObj == null || !netObj.IsOwner) return;

        spectating = false;
        EnsureCam();

        if (cam != null)
            cam.Target.TrackingTarget = transform;
    }

    private void Update()
    {
        if (!spectating) return;
        if (!IsNgoRunning || netObj == null || !netObj.IsOwner) return;

        EnsureCam();
        if (cam == null) return;

        var current = cam.Target.TrackingTarget;
        if (current == null)
        {
            PickAndFollow();
            return;
        }

        var life = current.GetComponentInParent<NetworkPlayerRespawn>();
        if (life == null || !life.IsAlive.Value)
            PickAndFollow();
    }

    private void PickAndFollow()
    {
        if (cam == null) return;

        var candidates = Object.FindObjectsByType<NetworkPlayerRespawn>(
                FindObjectsInactive.Exclude, FindObjectsSortMode.None)
            .Where(p =>
                p != null &&
                p.IsAlive.Value &&
                p.transform != transform)
            .ToList();

        cam.Target.TrackingTarget = candidates.Count > 0 ? candidates[0].transform : transform;
    }
}
