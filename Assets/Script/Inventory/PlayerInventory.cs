using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    public List<InventoryItem> materials = new List<InventoryItem>();
    public void AddMaterial(MaterialData material, int qty = 1)
    {
        if(material == null) return;

        InventoryItem existing = materials.Find(item => item.materialData == material);

        if(existing != null)
        {
            existing.quantity += qty;
            Debug.Log($"Added {qty} x {material.materialName} (Total: {existing.quantity})");
        }
        else
        {
            InventoryItem newItem = new InventoryItem
            {
                materialData = material,
                quantity = qty
            };
            materials.Add(newItem);
            Debug.Log($"Added new item: {qty} x {material.materialName}");
        }
    }
} 
