using UnityEngine;

public class PatrolPoint : MonoBehaviour
{
    public float radius = 5f;
    public LayerMask groundLayer;

    public Vector3[] GetPatrolPoints(int NumberOfPoints)
    {
        Vector3[] points = new Vector3[NumberOfPoints];
        int NumberOfSample = 50;
        int i = 0;
        while (i < NumberOfPoints && NumberOfSample > 0)
        {
            Vector3 point;
            Vector3 random = Random.insideUnitCircle * radius;
            point = (Vector3)transform.position + random;
            if (Physics2D.OverlapPoint(point, groundLayer))
            {
                points[i] = point;
                i++;
            }
            NumberOfSample--;
        }
        return points;
    }
}
