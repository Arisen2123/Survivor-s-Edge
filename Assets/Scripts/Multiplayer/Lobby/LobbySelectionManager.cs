using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class LobbySelectionManager : NetworkBehaviour
{
    public enum ClassId : byte
    {
        Mage = 0,
        Hunter = 1
    }
    public static LobbySelectionManager Instance { get; private set; }

    private readonly Dictionary<ulong, ClassId> _selectedClass = new();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public bool TryGetSelectedClass(ulong clientId, out ClassId classId)
        => _selectedClass.TryGetValue(clientId, out classId);

    [ServerRpc(InvokePermission = RpcInvokePermission.Everyone)]
    public void SubmitClassSelectionServerRpc(byte classId, ServerRpcParams rpcParams = default)
    {
        var sender = rpcParams.Receive.SenderClientId;
        _selectedClass[sender] = (ClassId)classId;
    }
}


