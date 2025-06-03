using System;
using System.Collections.Generic;
using UnityEngine;

public class InventorySystem : MonoBehaviour
{
    [SerializeField] private List<InventoryItemData> inventory = new List<InventoryItemData>(); 
    [SerializeField] private InventoryUI inventoryUI; 

    public void AddItem(InventoryItemData item)
    {
        if (item == null)
        {
            Debug.LogError("Item ajouté est null !");
            return;
        }

        inventory.Add(item);
        inventoryUI.UpdateInventoryUI(inventory);
        Debug.Log($"Objet ramassé : {item.displayName}, Icône : {item.icon}");
    }

    public bool HasItem(string itemId)
    {
        foreach (var item in inventory)
        {
            if (item != null && item.id == itemId)
                return true;
        }
        return false;
    }

    public List<InventoryItemData> GetInventory()
    {
        return inventory;
    }

    public void RemoveItem(InventoryItemData item)
    {
        if (item != null && inventory.Contains(item))
        {
            inventory.Remove(item);
            inventoryUI.UpdateInventoryUI(inventory);
        }
    }
}
