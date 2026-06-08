using UnityEngine;
using System.Collections.Generic;

public class CategoryPanelManager : MonoBehaviour
{
    public List<GameObject> itemPanels = new List<GameObject>();

    public void ShowOnly(GameObject panelToShow)
    {
        foreach (GameObject panel in itemPanels)
        {
            panel.SetActive(panel == panelToShow);
        }
    }
}