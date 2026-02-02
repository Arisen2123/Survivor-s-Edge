using System;
using Unity.Netcode;
using UnityEngine;

public class PoisonCircle : MonoBehaviour
{
    [SerializeField] private float radius = 2f;      
    [SerializeField] private float speed = 1f;
    public Transform centerPoint;  

    private Rigidbody2D rb;
    private float angle;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        if (NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening && !NetworkManager.Singleton.IsServer) return;
        
        angle += speed * Time.fixedDeltaTime;
        angle %= (Mathf.PI * 2);
        
        float x = Mathf.Cos(angle);
        float y = Mathf.Sin(angle);
        Vector2 unitPosition = new Vector2(x, y);
        
        Vector2 center = centerPoint.position;
        Vector2 targetPos = center + (unitPosition * radius);

        rb.MovePosition(targetPos);
    }
}
