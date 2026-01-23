using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class RandomWalkManyRooms : MonoBehaviour
{
    public RoomsLevelGenerator.GridEnum[,] gridHandler;
    public List<WalkerObject> Walkers;
    public Tilemap tileMap;
    public List<Tile> floor;
    public int MapMaxX;
    public int MapMaxY;
    public int MapMinX;
    public int MapMinY;

    public int RoomSize;
    public int MaximumWalkers;
    public int TileCount = default;
    public float FillPercentage;

    public void InitializeRoom()
    {
        TileCount = 0;
        gridHandler = RoomsLevelGenerator.gridHandler;
        Walkers = new List<WalkerObject>();
        for (int i = MapMinX; i <= MapMaxX; i++)
        {
            for (int j = MapMinY; j <= MapMaxY; j++)
            {
                RoomsLevelGenerator.pesymisticRoomArea[i, j] = RoomsLevelGenerator.GridEnum.FLOOR;
            }
        }

        Vector3Int roomCenter = new Vector3Int((MapMaxX + MapMinX) / 2, (MapMaxY + MapMinY) / 2, 0);
        WalkerObject curWalker = new WalkerObject(new Vector2(roomCenter.x, roomCenter.y), GetDirection());
        gridHandler[roomCenter.x, roomCenter.y] = RoomsLevelGenerator.GridEnum.FLOOR;
        tileMap.SetTile(roomCenter, GetFloorTile());

        RoomsLevelGenerator.RoomsCenter.Add(roomCenter);

        Walkers.Add(curWalker);
        TileCount++;
        CreateFloors();
    }

    private Tile GetFloorTile()
    {
        int randomTile = Random.Range(0, floor.Count);
        return floor[randomTile];
    }

    Vector2 GetDirection()
    {
        int choice = Random.Range(0, 4);

        switch (choice)
        {
            case 0:
                return Vector2.down;
            case 1:
                return Vector2.left;
            case 2:
                return Vector2.up;
            case 3:
                return Vector2.right;
            default:
                return Vector2.zero;
        }
    }

    public void CreateFloors()
    {
        int safetyIterator = 0;
        while ((float)TileCount / (float)(RoomSize * RoomSize) < FillPercentage && safetyIterator < 5000)
        {
            safetyIterator++;
            for (int i = 0; i < Walkers.Count; i++)
            {
                WalkerObject curWalker = Walkers[i];
                Vector3Int curPos = new Vector3Int((int)curWalker.Position.x, (int)curWalker.Position.y, 0);

                if (gridHandler[curPos.x, curPos.y] != RoomsLevelGenerator.GridEnum.FLOOR)
                {
                    tileMap.SetTile(curPos, GetFloorTile());
                    TileCount++;
                    gridHandler[curPos.x, curPos.y] = RoomsLevelGenerator.GridEnum.FLOOR;
                }

                curPos += Vector3Int.up;
                if (curPos.y < MapMaxY - 1)
                {
                    if (gridHandler[curPos.x, curPos.y] != RoomsLevelGenerator.GridEnum.FLOOR)
                    {
                        tileMap.SetTile(curPos, GetFloorTile());
                        TileCount++;
                        gridHandler[curPos.x, curPos.y] = RoomsLevelGenerator.GridEnum.FLOOR;
                    }
                }

                curPos += Vector3Int.right;
                if (curPos.x < MapMaxX - 1)
                {
                    if (gridHandler[curPos.x, curPos.y] != RoomsLevelGenerator.GridEnum.FLOOR)
                    {
                        tileMap.SetTile(curPos, GetFloorTile());
                        TileCount++;
                        gridHandler[curPos.x, curPos.y] = RoomsLevelGenerator.GridEnum.FLOOR;
                    }
                }
            }

            ChanceToRemove();
            ChanceToRedirect();
            ChanceToCreate();
            UpdatePosition();
        }
    }

    void ChanceToRemove()
    {
        int updatedCount = Walkers.Count;
        for (int i = updatedCount - 1; i >= 0; i--)
        {
            if (Random.value < 0.4f && Walkers.Count > 1)
            {
                Walkers.RemoveAt(i);
            }
        }
    }

    void ChanceToRedirect()
    {
        for (int i = 0; i < Walkers.Count; i++)
        {
            if (Random.value < 0.5f)
            {
                WalkerObject curWalker = Walkers[i];
                curWalker.Direction = GetDirection();
                Walkers[i] = curWalker;
            }
        }
    }

    void ChanceToCreate()
    {
        int updatedCount = Walkers.Count;
        for (int i = 0; i < updatedCount; i++)
        {
            if (Random.value < 0.5f && Walkers.Count < MaximumWalkers)
            {
                Vector2 newDirection = GetDirection();
                Vector2 newPosition = Walkers[i].Position;

                WalkerObject newWalker = new WalkerObject(newPosition, newDirection);
                Walkers.Add(newWalker);
            }
        }
    }

    void UpdatePosition()
    {
        for (int i = 0; i < Walkers.Count; i++)
        {
            Vector2 nextPosition = Walkers[i].Position + Walkers[i].Direction;
            if (nextPosition.x < MapMinX || nextPosition.x >= MapMaxX || nextPosition.y < MapMinY ||
                nextPosition.y >= MapMaxY)
            {
                if (Walkers.Count > 1)
                {
                    Walkers.RemoveAt(i);
                    i--;
                }
                else
                {
                    Walkers[i].Direction = GetDirection();
                }
            }
            else
                Walkers[i].Position = nextPosition;
        }
    }

    public List<Tile> GetTileFloorList()
    {
        return floor;
    }
}

