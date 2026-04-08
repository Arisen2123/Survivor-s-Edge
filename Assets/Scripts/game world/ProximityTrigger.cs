using System;
using UnityEngine;

public class ProximityTrigger : MonoBehaviour
{
    public Animator animator;
    private CapsuleCollider2D _collider;

    void Start()
    {
        _collider = GetComponent<CapsuleCollider2D>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log(other.gameObject.name);
        animator.SetBool("isOpen", true);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        Debug.Log(other.gameObject.name);
        animator.SetBool("isOpen", false);
    }
}
