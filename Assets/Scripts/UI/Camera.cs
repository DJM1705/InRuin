using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float dragSpeed = 0.5f;
    public float edgeSpeed = 10f;
    public float edgeThickness = 20f;

    [Header("Zoom Settings")]
    public float zoomSpeed = 5f;
    public float[] zoomSizes = { 5f, 8f, 12f };
    private int zoomIndex = 0;

    [Header("Camera Bounds")]
    public BoxCollider2D playArea; // Assign GroundOuter here

    private InputSystem_Actions input;
    private Vector2 mousePos;
    private bool isDragging;
    private Vector3 lastMouseWorld;
    private float camHalfHeight;
    private float camHalfWidth;

    void Awake()
    {
        input = new InputSystem_Actions();
        input.Camera.Enable();

        input.Camera.Look.performed += ctx => mousePos = ctx.ReadValue<Vector2>();
        input.Camera.Drag.performed += ctx => StartDrag();
        input.Camera.Drag.canceled += ctx => EndDrag();
    }

    void Start()
    {
        Camera cam = Camera.main;
        camHalfHeight = cam.orthographicSize;
        camHalfWidth = camHalfHeight * cam.aspect;
    }

    void Update()
    {
        HandleZoom();

        if (isDragging)
            DragCamera();

        EdgeScroll();

        ApplyZoom();

        ClampCamera();
    }

    // ---------------- MOVEMENT ----------------
    void StartDrag()
    {
        isDragging = true;
        lastMouseWorld = GetMouseWorldPosition();
    }

    void EndDrag()
    {
        isDragging = false;
    }

    void DragCamera()
    {
        Vector3 currentMouseWorld = GetMouseWorldPosition();
        Vector3 delta = lastMouseWorld - currentMouseWorld;
        transform.position += new Vector3(delta.x, delta.y, 0) * dragSpeed;
        lastMouseWorld = currentMouseWorld;
    }

    void EdgeScroll()
    {
        Vector3 move = Vector3.zero;

        float leftEdge = edgeThickness;
        float rightEdge = Screen.width - edgeThickness;
        float bottomEdge = edgeThickness;
        float topEdge = Screen.height - edgeThickness;

        // Horizontal (X) — fixed direction
        if (mousePos.x <= leftEdge)
            move.x -= 1;
        if (mousePos.x >= rightEdge)
            move.x += 1;

        // Vertical (Y) — fixed direction
        if (mousePos.y >= topEdge)
            move.y += 1;
        if (mousePos.y <= bottomEdge)
            move.y -= 1;

        transform.position += new Vector3(move.x, move.y, 0).normalized * edgeSpeed * Time.deltaTime;
    }

    Vector3 GetMouseWorldPosition()
    {
        Ray ray = Camera.main.ScreenPointToRay(mousePos);
        Plane ground = new Plane(Vector3.up, Vector3.zero);
        ground.Raycast(ray, out float distance);
        return ray.GetPoint(distance);
    }

    // ---------------- ZOOM ----------------
    void HandleZoom()
    {
        float scroll = Mouse.current.scroll.ReadValue().y;
        if (scroll > 0) zoomIndex--;
        if (scroll < 0) zoomIndex++;
        zoomIndex = Mathf.Clamp(zoomIndex, 0, zoomSizes.Length - 1);
    }

    void ApplyZoom()
    {
        Camera cam = Camera.main;
        cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, zoomSizes[zoomIndex], zoomSpeed * Time.deltaTime);
        camHalfHeight = cam.orthographicSize;
        camHalfWidth = camHalfHeight * cam.aspect;
    }

    // ---------------- CLAMP ----------------
    void ClampCamera()
    {
        if (playArea == null) return;

        Bounds b = playArea.bounds;

        float minX = b.min.x + camHalfWidth;
        float maxX = b.max.x - camHalfWidth;
        float minY = b.min.y + camHalfHeight;
        float maxY = b.max.y - camHalfHeight;

        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        pos.y = Mathf.Clamp(pos.y, minY, maxY);
        transform.position = pos;
    }
}