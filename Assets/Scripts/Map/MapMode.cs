using UnityEngine;
using UnityEngine.UI;

public class MapMode : MonoBehaviour
{
    public Camera MapCamera;
    public RenderTexture MinimapTexture;
    public RenderTexture FullmapTexture;

    public GameObject MinimapUI;
    public Slider slider;
    
    private void OnEnable()
    {
        MapCamera.targetTexture = FullmapTexture;
        //MapCamera.GetComponent<MinimapFollow>().enabled = false;
        MinimapUI.SetActive(false);
        slider.minValue = 2f;
        slider.maxValue = 40f;
        slider.value = MapCamera.orthographicSize;
    }

    private void Update()
    {
        MapCamera.orthographicSize = slider.value;
    }

    private void OnDisable()
    {
        if (MapCamera != null)
        {
            MapCamera.targetTexture = MinimapTexture;
            //MapCamera.GetComponent<MinimapFollow>().enabled = true;
            MapCamera.orthographicSize = 8f;
            MinimapUI.SetActive(true);
        }
    }
}
