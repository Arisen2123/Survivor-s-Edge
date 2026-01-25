using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Tilemaps;
using Random = UnityEngine.Random;

public class InitiatingLevelObjects : MonoBehaviour
{
    private List<Vector3Int> RoomsCenter;
    private List<Vector3> EnvironmentElementsPosition = new List<Vector3>();
    public Transform SpawnPoint;
    
    public GameObject Balista;
    public GameObject NextLevelPortal;
    public LayerMask groundLayer;
    public LayerMask wallLayer;
    public Tilemap tileMap;
    
    private int RoomSize;
    public void Init()
    {
        RoomSize = GetComponent<RoomsLevelGenerator>().roomSize;
        RoomsCenter = RoomsLevelGenerator.RoomsCenter;
        Vector3Int spawnPointPos = new Vector3Int((int)SpawnPoint.transform.position.x, (int)SpawnPoint.transform.position.y, 0);
        RoomsCenter.Remove(spawnPointPos - new Vector3Int((int)tileMap.transform.position.x,(int)tileMap.transform.position.y,0));
        NextLevelPortalPosition(spawnPointPos, RoomsCenter);
        float balistaChangeInRoom = 0.6f;
        foreach (var room in RoomsCenter)
        {
            if(UnityEngine.Random.value <= balistaChangeInRoom)
                BalistaPosition(room, RoomSize);
            if (EnvironmentElementsPosition.Count < 0)
                continue;
            foreach (var y in EnvironmentElementsPosition)
            {
                Instantiate(Balista, y, Quaternion.identity);
            }
            EnvironmentElementsPosition.Clear();
        }
    }
    // void OnDrawGizmos()
    // {
    //     Gizmos.color = Color.red;
    //     foreach (var x in RoomsCenter)
    //     {
    //         Vector3 pos = x + new Vector3Int(40,40,0);
    //         Gizmos.DrawWireSphere(pos, (19f/2)*math.pow(2, 0.5f));
    //     }
    // }

    private void BalistaPosition(Vector3Int roomPos, int roomSize)
    {
        int numberOfSample = 50;
        int maxNumberOfBalist = (int)Mathf.Pow(Mathf.CeilToInt(roomSize / 10), 2);
        int numberOfBalist = Random.Range(1, maxNumberOfBalist);
        while (EnvironmentElementsPosition.Count <= numberOfBalist && numberOfSample > 0)
        {
            Vector3 point = roomPos;
            Vector3 random = Random.insideUnitCircle * (19f/2)*math.pow(2, 0.5f);
            point += random + tileMap.transform.position; 
            if (Physics2D.OverlapPoint(point, groundLayer) && !Physics2D.OverlapCircle(point, 0.5f, wallLayer))
            {
                EnvironmentElementsPosition.Add(point);
            }
            numberOfSample--;
        }
    }

    private void NextLevelPortalPosition(Vector3 startRoom, List<Vector3Int> RoomList)
    {
        float newMaxDistance = 0f;
        Vector3 portalPosition = startRoom;
        NavMeshPath path = new NavMeshPath();
        RoomList = RoomList.Select(v => v + new Vector3Int((int)tileMap.transform.position.x,(int)tileMap.transform.position.y,0)).ToList();
        foreach (var room in RoomList)
        {
            if (NavMesh.CalculatePath(startRoom, room, NavMesh.AllAreas, path))
            {
                float distance = path.corners.Length;
                if (distance > newMaxDistance)
                {
                    newMaxDistance = distance;
                    portalPosition = room;
                }
            }
        }
        
        int numberOfSample = 50;
        while (numberOfSample > 0)
        {
            Vector3 point = portalPosition;
            Vector3 random = Random.insideUnitCircle * (19f/2)*math.pow(2, 0.5f);
            point += random; 
            if (Physics2D.OverlapPoint(point, groundLayer) && !Physics2D.OverlapCircle(point, 1.5f, wallLayer))
            {
                Instantiate(NextLevelPortal, point, Quaternion.identity);
                break;
            }
            numberOfSample--;
        }
    }

}
