using UnityEngine;

[CreateAssetMenu(fileName = "New Material", menuName = "Data/Material")]
public class MaterialData : ScriptableObject
{
    public string id;
    public string materialName;
    public string description;
    public int basePrice;
    public MaterialRarity rarity;
    public GameObject pickupPrefab;
    public GameObject inventoryItemUIPrefab;
    public Color color = Color.white;
    public Sprite materialImage;
    public Sprite inventoryIcon;
}
public enum MaterialRarity {Common, Uncommon, Rare, Epic, Legendary}
