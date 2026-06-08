using UnityEngine;

public class CategoryButton : MonoBehaviour
{
    public GameObject itemPanel;
    public GameObject itemPrefab;
    public string categoryName;

    [System.Obsolete]
    public void ShowItems()
    {
        CategoryPanelManager manager = FindObjectOfType<CategoryPanelManager>();
        manager.ShowOnly(itemPanel);

        foreach (Transform child in itemPanel.transform)
            Destroy(child.gameObject);

        foreach (var item in BuildManager.Instance.GetItemsInCategory(categoryName))
        {
            GameObject obj = Instantiate(itemPrefab, itemPanel.transform);
            obj.GetComponent<ItemButton>().Setup(item);
        }

        itemPanel.SetActive(true);
    }
}