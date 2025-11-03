using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class TooltipManager : MonoBehaviour
{
    public static TooltipManager Instance { get; private set; }
    
    [SerializeField] private GameObject tooltipPanel;
    [SerializeField] private TextMeshProUGUI tooltipText;
    
    private RectTransform tooltipRectTransform;
    private Canvas canvas;
    private Vector2 offset = new(200f, 50f);
    
    
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        tooltipRectTransform =  tooltipPanel.GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
        
        HideTooltip();
    }

    void Update()
    {
        if (tooltipPanel.activeSelf)
        {
            PositionTooltip();
        }
    }
    
    public void ShowTooltip(Ability ability)
    {
        if (ability == null) return;
        
        string activeTime = ability.activeTime == 0 ? "Single Use" : ability.activeTime+"s"+"\t";
        tooltipText.alignment = TextAlignmentOptions.Justified;
        tooltipText.text = $"Active Time: {activeTime}\t\tCooldown: {ability.cooldownTime}\n\nDescription:\n{ability.description}";
        
        tooltipPanel.SetActive(true);
        PositionTooltip();
    }
    
    public void HideTooltip()
    {
        tooltipPanel.SetActive(false);
        tooltipText.text = "";
    }

    private void PositionTooltip()
    {
        Vector2 localPoint;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvas.transform as RectTransform,
            Mouse.current.position.value,
            canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera,
            out localPoint);

        offset.y = tooltipRectTransform.sizeDelta.y / 4;
        Vector2 position = localPoint + offset;
        position = ClampToScreen(position);
        tooltipPanel.transform.localPosition = position;
    }

    private Vector2 ClampToScreen(Vector2 position)
    {
        RectTransform canvasRect = canvas.transform as RectTransform;
        Vector2 tooltipSize = tooltipRectTransform.sizeDelta;
        Vector2 canvasSize = canvasRect.sizeDelta;
        
        float minX = -canvasSize.x / 2;
        float maxX = canvasSize.x / 2 - tooltipSize.x/2;
        float minY = -canvasSize.y / 2 + tooltipSize.y/2;
        float maxY = canvasSize.y / 2;
        
        position.x = Mathf.Clamp(position.x, minX, maxX);
        position.y = Mathf.Clamp(position.y, minY, maxY);
        
        return position;
    }
}
