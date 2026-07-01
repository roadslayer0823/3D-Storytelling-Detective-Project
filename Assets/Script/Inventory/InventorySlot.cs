using UnityEngine;

public class InventorySlot : MonoBehaviour
{
    public Transform itemContainer;

    private GameObject currentItemUI;

    public void SetItem(InventoryItem item)
    {
        if(currentItemUI != null)
        {
            Destroy(currentItemUI);
        }

        if(item == null || item.materialData == null) return;

        if(item.materialData.inventoryItemUIPrefab != null)
        {
            currentItemUI = Instantiate(item.materialData.inventoryItemUIPrefab, itemContainer);

            InventoryItemUI itemUI = currentItemUI.GetComponent<InventoryItemUI>();
            if(itemUI != null)
            {
                itemUI.Setup(item);
            }
        }
    }

    public void ClearSlot()
    {
        if(currentItemUI != null)
        {
            Destroy(currentItemUI);
        }
    }
}
