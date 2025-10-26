using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class DynamicCollider : MonoBehaviour
{
    private BoxCollider2D box;
    private SpriteRenderer sr;

    void Start()
    {
        box = GetComponent<BoxCollider2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (sr.sprite.name == "BigDoor_S_0" || sr.sprite.name == "BigDoor_S_1" || sr.sprite.name == "BigDoor_S_2")
        {
            box.enabled = true;
        }
        else
        {
            box.enabled = false;
        }
    }
}

