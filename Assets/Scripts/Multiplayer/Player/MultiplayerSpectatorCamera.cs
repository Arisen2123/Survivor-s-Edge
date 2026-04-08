using System.Collections.Generic;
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
    
    private readonly List<NetworkPlayerRespawn> cached = new();
    private int index;
    
    public NetworkPlayerRespawn CurrentTarget { get; private set; }

    private bool IsNgoRunning =>
        NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;

    private void Awake()
    {
        netObj = GetComponent<NetworkObject>();
    }

    private void EnsureCam()
    {
        if (cam == null)
            cam = FindFirstObjectByType<CinemachineCamera>(FindObjectsInactive.Include);
    }

    public void EnterSpectator()
    {
        if (!IsNgoRunning || netObj == null || !netObj.IsOwner) return;

        spectating = true;
        EnsureCam();
        RefreshList(keepCurrentIfPossible: true);
        FollowIndexOrSelf();
    }

    public void ExitSpectator()
    {
        if (!IsNgoRunning || netObj == null || !netObj.IsOwner) return;

        spectating = false;
        EnsureCam();

        if (cam != null)
            cam.Target.TrackingTarget = transform;
    }
    
    public void SpectateNext()
    {
        if (!spectating) return;
        RefreshList(keepCurrentIfPossible: true);
        if (cached.Count == 0) { FollowSelf(); return; }

        index = (index + 1) % cached.Count;
        FollowIndexOrSelf();
    }

    public void SpectatePrev()
    {
        if (!spectating) return;
        RefreshList(keepCurrentIfPossible: true);
        if (cached.Count == 0) { FollowSelf(); return; }

        index = (index - 1 + cached.Count) % cached.Count;
        FollowIndexOrSelf();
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
            
            RefreshList(false);
            FollowIndexOrSelf();
            return;
        }

        var life = current.GetComponentInParent<NetworkPlayerRespawn>();
        if (life == null || !life.IsAlive.Value)
        {
            RefreshList(false);
            FollowIndexOrSelf();
        }
            
    }
    
    private void RefreshList(bool keepCurrentIfPossible)
    {
        cached.Clear();

        var all = Object.FindObjectsByType<NetworkPlayerRespawn>(
            FindObjectsInactive.Exclude, FindObjectsSortMode.None);

        foreach (var p in all)
        {
            if (p == null) continue;
            if (!p.IsAlive.Value) continue;
            if (p.transform == transform) continue;
            cached.Add(p);
        }

        if (cached.Count == 0)
        {
            index = 0;
            return;
        }

        index = Mathf.Clamp(index, 0, cached.Count - 1);

        if (!keepCurrentIfPossible || cam == null) return;

        var current = cam.Target.TrackingTarget;
        if (current == null) return;

        // Keep current target if it is still in list
        for (int i = 0; i < cached.Count; i++)
        {
            if (cached[i] != null && cached[i].transform == current)
            {
                index = i;
                return;
            }
        }
    }

    private void FollowIndexOrSelf()
    {
        EnsureCam();
        if (cam == null) return;

        if (cached.Count == 0 || index < 0 || index >= cached.Count || cached[index] == null)
        {
            FollowSelf();
            return;
        }

        SetTarget(cached[index]);
    }

    private void FollowSelf()
    {
        if (cam != null) SetTarget(GetComponent<NetworkPlayerRespawn>());
    }
    
    private void SetTarget(NetworkPlayerRespawn t)
    {
        CurrentTarget = t;

        EnsureCam();
        if (cam == null) return;

        cam.Target.TrackingTarget = (t != null) ? t.transform : transform;
    }
}
