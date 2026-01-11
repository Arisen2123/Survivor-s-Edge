using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using Random = UnityEngine.Random;

public class levelCreator : MonoBehaviour
{
    public RandomWalkManyRooms roomsGen;
    public static GridEnum[,] gridHandler;
    public static GridEnum[,] pesymisticRoomArea;
    //public Tilemap tileMap;
    public static List<Vector3Int> RoomsCenter;
    public int MapWidth = 20;
    public int MapHeight = 20;
    public int NumberOfRooms;
    
    public int ROOM_SIZE = 8;
    const int MIN_DIST = 2;

    private void Awake()
    {
        roomsGen = GetComponent<RandomWalkManyRooms>();
        RoomsCenter = new List<Vector3Int>();
    }

    void Start()
    {
        InitGrid();
        for(int i = 0; i < NumberOfRooms; i++)
        {
            Vector2Int pos = GetValidRoomPosition();
            if (pos.x == -1)
            {
                Debug.Log("Przerwanie");
                continue;
            }

            if (pesymisticRoomArea[0,0] == GridEnum.EMPTY)
                pos = Vector2Int.zero;
            
            roomsGen.MapMaxX = pos.x + ROOM_SIZE;
            roomsGen.MapMinX = pos.x;
            roomsGen.MapMaxY = pos.y + ROOM_SIZE;
            roomsGen.MapMinY = pos.y;
            roomsGen.FillPercentage = 0.7f;
            roomsGen.MaximumWalkers = 7;
            roomsGen.RoomSize = ROOM_SIZE;
            roomsGen.InitializeRoom();
            //GenFloorFast(new Vector3Int(pos.x, pos.y, 0));
        }
        MST.Init();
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
        int checkFromX = start.x - MIN_DIST;
        int checkFromY = start.y - MIN_DIST;

        int checkToX = start.x + ROOM_SIZE + MIN_DIST;
        int checkToY = start.y + ROOM_SIZE + MIN_DIST;
        
        if (checkFromX < 0 || checkFromY < 0 ||
            checkToX >= MapWidth || checkToY >= MapHeight)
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
            int x = Random.Range(0, MapWidth - ROOM_SIZE);
            int y = Random.Range(0, MapHeight - ROOM_SIZE);

            Vector2Int pos = new Vector2Int(x, y);

            if (CanPlaceRoom(pos))
                return pos;
        }

        return Vector2Int.one * -1;
    }
    

    public enum GridEnum
    {
        FLOOR,
        EMPTY,
        WALL
    }
}
