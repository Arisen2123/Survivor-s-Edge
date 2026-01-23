using Unity.Netcode;
using UnityEngine;

public class PlayerBarrierVfxSync : NetworkBehaviour
{
    [SerializeField] private GameObject BarrierPrefab;
    [SerializeField] private string collapseTrigger =  "collapse";

    private PlayerNetStats stats;
    private GameObject barrierInstance;
    private Animator barrierAnim;

    private bool collapisng;

    public override void OnNetworkSpawn()
    {
        stats = GetComponent<PlayerNetStats>();
        if (stats == null) return;

        stats.Shield.OnValueChanged += OnShieldChanged;
        OnShieldChanged(0, stats.Shield.Value);
    }

    public override void OnNetworkDespawn()
    {
        if (stats == null) stats.Shield.OnValueChanged -= OnShieldChanged;
        
        if (barrierInstance != null) Destroy(barrierInstance);
    }

    private void OnShieldChanged(int oldValue, int newValue)
    {
        if (newValue > 0)
        {
            collapisng = false;
            
            if (barrierInstance != null) return;
            if (BarrierPrefab == null) return;
            
            barrierInstance =  Instantiate(BarrierPrefab, transform.position, transform.rotation, transform);
            barrierAnim = barrierInstance.GetComponent<Animator>();
            return;
        }
        
        if (barrierInstance == null) return;
        if (collapisng) return;
        
        collapisng = true;

        if (barrierAnim != null)
        {
            barrierAnim.SetTrigger(collapseTrigger);
        }
        else
        {
            Destroy(barrierInstance);
        }
        
        barrierAnim = null;
        barrierInstance = null;
    }
}
