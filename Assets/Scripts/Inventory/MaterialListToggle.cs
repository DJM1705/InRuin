using UnityEngine;

public class MaterialListToggle : MonoBehaviour
{
    public GameObject materialListPanel;

    public void ToggleList()
    {
        bool isActive = materialListPanel.activeSelf;
        materialListPanel.SetActive(!isActive);
    }
}