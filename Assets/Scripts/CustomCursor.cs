using UnityEngine;
using UnityEngine.InputSystem;

public class CustomCursor : MonoBehaviour
{
    [Header("Textures")]
    public Texture2D defaultCursor;
    public Texture2D attackCursor;
    public Texture2D outOfBoundsCursor;
    
    [Header("Detection Layers")]
    public LayerMask enemyLayer;
    public LayerMask interactableLayer;
    
    private Texture2D currentCursor;

    void Start()
    {
        Cursor.SetCursor(defaultCursor, Vector2.zero, CursorMode.Auto);
    }

    void LateUpdate()
    {
        Vector3 mousePos = Mouse.current.position.ReadValue();
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(new Vector3(mousePos.x, mousePos.y, 10f));
        
        Collider2D enemyHit = Physics2D.OverlapPoint(worldPos, enemyLayer);
        if (enemyHit != null && enemyHit.isTrigger == false)
        {
            SetCursor(attackCursor);
            return;
        }
        
        SetCursor(defaultCursor);
    }
    
    private void SetCursor(Texture2D cursor)
    {
        if (currentCursor != cursor)
        {
            currentCursor = cursor;
            Cursor.SetCursor(cursor, Vector2.zero, CursorMode.Auto);
        }
    }
    
    public void ResetCursor()
    {
        SetCursor(defaultCursor);
    }
}
