using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.VisualScripting;

public class InventoryItemUI : MonoBehaviour
{
    public Image iconImage;
    public TextMeshProUGUI quantityText;

    public void Setup(InventoryItem item)
    {
        if(item.materialData != null)
        {
            iconImage.sprite = item.materialData.inventoryIcon;
            quantityText.text = item.quantity.ToString();    
        }
    }
}
