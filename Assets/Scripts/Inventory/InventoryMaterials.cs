using UnityEngine;
using System.Collections.Generic;

public class InventoryMaterials : MonoBehaviour
{
    [Header("Material Data")]
    public List<MaterialData> materials = new List<MaterialData>();

    [Header("Material Icons")]
    public Sprite scrapIcon;
    public Sprite chemicalsIcon;
    public Sprite tapeIcon;
    public Sprite glueIcon;
    public Sprite electricalScrapIcon;
    public Sprite copperIcon;
    public Sprite plasticIcon;
    public Sprite woodIcon;

    public static InventoryMaterials Instance;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        // Build the list when the game starts
        UI_MaterialList.Instance.RefreshList();
    }

    public void AddMaterial(MaterialType type, int amount)
    {
        MaterialData mat = materials.Find(m => m.type == type);
        if (mat != null)
        {
            mat.amount += amount;
        }
        else
        {
            materials.Add(new MaterialData { type = type, amount = amount });
        }

        UI_MaterialList.Instance.RefreshList();
    }

    public int GetAmount(MaterialType type)
    {
        MaterialData mat = materials.Find(m => m.type == type);
        return mat != null ? mat.amount : 0;
    }

    public Sprite GetIcon(MaterialType type)
    {
        switch (type)
        {
            case MaterialType.Scrap: return scrapIcon;
            case MaterialType.Chemicals: return chemicalsIcon;
            case MaterialType.Tape: return tapeIcon;
            case MaterialType.Glue: return glueIcon;
            case MaterialType.ElectricalScrap: return electricalScrapIcon;
            case MaterialType.Copper: return copperIcon;
            case MaterialType.Plastic: return plasticIcon;
            case MaterialType.Wood: return woodIcon;
            default: return null;
        }
    }
}