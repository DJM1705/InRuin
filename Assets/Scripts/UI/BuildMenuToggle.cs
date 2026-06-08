using UnityEngine;

public class BuildMenuToggle : MonoBehaviour
{
    public GameObject categoryPanel;

    public void ToggleMenu()
    {
        bool isActive = categoryPanel.activeSelf;
        categoryPanel.SetActive(!isActive);
    }
}