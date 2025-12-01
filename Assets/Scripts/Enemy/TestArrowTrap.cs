using UnityEngine;

public class TestArrowTrap : MonoBehaviour
{
    private BoxCollider2D boxColl;
    public float range;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        boxColl = GetComponent<BoxCollider2D>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    private void OnDrawGizmos()
    {
        if (boxColl == null)
            boxColl = GetComponent<BoxCollider2D>();

        if (boxColl == null)
            return;
        Gizmos.color = Color.green;
        Gizmos.DrawLine(transform.position, transform.position + new Vector3(range, 0f,0f));
    }
}
