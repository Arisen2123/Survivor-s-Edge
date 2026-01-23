using Unity.Netcode;
using UnityEngine;

public class NetDispawnOnHit : NetworkBehaviour
{
    public void Despawn()
    {
        if (!IsServer) return;
        NetworkObject.Despawn(true);
    }
}
