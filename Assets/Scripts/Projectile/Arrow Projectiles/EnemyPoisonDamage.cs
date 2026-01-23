using Unity.Netcode;
using UnityEngine;
using IDamageable = InterfaceDamageable.IDamageable;

public class EnemyPoisonDamage : MonoBehaviour
{
    private CapsuleCollider2D boxCollider;
    private int PlayerLayer = 10;
    public int baseDamage = 10;
    public AttackStats.AttackEffectType effects;
    public AttackStats.DamageType DamageTypeScale;
    
    private bool IsNgoRunning => NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;
    
    private void Awake()
    {
        boxCollider = GetComponent<CapsuleCollider2D>();
    }
    public AttackStats.AttackData ArrowDamage()
    {
        return new AttackStats.AttackData()
        {
            damage = baseDamage,
            effects = effects,
            DamageTypeScale = DamageTypeScale
        };
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.layer != PlayerLayer)
        {
            DisableProjectile();
            return;
        }

        if (!IsNgoRunning)
        {
            var dmg = other.gameObject.GetComponent<PlayerDamageFacade>();
            if (dmg != null) dmg.ApplyHit(ArrowDamage());
            DisableProjectile();
            return;
        }

        if (NetworkManager.Singleton.IsServer)
        {
            var dmg = other.gameObject.GetComponent<PlayerDamageFacade>();
            Debug.Log($"obj: {dmg}");
            if (dmg != null) dmg.ApplyHit(ArrowDamage());
        }

        DisableProjectile();
    }
    private void DisableProjectile()
    {
        DespawnOrDestroy();
    }
    
    private void DespawnOrDestroy()
    {
        if (IsNgoRunning) gameObject.GetComponent<NetDispawnOnHit>().Despawn();
        else
        {
            gameObject.SetActive(false);
            if (boxCollider != null) boxCollider.enabled = false;   
        }
    }
}
