using UnityEngine;
using System.Collections.Generic;

public class PoisonboltPool : MonoBehaviour
{
    public static PoisonboltPool poisonBoltHolder;
    [SerializeField] private List<GameObject> poisonBolts;

    void Awake()
    {
        poisonBoltHolder = this;
    }

    public GameObject GetPoisonbolt()
    {
        foreach (var poisonBolt in poisonBolts)
        {
            if (!poisonBolt.activeInHierarchy)
                return poisonBolt;
        }
        return null;
    }
}
