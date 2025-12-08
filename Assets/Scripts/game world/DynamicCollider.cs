using UnityEngine;

[RequireComponent(typeof(PolygonCollider2D))]
public class DynamicCollider : MonoBehaviour
{
    private PolygonCollider2D polyCollider;
    private SpriteRenderer sr;
    private Sprite currentSprite;

    void Start()
    {
        polyCollider = GetComponent<PolygonCollider2D>();
        sr = GetComponent<SpriteRenderer>();
        UpdateCollider();
    }

    void Update()
    {
        if (currentSprite != sr.sprite)
        {
            currentSprite = sr.sprite;
            UpdateCollider();
        }
    }

    void UpdateCollider()
    {
        if (polyCollider != null && sr.sprite != null)
        {
            polyCollider.CreateFromSprite(sr.sprite);
        }
    }
}

