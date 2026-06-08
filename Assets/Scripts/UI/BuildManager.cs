using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class BuildManager : MonoBehaviour
{
    public static BuildManager Instance;

    public List<BuildableItem> allItems = new List<BuildableItem>();

    private BuildableItem currentItem;
    private GameObject previewObject;
    private bool isPlacing = false;

    // LayerMask for BuildArea
    public LayerMask buildAreaMask;

    void Awake()
    {
        Instance = this;
    }

    public void StartPlacing(BuildableItem item)
    {
        currentItem = item;
        isPlacing = true;

        previewObject = Instantiate(item.prefab);

        // Disable ALL scripts on preview so it can't shoot
        foreach (var comp in previewObject.GetComponentsInChildren<MonoBehaviour>())
            comp.enabled = false;

        // Disable colliders so preview doesn't block clicks
        foreach (var col in previewObject.GetComponentsInChildren<Collider2D>())
            col.enabled = false;

        // Start preview as semi-transparent white
        SetPreviewColor(previewObject, new Color(1f, 1f, 1f, 0.5f));
    }

    void Update()
    {
        if (!isPlacing || currentItem == null)
            return;

        // Mouse world position (new Input System)
        Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(mouseScreenPos);
        mouseWorldPos.z = 0;

        previewObject.transform.position = mouseWorldPos;

        // -------------------------
        // BuildArea check (layer-based)
        // -------------------------
        Collider2D areaHit = Physics2D.OverlapPoint(mouseWorldPos, buildAreaMask);
        bool insideBuildArea = areaHit != null;

        // -------------------------
        // Tint preview every frame
        // -------------------------
        if (insideBuildArea)
            SetPreviewColor(previewObject, new Color(1f, 1f, 1f, 0.5f));   // valid = white
        else
            SetPreviewColor(previewObject, new Color(1f, 0f, 0f, 0.5f));   // invalid = red

        // -------------------------
        // Place ONLY inside BuildArea
        // -------------------------
        if (Mouse.current.leftButton.wasPressedThisFrame && insideBuildArea)
        {
            Instantiate(currentItem.prefab, mouseWorldPos, Quaternion.identity);
            CancelPlacement();
        }

        // Right click to cancel
        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            CancelPlacement();
        }
    }

    void CancelPlacement()
    {
        if (previewObject != null)
            Destroy(previewObject);

        currentItem = null;
        isPlacing = false;
    }

    void SetPreviewColor(GameObject obj, Color color)
    {
        foreach (var renderer in obj.GetComponentsInChildren<SpriteRenderer>())
            renderer.color = color;
    }

    public List<BuildableItem> GetItemsInCategory(string category)
    {
        List<BuildableItem> itemsInCategory = new List<BuildableItem>();

        foreach (BuildableItem item in allItems)
        {
            if (item.category == category)
                itemsInCategory.Add(item);
        }

        return itemsInCategory;
    }
}