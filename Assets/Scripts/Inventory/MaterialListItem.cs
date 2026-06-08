using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class MaterialListItem : MonoBehaviour
{
    [Header("UI References")]
    public TMP_Text nameText;
    public TMP_Text amountText;
    public Image materialImage;

    public void Setup(MaterialType type, int amount, Sprite icon)
    {
        nameText.text = type.ToString();
        amountText.text = amount.ToString();
        materialImage.sprite = icon;
    }
}