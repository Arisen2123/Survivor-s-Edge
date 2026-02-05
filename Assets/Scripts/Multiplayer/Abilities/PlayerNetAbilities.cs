using System;
using Unity.Netcode;
using UnityEngine;

public class PlayerNetAbilities : NetworkBehaviour
{
    public const int SlotCount = 6;
    
    [Header("Abilities")]
    public NetworkVariable<int> Slot1 = new(writePerm: NetworkVariableWritePermission.Server);
    public NetworkVariable<int> Slot2 = new(writePerm: NetworkVariableWritePermission.Server);
    public NetworkVariable<int> Slot3 = new(writePerm: NetworkVariableWritePermission.Server);
    public NetworkVariable<int> Slot4 = new(writePerm: NetworkVariableWritePermission.Server);
    public NetworkVariable<int> Slot5 = new(writePerm: NetworkVariableWritePermission.Server);
    public NetworkVariable<int> Slot6 = new(writePerm: NetworkVariableWritePermission.Server);
    
    [Header("Cooldowns")]
    public NetworkVariable<float> Cooldown1 = new(writePerm: NetworkVariableWritePermission.Server);
    public NetworkVariable<float> Cooldown2 = new(writePerm: NetworkVariableWritePermission.Server);
    public NetworkVariable<float> Cooldown3 = new(writePerm: NetworkVariableWritePermission.Server);
    public NetworkVariable<float> Cooldown4 = new(writePerm: NetworkVariableWritePermission.Server);
    public NetworkVariable<float> Cooldown5 = new(writePerm: NetworkVariableWritePermission.Server);
    public NetworkVariable<float> Cooldown6 = new(writePerm: NetworkVariableWritePermission.Server);

    
    [Header("Databases")]
    [SerializeField] public AbilityDatabase abilityDb;
    [SerializeField] private ClassAbilityCatalog mageCatalog;
    [SerializeField] private ClassAbilityCatalog hunterCatalog;

    private PlayerNetStats stats;

    private void Awake()
    {
        stats = GetComponent<PlayerNetStats>();
    }

    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;
        
        if (abilityDb == null)
        {
            abilityDb = FindFirstObjectByType<AbilityDatabase>(FindObjectsInactive.Exclude);
            if (abilityDb == null)
                Debug.LogError($"[PlayerNetAbilities] abilityDb is NULL on server for {name} (class={GetComponent<PlayerNetClass>()?.ClassId.Value}).");
        }

        if (mageCatalog == null || hunterCatalog == null)
        {
            Debug.LogWarning($"[PlayerNetAbilities] Catalog refs missing on {name}. mageCatalog={mageCatalog != null}, hunterCatalog={hunterCatalog != null}");
        }

