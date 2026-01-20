using System.Collections.Generic;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;

public class InitiatingEnemys : MonoBehaviour
{
    private List<Vector3Int> RoomsCenter;
    private List<Vector3> StartEnemyPosition = new List<Vector3>();
    public Transform SpawnPoint;
    
    public GameObject mojPrefab;
    public LayerMask groundLayer;
    public void Init()
    {
        RoomsCenter = RoomsLevelGenerator.RoomsCenter;
        foreach (var x in RoomsCenter)
        {
            EnemyPosition(x);
            foreach (var y in StartEnemyPosition)
            {
                Instantiate(mojPrefab, y, Quaternion.identity);
            }
            
            StartEnemyPosition.Clear();
        }
    }
    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        foreach (var x in RoomsCenter)
        {
            Vector3 pos = x + new Vector3Int(40,40,0);
            Gizmos.DrawWireSphere(pos, (19f/2)*math.pow(2, 0.5f));
        }
    }

    private void EnemyPosition(Vector3Int s)
    {
        int NumberOfSample = 50;
        while (StartEnemyPosition.Count < 5 && NumberOfSample > 0)
        {
            Vector3 point = s;
            Vector3 random = UnityEngine.Random.insideUnitCircle * (19f/2)*math.pow(2, 0.5f);
            point += random + new Vector3Int(40,40,0); 
            //StartEnemyPosition.Add(point);
            if (Physics2D.OverlapPoint(point, groundLayer))
            {
                StartEnemyPosition.Add(point);
            }
            NumberOfSample--;
        }
    }
    
}
