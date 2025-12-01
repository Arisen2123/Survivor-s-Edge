using UnityEngine;

[RequireComponent(typeof(PolygonCollider2D))]
public class DynamicCollider : MonoBehaviour
{
    private PolygonCollider2D box;
    private SpriteRenderer sr;

    void Start()
    {
        box = GetComponent<PolygonCollider2D>();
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