        for (int i = 0; i < SlotCount; i++)
        {
            SetCooldown(i, 0f);
        }
    }

    private void Update()
    {
        if (!IsServer) return;

        for (int i = 0; i < SlotCount; i++)
        {
            float cd = GetCooldown(i);
            if (cd > 0f) SetCooldown(i, Mathf.Max(0f, cd - Time.deltaTime));
        }
    }

    private bool IsAbilitAllowedForMe(int abilityId)
    {
        var playerClass = GetComponent<PlayerNetClass>();
        if (playerClass == null) return true;

        switch (playerClass.ClassId.Value)
        {
            case 0: return mageCatalog != null && mageCatalog.Contains(abilityId);
            case 1: return hunterCatalog != null && hunterCatalog.Contains(abilityId);
            default: return false;
        }
    }
    
    //---------- Read API ----------

    public int GetSlot(int i) => i switch
    {
        0 => Slot1.Value,
        1 => Slot2.Value,
        2 => Slot3.Value,
        3 => Slot4.Value,
        4 => Slot5.Value,
        5 => Slot6.Value,
        _ => 0
    };
    public float GetCooldown(int i) => i switch
    {
        0 => Cooldown1.Value,
        1 => Cooldown2.Value,
        2 => Cooldown3.Value,
        3 => Cooldown4.Value,
        4 => Cooldown5.Value,
        5 => Cooldown6.Value,
        _ => 0f
    };

    public Ability GetEquippedAbility(int slotIndex)
    {
        if (abilityDb == null) return null;
        int id = GetSlot(slotIndex);
        return id == 0 ? null : abilityDb.GetAbility(id);
    }

    private void SetSlot(int slotIndex, int abilityId)
    {
        switch (slotIndex)
        {
            case 0: Slot1.Value = abilityId; break;
            case 1: Slot2.Value = abilityId; break;
            case 2: Slot3.Value = abilityId; break;
            case 3: Slot4.Value = abilityId; break;
            case 4: Slot5.Value = abilityId; break;
            case 5: Slot6.Value = abilityId; break;
        }
    }

    public void SetCooldown(int i, float cooldown)
    {
        switch (i)
        {
            case 0: Cooldown1.Value = cooldown; break;
            case 1: Cooldown2.Value = cooldown; break;
            case 2: Cooldown3.Value = cooldown; break;
            case 3: Cooldown4.Value = cooldown; break;
            case 4: Cooldown5.Value = cooldown; break;
            case 5: Cooldown6.Value = cooldown; break;
        }
    }

    public bool IsAlreadyEquipped(int abilityId, int ignoreSlotIndex = -1)
    {
        if (abilityId == 0) return false;

        for (int i = 0; i < SlotCount; i++)
        {
            if (i == ignoreSlotIndex) continue;
            if (GetSlot(i) == abilityId) return true;
        }
        return false;
    }
    
    // ---------- Client-side wrappers ----------
    
    public void RequestEquip(int slotIndex, int abilityId)
    {
        if (!IsOwner) return;
        EquipSlotServerRpc(slotIndex, abilityId);
    }

    public void RequestCast(int slotIndex)
    {
        if (!IsOwner) return;
        CastSlotServerRpc(slotIndex);
    }

    public void RequestReset()
    {
        if (!IsOwner) return;
        ResetAbilitiesServerRpc();
    }
    
    //---------- Server RPCs ----------
    
    [ServerRpc]
    private void EquipSlotServerRpc(int slotIndex, int abilityId, ServerRpcParams rpcParams = default)
    {
        if (slotIndex < 0 || slotIndex >= SlotCount)
        {
            Debug.LogWarning($"[EquipSlotServerRpc] Reject: bad slotIndex={slotIndex}");
            return;
        }

        if (abilityId != 0)
        {
            if (abilityDb == null)
            {
                Debug.LogError($"[EquipSlotServerRpc] Reject: abilityDb is NULL on server. slot={slotIndex} abilityId={abilityId}");
                return;
            }

            var ability = abilityDb.GetAbility(abilityId);
            if (ability == null)
            {
                Debug.LogWarning($"[EquipSlotServerRpc] Reject: abilityId {abilityId} not found in db. slot={slotIndex}");
                return;
            }
            
            Debug.Log($"is allowed: {IsAbilitAllowedForMe(abilityId)}");
            if (!IsAbilitAllowedForMe(abilityId)) return;

            if (IsAlreadyEquipped(abilityId, slotIndex))
            {
                Debug.LogWarning($"EquipSlotServerRpc Reject duplicate abilityId {abilityId} (already equipped).");
                return;
            }
        }

        SetSlot(slotIndex, abilityId);
        Debug.Log($"[EquipSlotServerRpc] OK: slot {slotIndex} set to abilityId={abilityId} sender={rpcParams.Receive.SenderClientId}");
        SetCooldown(slotIndex, 0f);
    }

    [ServerRpc]
    private void CastSlotServerRpc(int slotIndex, ServerRpcParams rpcParams = default)
    {
        var life = GetComponent<NetworkPlayerRespawn>();
        if (life != null && !life.IsAlive.Value) return;
        
        if (slotIndex < 0 || slotIndex >= SlotCount) return;
        if (abilityDb == null) return;
        
        int abilityId = GetSlot(slotIndex);
        if (abilityId == 0) return;
        
        var ability = abilityDb.GetAbility(abilityId);
        if (ability == null) return;
        
        if (GetCooldown(slotIndex) > 0f) return;
        
        if (!ability.CanActivate(gameObject)) return;
        
        if (stats == null) stats = GetComponent<PlayerNetStats>();
        if (stats == null) return;

        int manaCost = Mathf.RoundToInt(ability.manaCost);
        if (!stats.ServerTrySpendMana(manaCost)) return;
        
        ability.Activate(gameObject);
        
        SetCooldown(slotIndex, ability.cooldownTime);
    }

    [ServerRpc]
    private void ResetAbilitiesServerRpc()
    {
        Slot1.Value = 0;
        Slot2.Value = 0;
        Slot3.Value = 0;
        Slot4.Value = 0;
        Slot5.Value = 0;
        Slot6.Value = 0;
        
        Cooldown1.Value = 0f;
        Cooldown2.Value = 0f;
        Cooldown3.Value = 0f;
        Cooldown4.Value = 0f;
        Cooldown5.Value = 0f;
        Cooldown6.Value = 0f;
    }
}
