using System.Collections.Generic;
using UnityEngine;

public class CraftingSystem : MonoBehaviour
{
    [SerializeField] private InventorySystem inventorySystem;
    [SerializeField] private InventoryUI inventoryUI;
    [SerializeField] public InventorySlot[] ingredientSlots; 
    [SerializeField] private InventorySlot resultSlot;        
    [SerializeField] private InventoryItemData craftedItem;   
    [SerializeField] private List<InventoryItemData> requiredItems; 
    [SerializeField] private GameObject craftingUIPanel;

    public void OnIngredientChanged()
    {
        
        List<InventoryItemData> current = new List<InventoryItemData>();
        foreach (var slot in ingredientSlots)
        {
            if (slot != null && slot.HasItem())
                current.Add(slot.GetItem());
        }

        if (current.Count == 3 && MatchRecipe(current))
        {
            resultSlot.SetItem(craftedItem);
        }
        else
        {
            resultSlot.ClearSlot();
        }
    }

    private bool MatchRecipe(List<InventoryItemData> current)
    {
        
        List<InventoryItemData> temp = new List<InventoryItemData>(current);
        foreach (var req in requiredItems)
        {
            bool found = false;
            for (int i = 0; i < temp.Count; i++)
            {
                if (temp[i] != null && temp[i].id == req.id)
                {
                    temp.RemoveAt(i);
                    found = true;
                    break;
                }
            }
            if (!found) return false;
        }
        return true;
    }

    public void Craft()
    {
        if (!resultSlot.HasItem()) return;

        foreach (var slot in ingredientSlots)
        {
            var item = slot.GetItem();
            if (item != null)
            {
                inventorySystem.RemoveItem(item);
                slot.ClearSlot();
            }
        }

        inventorySystem.AddItem(craftedItem);
        resultSlot.ClearSlot();
        inventoryUI.UpdateInventoryUI(inventorySystem.GetInventory());

        
        CloseCraftingUI();
    }

    public void CloseCraftingUI()
    {
        if (inventoryUI != null)
            inventoryUI.gameObject.SetActive(false);

        if (craftingUIPanel != null)
            craftingUIPanel.SetActive(false);

        var fpsController = FindObjectOfType<FPSController>();
        if (fpsController != null)
            fpsController.SetMovementEnabled(true);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
