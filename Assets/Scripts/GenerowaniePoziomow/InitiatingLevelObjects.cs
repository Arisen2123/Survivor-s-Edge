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
    public GameObject Torch;
    public GameObject NextLevelPortal;
    public LayerMask groundLayer;
    public LayerMask wallLayer;
    public Tilemap tileMap;
    private Vector3 portalPosition;
    private int RoomSize;
    public Transform Lights;

    [HideInInspector] public Vector3 RoomportalPosition;

    public void Init()
    {
        RoomSize = GetComponent<RoomsLevelGenerator>().roomSize;
        RoomsCenter = RoomsLevelGenerator.RoomsCenter;
        InitTorches(RoomsCenter, RoomSize);
        Vector3Int spawnPointPos =
            new Vector3Int((int)SpawnPoint.transform.position.x, (int)SpawnPoint.transform.position.y, 0);
        RoomsCenter.Remove(spawnPointPos -
                           new Vector3Int((int)tileMap.transform.position.x, (int)tileMap.transform.position.y, 0));
        NextLevelPortalPosition(spawnPointPos, RoomsCenter);
        float balistaChangeInRoom = 0.6f;
        foreach (var room in RoomsCenter)
        {
            Vector3 roomWorldPos = room + tileMap.transform.position;
            bool isPortalRoom = Vector3.Distance(roomWorldPos, RoomportalPosition) < 1.5f;
            if (UnityEngine.Random.value <= balistaChangeInRoom && !isPortalRoom)
                BalistaPosition(room, RoomSize);
            if (EnvironmentElementsPosition.Count < 0)
                continue;
            foreach (var envElementPos in EnvironmentElementsPosition)
            {
                Instantiate(Balista, envElementPos, Quaternion.identity);
            }

            EnvironmentElementsPosition.Clear();
        }
    }

    private void InitTorches(List<Vector3Int> roomCenter, int roomSize)
    {
        //int numberOfSample = 50;
        int minNumberOfTorches = Mathf.FloorToInt((roomSize*roomSize) / 78.5f);
        int maxNumberOfTorches = minNumberOfTorches + 2;
        int numberOfTorches = Random.Range(minNumberOfTorches, maxNumberOfTorches);
        foreach (var room in roomCenter)
        {
            TorchesPosition(room, numberOfTorches);
            foreach (var y in EnvironmentElementsPosition)
            {
                Instantiate(Torch, y, Quaternion.identity, Lights);
            }
            EnvironmentElementsPosition.Clear();
        }
    }

    /*
    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        foreach (var x in RoomsCenter)
        {
            Vector3 pos = x + new Vector3Int(40, 40, 0);
            Gizmos.DrawWireSphere(pos, (RoomSize / 2) * math.pow(2, 0.5f));
        }
    }
    */

    private void TorchesPosition(Vector3Int roomPos, int numberOfTorches)
    {
        int numberOfSample = 50;
        while (EnvironmentElementsPosition.Count <= numberOfTorches && numberOfSample > 0)
        {
            Vector3 point = roomPos;
            float roomRadius = RoomSize / 2;
            Vector3 random = Random.insideUnitCircle * roomRadius;
            point += random + tileMap.transform.position;
            if (IsPointInLevel(point, 0.5f) && Physics2D.OverlapCircle(portalPosition, 0.75f) && IsDistance(point, EnvironmentElementsPosition, 6f))
            {
                EnvironmentElementsPosition.Add(point);
            }
            numberOfSample--;
        }
    }

    private bool IsDistance(Vector3 point, List<Vector3> ObjectInRoom, float minDistance)
    {
        if (ObjectInRoom.Count == 0) return true;
        foreach (var lamp in ObjectInRoom)
        {
            if (Vector2.Distance(point, lamp) < minDistance)
                return false;
        }
        return true;
    }

    private void BalistaPosition(Vector3Int roomPos, int roomSize)
    {
        int numberOfSample = 50;
        int maxNumberOfBalist = (int)Mathf.Pow(Mathf.CeilToInt(roomSize / 10), 2);
        int numberOfBalist = Random.Range(1, maxNumberOfBalist);
        while (EnvironmentElementsPosition.Count <= numberOfBalist && numberOfSample > 0)
        {
            Vector3 point = roomPos;
            float roomRadius = (RoomSize / 2) * math.pow(2, 0.5f);
            Vector3 random = Random.insideUnitCircle * roomRadius;
            point += random + tileMap.transform.position;
            if (IsPointInLevel(point, 0.75f) && Physics2D.OverlapCircle(portalPosition, 1.5f))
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
        RoomList = RoomList.Select(v =>
            v + new Vector3Int((int)tileMap.transform.position.x, (int)tileMap.transform.position.y, 0)).ToList();
        foreach (var room in RoomList)
        {
            if (NavMesh.CalculatePath(startRoom, room, NavMesh.AllAreas, path))
            {
                float distance = path.corners.Length;
                if (distance > newMaxDistance)
                {
                    newMaxDistance = distance;
                    portalPosition = room;
                    RoomportalPosition = portalPosition;
                }
            }
        }

        int numberOfSample = 50;
        while (numberOfSample > 0)
        {
            Vector3 point = portalPosition;
            float roomRadius = RoomSize / 2 * math.pow(2, 0.5f);
            Vector3 random = Random.insideUnitCircle * roomRadius;
            point += random;
            if (IsPointInLevel(point, 1.5f))
            {
                Instantiate(NextLevelPortal, point, Quaternion.identity);
                portalPosition = point;
                break;
            }

            numberOfSample--;
        }
    }

    private bool IsPointInLevel(Vector3 point, float radius)
    {
        return Physics2D.OverlapPoint(point, groundLayer) && !Physics2D.OverlapCircle(point, radius, wallLayer);
    }

}
