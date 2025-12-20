using System;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

public struct LobbyPlayerData : INetworkSerializable, IEquatable<LobbyPlayerData>
{
    public ulong ClientId;
    public FixedString32Bytes Nickname;
    public byte ClassId;

    public bool Equals(LobbyPlayerData other)
        => ClientId == other.ClientId
           && Nickname.Equals(other.Nickname)
           && ClassId == other.ClassId;
    
    public override int GetHashCode()
        => System.HashCode.Combine(ClientId, Nickname.GetHashCode(), ClassId);

    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
    {
        serializer.SerializeValue(ref ClientId);
        serializer.SerializeValue(ref Nickname);
        serializer.SerializeValue(ref ClassId);
    }
}

