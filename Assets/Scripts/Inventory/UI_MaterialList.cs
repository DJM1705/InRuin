using UnityEngine;

public class UI_MaterialList : MonoBehaviour
{
    public static UI_MaterialList Instance;

    public Transform listParent;
    public GameObject listItemPrefab;

    void Awake()
    {
        Instance = this;
    }

    public void RefreshList()
    {
        foreach (Transform child in listParent)
            Destroy(child.gameObject);

        foreach (var mat in InventoryMaterials.Instance.materials)
        {
            GameObject item = Instantiate(listItemPrefab, listParent);
            Sprite icon = InventoryMaterials.Instance.GetIcon(mat.type);
            item.GetComponent<MaterialListItem>().Setup(mat.type, mat.amount, icon);
        }
    }
}