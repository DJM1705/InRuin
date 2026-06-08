using UnityEngine;

[CreateAssetMenu(menuName = "Build/Buildable Item")]
public class BuildableItem : ScriptableObject
{
    public string itemName;
    public string category;
    public Sprite icon;
    public GameObject prefab;
}