using Unity.Netcode;
using UnityEngine;

public class MageAbilityNetCaster : NetworkBehaviour
{
    [Header("Prefabs (must have NetworkObject)")]
    [SerializeField] private NetworkObject fireballNetPrefab;
    [SerializeField] private GameObject chainLightningVfxPrefab;


    [ServerRpc]
    public void RequestSpawnFireballServerRpc(Vector3 start, ServerRpcParams rpsParams= default)
    {
        SpawnFireball(start);
    }

    private void SpawnFireball(Vector3 start)
    {
        if (fireballNetPrefab == null)
        {
            Debug.LogError("No fireball Prefab assigned");
            return;
        }
        
        
        var no = Instantiate(fireballNetPrefab, start, Quaternion.identity);
        no.SpawnWithOwnership(OwnerClientId);
        no.GetComponent<ProjectileDamageSource>()?.InitFromShooter(gameObject);
    }
    
    public void ServerCastFireball(Vector3 startPos)
    {
        if (!IsServer) return;

        SpawnFireball(startPos);
    }

    public void ServerCastChainLightning(Vector2 startPos, Vector2 endPos)
    {
        if (!IsServer) return;
        ChainLightningVfxClientRpc(startPos, endPos);
    }

    [ClientRpc]
    private void ChainLightningVfxClientRpc(Vector2 startPos, Vector2 endPos)
    {
        if (chainLightningVfxPrefab == null) return;

        var vfx = Instantiate(chainLightningVfxPrefab);
        
        Vector2 direction = endPos - startPos;
        float distance = direction.magnitude;
        
        vfx.transform.position = (startPos + endPos) * 0.5f;
        
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        vfx.transform.rotation = Quaternion.Euler(0f, 0f, angle);
        
        SpriteRenderer renderer = vfx.GetComponent<SpriteRenderer>();
        if (renderer != null && renderer.sprite != null)
        {
            float spriteWidth = renderer.sprite.bounds.size.x;
            float scaleFactor = distance / spriteWidth;
            vfx.transform.localScale = new Vector3(scaleFactor, 1f, 1f);
        }
        
        Destroy(vfx, 0.2f);
    }
}
