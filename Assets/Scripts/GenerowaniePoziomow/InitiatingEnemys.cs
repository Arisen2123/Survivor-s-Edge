using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine.AI;
using UnityEngine;
using UnityEngine.Tilemaps;

public class InitiatingEnemys : MonoBehaviour
{
    private List<Vector3Int> RoomsCenter;
    private List<Vector3> StartEnemyPosition = new List<Vector3>();
    public Transform SpawnPoint;
    [Header("Enemy")]
    public List<GameObject> enemysList;
    public int minNumberOfEnemy;
    public int maxNumberOfEnemy;
    
    [Header("Layer")]
    public LayerMask groundLayer;
    public LayerMask wallLayer;
    public Tilemap tileMap;
    private int RoomSize;
    
    [Header("FinalLevel")]
    public List<GameObject> bossList;
    public bool IsFinalLevel;
    
    
    public void Init()
    {
        RoomSize = GetComponent<RoomsLevelGenerator>().roomSize;
        RoomsCenter = RoomsLevelGenerator.RoomsCenter;
        Vector3Int spawnPointPos = new Vector3Int((int)SpawnPoint.transform.position.x, (int)SpawnPoint.transform.position.y, 0);
        RoomsCenter.Remove(spawnPointPos - new Vector3Int((int)tileMap.transform.position.x,(int)tileMap.transform.position.y,0));
        foreach (var room in RoomsCenter)
        {
            EnemyPosition(room, RoomSize);
            foreach (var y in StartEnemyPosition)
            {
                Instantiate(DrawEnemy(), y, Quaternion.identity);
            }
            StartEnemyPosition.Clear();
            if (IsFinalLevel)
            {
                GameObject boss = DrawBoss();
                Instantiate(boss, room + tileMap.transform.position, Quaternion.identity);
            }
        }
    }
    
    private GameObject DrawBoss()
    {
        int randomEnemy = UnityEngine.Random.Range(0, bossList.Count);
        return bossList[randomEnemy];
    }
    
    private GameObject DrawEnemy()
    {
        int randomEnemy = UnityEngine.Random.Range(0, enemysList.Count);
        return enemysList[randomEnemy];
    }
    /*
    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        foreach (var x in RoomsCenter)
        {
            Vector3 pos = x + new Vector3Int(40,40,0);
            Gizmos.DrawWireSphere(pos, (19f/2)*math.pow(2, 0.5f));
        }
    }
    */

    private void EnemyPosition(Vector3Int roomPos, int roomSize)
    {
        NavMeshHit hit;
        int numberOfEnemys = UnityEngine.Random.Range(minNumberOfEnemy, maxNumberOfEnemy);
        int NumberOfSample = 100;
        while (StartEnemyPosition.Count <= numberOfEnemys && NumberOfSample > 0)
        {
            Vector3 point = roomPos;
            Vector3 random = UnityEngine.Random.insideUnitCircle * (roomSize/2)*math.pow(2, 0.5f);
            point += random + tileMap.transform.position; 
            if (Physics2D.OverlapPoint(point, groundLayer) && !Physics2D.OverlapCircle(point, 0.5f, wallLayer)
                && NavMesh.SamplePosition(point, out hit, 0.2f, NavMesh.AllAreas))
            {
                StartEnemyPosition.Add(point);
            }
            NumberOfSample--;
        }
    }
    
}
