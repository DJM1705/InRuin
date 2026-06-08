using UnityEngine;
using UnityEngine.InputSystem;

public class CameraZoom : MonoBehaviour
{
    [Header("Zoom Settings")]
    public float zoomSpeed = 5f;
    public float[] zoomSizes = { 5f, 8f, 12f }; // orthographic sizes

    private int zoomIndex = 0;
    private Camera cam;

    void Awake()
    {
        cam = GetComponent<Camera>();
    }

    void Update()
    {
        HandleZoom();
        SmoothZoom();
    }

    void HandleZoom()
    {
        float scroll = Mouse.current.scroll.ReadValue().y;

        if (scroll > 0) zoomIndex--;
        if (scroll < 0) zoomIndex++;

        zoomIndex = Mathf.Clamp(zoomIndex, 0, zoomSizes.Length - 1);
    }

    void SmoothZoom()
    {
        cam.orthographicSize = Mathf.Lerp(
            cam.orthographicSize,
            zoomSizes[zoomIndex],
            zoomSpeed * Time.deltaTime
        );
    }
}