using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

public sealed class PlayerNetNickname : MonoBehaviour
{
    public NetworkVariable<FixedString32Bytes> Nickname =
        new(new FixedString32Bytes("Player"),
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Server);
}
