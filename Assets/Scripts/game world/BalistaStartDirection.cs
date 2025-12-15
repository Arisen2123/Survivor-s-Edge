using System;
using Unity.Mathematics;
using UnityEngine;

public class BalistaStartDirection : MonoBehaviour
{
    [SerializeField] private LayerMask WallLayer;
    [SerializeField] private float RayCastDistance;
    private void Awake()
    {
        float angle = 0f;
        float maxDistance = -1f;
        Vector2[] directions = {Vector2.up, Vector2.right, Vector2.down, Vector2.left};
        foreach (Vector2 dir in directions)
        {
            RaycastHit2D Wallhit = Physics2D.Raycast(transform.position, dir, RayCastDistance,WallLayer);
            if (Wallhit.collider != null)
            {
                if (Wallhit.distance > maxDistance)
                {
                    maxDistance = Wallhit.distance;
                    transform.eulerAngles = new Vector3(0, 0, angle);
                    gameObject.GetComponent<BalistaManager>().SetBalistaDirection(dir);
                }
            }
            else
            {
                maxDistance = RayCastDistance;
                transform.eulerAngles = new Vector3(0, 0, angle);
                gameObject.GetComponent<BalistaManager>().SetBalistaDirection(dir);
            }
            angle -= 90f;
        }
    }
}
