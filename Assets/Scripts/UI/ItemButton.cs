using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ItemButton : MonoBehaviour
{
    public TMP_Text nameText;
    public Image itemImage;
    private BuildableItem itemData;

    public void Setup(BuildableItem data)
    {
        itemData = data;
        nameText.text = data.itemName;
        itemImage.sprite = data.icon;
    }

    public void OnClick()
    {
        BuildManager.Instance.StartPlacing(itemData);
    }
}