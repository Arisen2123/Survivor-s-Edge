using Unity.Netcode;
using UnityEngine;
using UnityEngine.EventSystems;

public class DragNDrop : MonoBehaviour, IBeginDragHandler, IEndDragHandler, IDragHandler
{
    [SerializeField] private Canvas canvas;
    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;
    private Transform originalParent;
    private int originalSiblingIndex;
    private int originalSortingOrder;
    private Canvas dragOverlayCanvas;
    private Vector2 originalPosition;
    
    public Ability ability;
    private AbilityHolder abilityHolder;

    public int abilityId;
    public AbilityDatabase db;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
        originalSortingOrder  = canvas.sortingOrder;
        
        CreateDragOverlayCanvas();
    }

    private bool CanDrag()
    {
        if (ability != null) return true;
        if (abilityId != 0 && db != null) return true;
        return false;
    }

    private void EnsureAbilityResolved()
    {
        if (ability != null) return;
        if (abilityId == 0 || db == null) return;
        ability = db.GetAbility(abilityId);
    }
    
    private void OnEnable()
    {
        if (ability != null)
            abilityId = ability.abilityId; // assuming Ability has abilityId
    }
    
    private void CreateDragOverlayCanvas()
    {
        GameObject dragCanvasObj = GameObject.Find("DragOverlayCanvas");
        
        if (dragCanvasObj == null)
        {
            dragCanvasObj = new GameObject("DragOverlayCanvas");
            dragOverlayCanvas = dragCanvasObj.AddComponent<Canvas>();
            dragOverlayCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            dragOverlayCanvas.sortingOrder = 100;

            var scaler = dragCanvasObj.AddComponent<UnityEngine.UI.CanvasScaler>();
            scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            
            dragCanvasObj.AddComponent<UnityEngine.UI.GraphicRaycaster>();
        }
        else
        {
            dragOverlayCanvas = dragCanvasObj.GetComponent<Canvas>();
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (!CanDrag()) return;
        
        EnsureAbilityResolved();
        
        if (ability != null) abilityId = ability.abilityId;
        
        originalPosition = rectTransform.anchoredPosition;
        originalParent = transform.parent;
        originalSiblingIndex = transform.GetSiblingIndex();
        
        canvasGroup.blocksRaycasts = false;
        canvasGroup.alpha = 0.8f;

        if (canvas != null) canvas.sortingOrder = 0;
        
        transform.SetParent(dragOverlayCanvas.transform);
        transform.SetAsLastSibling();
        
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!CanDrag()) return;
        if (canvas == null) return;
        
        rectTransform.anchoredPosition += eventData.delta /  canvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!CanDrag()) return;
        
        canvasGroup.blocksRaycasts = true;
        canvasGroup.alpha = 1f;
        
        if (canvas != null) canvas.sortingOrder = originalSortingOrder;
        
        transform.SetParent(originalParent);
        transform.SetSiblingIndex(originalSiblingIndex);
        rectTransform.anchoredPosition = originalPosition;
        
    }
}
