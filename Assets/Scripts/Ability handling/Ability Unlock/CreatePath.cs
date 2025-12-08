using System.Collections.Generic;
using UnityEngine;

public class CreatePath : MonoBehaviour
{
    [HideInInspector] public RectTransform origin;
    public List<RectTransform> targets;
    public GameObject pathPrefab;
    public Canvas canvas;

    

    public float lineWidth = 5f;

    void OnEnable()
    {
        foreach (RectTransform target in targets)
        {
            target.gameObject.GetComponent<UnlockAbility>().previousSlots.Add(origin.gameObject);
            
            RectTransform verticalLineTop;
            RectTransform horizontalLine;
            RectTransform verticalLineBottom;
        
            if (pathPrefab == null) return;
            
            origin = gameObject.GetComponent<RectTransform>();
            verticalLineTop = Instantiate(pathPrefab, parent: canvas.transform).GetComponent<RectTransform>();
            horizontalLine = Instantiate(pathPrefab, parent: canvas.transform).GetComponent<RectTransform>();
            verticalLineBottom = Instantiate(pathPrefab, parent: canvas.transform).GetComponent<RectTransform>();
        
            if (origin == null || targets == null || verticalLineTop == null || horizontalLine == null ||
                verticalLineBottom == null) return;
            
            Vector3 originPos = origin.position;
            Vector3 targetPos = target.position;
        
            Vector2 originSize = origin.sizeDelta;
            Vector2 targetSize = target.sizeDelta;
        
            Vector3 originBorder = originPos + Vector3.up * (originSize.x * 0.5f);
            Vector3 targetBorder = targetPos - Vector3.up * (targetSize.x * 0.5f);
        
            float totalVerticalDistance = targetBorder.y - originBorder.y;
            float halfVerticalDistance = totalVerticalDistance * 0.5f;

            Vector3 vertical1Start = originBorder;
            Vector3 vertical1End = new (originBorder.x, originBorder.y + halfVerticalDistance, originBorder.z);
            SetLine(verticalLineTop,vertical1Start,vertical1End);

            Vector3 horizontalStart = vertical1End;
            Vector3 horizontalEnd = new (targetBorder.x, vertical1End.y, targetBorder.z);
            SetLine(horizontalLine,horizontalStart,horizontalEnd);
        
            Vector3 vertical2Start = horizontalEnd;
            Vector3 vertical2End = targetBorder;
            SetLine(verticalLineBottom,vertical2Start,vertical2End);
        }
    }

    void LateUpdate()
    {
        
        
    }

    void SetLine(RectTransform line, Vector3 start, Vector3 end)
    {
        Vector3 midPoint = (start + end) / 2f;
        line.position = midPoint;
        
        Vector3 dir = (end - start);
        float distance = dir.magnitude;

        if (Mathf.Approximately(distance, 0f))
        {
            line.sizeDelta = new Vector2(lineWidth, 0f);
            return;
        }
        
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        if (Mathf.Abs(dir.x) > Mathf.Abs(dir.y))
        {
            line.sizeDelta = new Vector2(distance, lineWidth);
            line.rotation = Quaternion.Euler(0, 0, angle);
        }
        else
        {
            line.sizeDelta = new Vector2(lineWidth, distance);
            line.rotation = Quaternion.Euler(0, 0, angle - 90f);
        }
    }
}
