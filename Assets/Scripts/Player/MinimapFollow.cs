using System;
using UnityEngine;

public class MinimapFollow : MonoBehaviour
{
    public Transform Hunter;
    public Transform Mage;
    private Transform player;

    private void Start()
    {
        if (Hunter is not null && Hunter.gameObject.activeInHierarchy)
        {
            player = Hunter;
        }
        else if (Mage is not null && Mage.gameObject.activeInHierarchy)
        {
            player = Mage;
        }
        else
        {
            Debug.LogWarning("brak gracza");
        }
    }

    void LateUpdate()
    {
        transform.position = new Vector3(
            player.position.x,
            player.position.y,
            transform.position.z
        );
    }
}
