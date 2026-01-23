using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class WalkerGenerator : MonoBehaviour
{
    public enum Grid
    {
        FLOOR,
        EMPTY
    }
    
    public Grid[,] gridHandler;
    public List<WalkerObject> Walkers;
    public Tilemap tileMap;
    public Tile Floor;
    public int MapWidth = 20;
    public int MapHeight = 20;

    public int MaximumWalkers = 6;
    public int TileCount = default;
    public float FillPercentage = 0.5f;

    void Start()
    {
        InitializeGrid();
        CreateFloors();
    }

    void InitializeGrid()
    {
        gridHandler = new Grid[MapWidth, MapHeight];
        for (int x = 0; x < gridHandler.GetLength(0); x++)
        {
            for (int y = 0; y < gridHandler.GetLength(1); y++)
            {
                gridHandler[x, y] = Grid.EMPTY;
            }
        }

        Walkers = new List<WalkerObject>();

        Vector3Int roomCenter = new Vector3Int(gridHandler.GetLength(0) / 2, gridHandler.GetLength(1) / 2, 0);

        WalkerObject curWalker = new WalkerObject(new Vector2(roomCenter.x, roomCenter.y), GetDirection());
        gridHandler[roomCenter.x, roomCenter.y] = Grid.FLOOR;
        //Debug.Log(roomCenter);
        tileMap.SetTile(roomCenter, Floor);
        Walkers.Add(curWalker);
        TileCount++;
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
        while ((float)TileCount / (float)gridHandler.Length < FillPercentage)
        {
            for (int i = 0; i < Walkers.Count; i++)
            {
                WalkerObject curWalker = Walkers[i];
                Vector3Int curPos = new Vector3Int((int)curWalker.Position.x, (int)curWalker.Position.y, 0);

                if (gridHandler[curPos.x, curPos.y] != Grid.FLOOR)
                {
                    tileMap.SetTile(curPos, Floor);
                    TileCount++;
                    gridHandler[curPos.x, curPos.y] = Grid.FLOOR;
                }
                curPos += Vector3Int.up;
                if (curPos.y < MapHeight)
                {
                    if (gridHandler[curPos.x, curPos.y] != Grid.FLOOR)
                    {
                        tileMap.SetTile(curPos, Floor);
                        TileCount++;
                        gridHandler[curPos.x, curPos.y] = Grid.FLOOR;   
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
        for (int i = updatedCount -1; i >= 0; i--)
        {
            if (Random.value < 0.5f && Walkers.Count > 1)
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
            if (nextPosition.x < 0 || nextPosition.x >= MapWidth || nextPosition.y < 0 ||
                nextPosition.y >= MapHeight)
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
}

