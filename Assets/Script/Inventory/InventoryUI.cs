using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using System.Runtime.CompilerServices;

public class InventoryUI : MonoBehaviour
{
    public GameObject inventoryPanel;
    public Transform contentParent;
    public GameObject slotPrefab;

    private PlayerInventory playerInventory;
    private List<InventorySlot> slots = new List<InventorySlot>();
    private PlayerInput playerInput;
    private InputAction inventoryAction;

    void Start() 
    {
        playerInput = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerInput>();
        if(playerInput != null)
        {
            inventoryAction = playerInput.actions.FindAction("Inventory");
            if(inventoryAction != null)
            {
                inventoryAction.performed += OnInventoryPressed;
            }
        }
        playerInventory = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerInventory>();
        inventoryPanel.SetActive(false);
        CreateSlots();    
    }

    private void OnInventoryPressed(InputAction.CallbackContext context)
    {
        inventoryPanel.SetActive(!inventoryPanel.activeSelf);
        if (inventoryPanel.activeSelf)
        {
            RefreshInventory();
        }
    }

    void OnDestroy()
    {
        if(inventoryAction != null)
        {
            inventoryAction.performed -= OnInventoryPressed;
        }
    }

    private void CreateSlots()
    {
        for(int i = 0; i < 20; i++)
        {
            GameObject newSlot = Instantiate(slotPrefab, contentParent);
            slots.Add(newSlot.GetComponent<InventorySlot>());
        }
    }

    public void RefreshInventory()
    {
        foreach(InventorySlot slot in slots)
        {
            slot.ClearSlot();
        }

        int index = 0;
        foreach(InventoryItem item in playerInventory.materials)
        {
            if(index < slots.Count)
            {
                slots[index].SetItem(item);
                index++;
            }
        }
    }
}
