using System.Collections.Generic;
using UnityEngine;

public class InventorySystem : MonoBehaviour
{
    public List<InventoryItemData> inventory = new List<InventoryItemData>(); 
    public InventoryUI inventoryUI; 

    public void AddItem(InventoryItemData item)
    {
        inventory.Add(item); 
        inventoryUI.UpdateInventoryUI(inventory); 
        Debug.Log($"Objet ramassé : {item.displayName}");
    }
}
