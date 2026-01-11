using UnityEngine;
using System.Collections.Generic;
using System.Linq;
public class MST : MonoBehaviour
{
    private static List<RoomDist> allPossibleEdges = new List<RoomDist>();
    private static void CreateAllConnect()
    {
        allPossibleEdges.Clear();
        foreach (var i in levelCreator.RoomsCenter)
        {
            foreach (var j in levelCreator.RoomsCenter)
            {
                if (i != j)
                {
                    float dist = DistanceBetweenRooms(new Vector2(i.x, i.y), new Vector2(j.x, j.y));
                    allPossibleEdges.Add(new RoomDist(i,j, dist));
                }
            }
        }
        allPossibleEdges = allPossibleEdges.OrderBy(d => d.distance).ToList();
    }

    private static float DistanceBetweenRooms(Vector2 room1, Vector2 room2)
    {
        return Mathf.Abs(room1.x - room2.x) + Mathf.Abs(room1.y - room2.y);
    }


    public static void Init()
    {
        CreateAllConnect();
        List<RoomDist> KruskalsMst = KruskalsMST(levelCreator.RoomsCenter.Count, allPossibleEdges);
        foreach (var x in KruskalsMst)
        {
            Debug.Log($"room1: {x.room1}, room2: {x.room2}, dist: {x.distance}");
            CreateCorridor.CreateCorridorRooms(x.room1, x.room2);
        }
    }
    
    public static List<RoomDist> KruskalsMST(int V, List<RoomDist> edges) {
        DSU dsu = new DSU(V);
        List<RoomDist> mst = new List<RoomDist>();
        Dictionary<Vector3, int> vectorToId = new Dictionary<Vector3, int>();
        for (int i = 0; i < V; i++) {
            vectorToId[levelCreator.RoomsCenter[i]] = i;
        }
        
        foreach (var e in edges)
        {
            int x = vectorToId[e.room1]; 
            int y = vectorToId[e.room2];
            
            if (dsu.Find(x) != dsu.Find(y)) {
                dsu.Union(x, y);
                mst.Add(e);
                if (mst.Count == V - 1) break;
            }
        }
        return mst;
    }
}

public class RoomDist
{
    public Vector3Int room1;
    public Vector3Int room2;
    public float distance;

    // Konstruktor dla ułatwienia tworzenia nowych wpisów
    public RoomDist(Vector3Int room1, Vector3Int room2, float distance)
    {
        this.room1 = room1;
        this.room2 = room2;
        this.distance = distance;
    }
}

class DSU {
    private int[] parent, rank;

    public DSU(int n) {
        parent = new int[n];
        rank = new int[n];
        for (int i = 0; i < n; i++) {
            parent[i] = i;
            rank[i] = 1;
        }
    }

    public int Find(int i) {
        if (parent[i] != i) {
            parent[i] = Find(parent[i]);
        }
        return parent[i];
    }

    public void Union(int x, int y) {
        int s1 = Find(x);
        int s2 = Find(y);
        if (s1 != s2) {
            if (rank[s1] < rank[s2]) {
                parent[s1] = s2;
            } else if (rank[s1] > rank[s2]) {
                parent[s2] = s1;
            } else {
                parent[s2] = s1;
                rank[s1]++;
            }
        }
    }
}
