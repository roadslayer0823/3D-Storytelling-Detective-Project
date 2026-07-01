using System;

[Serializable]
public class InventoryItem
{
    public MaterialData materialData;
    public CraftedItemData craftedItem;
    public int quantity = 1;
}
