using System;
using UnityEngine;

public class ActiveExplosion : MonoBehaviour
{
    public GameObject Expolosion;
    private void OnDisable()
    {
        GameObject explosionPrefab = Instantiate(Expolosion, transform.position, Quaternion.identity);
        explosionPrefab.GetComponent<ExplosionDamage>().Active();
    }
}
