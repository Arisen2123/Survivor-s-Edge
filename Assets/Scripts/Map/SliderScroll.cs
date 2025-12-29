using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class SliderScroll : MonoBehaviour
{
    public float scrollSpeed = 0.1f;
    private Slider slider;

    void Awake()
    {
        slider = GetComponent<Slider>();
    }

    void Update()
    {
        if (Mouse.current == null) return;

        float scroll = Mouse.current.scroll.ReadValue().y;

        if (scroll != 0)
        {
            slider.value += scroll * scrollSpeed * Time.deltaTime;
        }
    }
}
