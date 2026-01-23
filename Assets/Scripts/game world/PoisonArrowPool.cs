using UnityEngine;
using System.Collections.Generic;

public class PoisonArrowPool : MonoBehaviour
{
    public static PoisonArrowPool PoisonArrowHolder;
    [SerializeField] private List<GameObject> arrows;

    void Awake()
    {
        PoisonArrowHolder = this;
    }

    public GameObject GetPoisonArrow()
    {
        foreach (var arrow in arrows)
        {
            if (!arrow.activeInHierarchy)
                return arrow;
        }
        return null;
    }
}
