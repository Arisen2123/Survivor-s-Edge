using UnityEngine;

public class TPTest : MonoBehaviour
{ 
    public Transform SpawnPoint;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Player"))
        {
            Rigidbody2D rb = other.GetComponent<Rigidbody2D>();
            rb.linearVelocity = Vector2.zero;
            rb.position = SpawnPoint.position;
        }
    }
}
