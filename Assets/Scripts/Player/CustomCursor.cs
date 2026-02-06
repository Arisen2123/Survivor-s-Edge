using UnityEngine;
using UnityEngine.InputSystem;

public class CustomCursor : MonoBehaviour
{
    [Header("Cursor Textures")] 
    public Texture2D cursorGround; 
    public Texture2D cursorEnemy; 
    public Texture2D cursorDisable; 
    

    void LateUpdate()
    {
        Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(mouseScreenPos);
        
        Collider2D hit = Physics2D.OverlapPoint(mousePos);
        if (hit is not null)
        {
            switch (hit.gameObject.layer)
            {
                case 6:
                    Cursor.SetCursor(cursorGround, new Vector2(20, 5), CursorMode.Auto); 
                    break;
                case 7: 
                    Cursor.SetCursor(cursorEnemy, new Vector2(0, 0), CursorMode.Auto);
                    if (hit.isTrigger) Cursor.SetCursor(cursorGround, new Vector2(20, 5), CursorMode.Auto);
                    break;
                default:
                    Cursor.SetCursor(cursorDisable, new Vector2(20, 5), CursorMode.Auto); 
                    break;
            }
        }
        else
        {
            Cursor.SetCursor(cursorDisable, new Vector2(20, 5), CursorMode.Auto);
        }
    }
}
