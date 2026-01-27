using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class RoomsLevelGenerator : MonoBehaviour
{
    public RandomWalkManyRooms roomsGen;
    public static GridEnum[,] gridHandler;
    public static GridEnum[,] pesymisticRoomArea;
    public static List<Vector3Int> RoomsCenter;
    public int MapWidth = 20;
    public int MapHeight = 20;
    public int MaximumWalkers = 7;
    public int NumberOfRooms;
    public Transform SpawnPoint;
    
    public int roomSize = 8;
    const int minDist = 2;

    private void Awake()
    {
        roomsGen = GetComponent<RandomWalkManyRooms>();
        RoomsCenter = new List<Vector3Int>();
    }

    public void CreateRooms()
    {
        InitGrid();
        for(int i = 0; i < NumberOfRooms; i++)
        {
            Vector2Int pos = GetValidRoomPosition();
            if (i == 0)
                pos = startPosition();
            if (pos.x == -1)
            {
                Debug.Log("Przerwanie");
                continue;
            }
            
            roomsGen.MapMaxX = pos.x + roomSize;
            roomsGen.MapMinX = pos.x;
            roomsGen.MapMaxY = pos.y + roomSize;
            roomsGen.MapMinY = pos.y;
            roomsGen.FillPercentage = 0.7f;
            roomsGen.MaximumWalkers = MaximumWalkers;
            roomsGen.RoomSize = roomSize;
            if (i == 0)
            {
                SpawnPoint.position = new Vector3Int((pos.x + roomSize + pos.x) / 2, (pos.y + roomSize + pos.y) / 2, 0);
            }
            roomsGen.InitializeRoom();
        }
    }
    
    void InitGrid()
    {
        gridHandler = new GridEnum[MapWidth, MapHeight];
        for (int x = 0; x < gridHandler.GetLength(0); x++)
        {
            for (int y = 0; y < gridHandler.GetLength(1); y++)
            {
                gridHandler[x, y] = GridEnum.EMPTY;
            }
        }
        
        pesymisticRoomArea = new GridEnum[MapWidth, MapHeight];
        for (int x = 0; x < pesymisticRoomArea.GetLength(0); x++)
        {
            for (int y = 0; y < pesymisticRoomArea.GetLength(1); y++)
            {
                pesymisticRoomArea[x, y] = GridEnum.EMPTY;
            }
        }
    }
    bool CanPlaceRoom(Vector2Int start)
    {
        int checkFromX = start.x - minDist;
        int checkFromY = start.y - minDist;

        int checkToX = start.x + roomSize + minDist;
        int checkToY = start.y + roomSize + minDist;
        
        if (checkFromX < 0 || checkFromY < 0 || checkToX >= MapWidth || checkToY >= MapHeight)
            return false;

        for (int x = checkFromX; x < checkToX; x++)
        {
            for (int y = checkFromY; y < checkToY; y++)
            {
                if (pesymisticRoomArea[x, y] == GridEnum.FLOOR)
                    return false;
            }
        }

        return true;
    }
    Vector2Int GetValidRoomPosition()
    {
        for (int i = 0; i < 200; i++)
        {
            int x = Random.Range(1, MapWidth - roomSize - 1);
            int y = Random.Range(1, MapHeight - roomSize - 1);

            Vector2Int pos = new Vector2Int(x, y);

            if (CanPlaceRoom(pos))
                return pos;
        }

        return Vector2Int.one * -1;
    }

    Vector2Int startPosition()
    {
        int x = (Random.value > 0.5f) ? 1 : MapWidth - roomSize - 2;
        int y = (Random.value > 0.5f) ? 1 : MapHeight - roomSize - 2;
        return new Vector2Int(x, y);
    }

    public enum GridEnum
    {
        FLOOR,
        EMPTY,
        WALL
    }
}
