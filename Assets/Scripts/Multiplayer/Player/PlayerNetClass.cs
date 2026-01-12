using Unity.Netcode;
using UnityEngine;

public sealed class PlayerNetClass : NetworkBehaviour
{
    public NetworkVariable<byte> ClassId = new(0, NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server);
}
