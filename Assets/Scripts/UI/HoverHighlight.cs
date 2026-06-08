using UnityEngine;
using UnityEngine.InputSystem;

public class HoverHighlight : MonoBehaviour
{
    private GameObject outline;
    private GameObject rangeCircle;
    private Camera cam;

    void Start()
    {
        outline = transform.Find("Outline")?.gameObject;
        rangeCircle = transform.Find("RangeCircle")?.gameObject;

        if (outline != null) outline.SetActive(false);
        if (rangeCircle != null) rangeCircle.SetActive(false);

        cam = Camera.main;
    }

    void Update()
    {
        Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
        Vector3 mouseWorldPos = cam.ScreenToWorldPoint(mouseScreenPos);
        mouseWorldPos.z = 0;

        // Get ALL colliders under the mouse
        Collider2D[] hits = Physics2D.OverlapPointAll(mouseWorldPos);

        bool hovering = false;

        foreach (var h in hits)
        {
            // Only count hover if THIS turret's root collider is hit
            if (h.gameObject == gameObject)
            {
                hovering = true;
                break;
            }
        }

        if (outline != null) outline.SetActive(hovering);
        if (rangeCircle != null) rangeCircle.SetActive(hovering);
    }
}