using NavMeshPlus.Components;
using UnityEngine;

public class NavMeshInit : MonoBehaviour
{
    public NavMeshSurface surface;

    public void BakeNavMesh()
    {
        if (surface != null)
        {
            surface.RemoveData();
            surface.BuildNavMesh(); 
        }
    }
}
