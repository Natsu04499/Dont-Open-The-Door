using System.Collections.Generic;
using UnityEngine;

public class InventorySystem : MonoBehaviour
{
    [SerializeField] private List<InventoryItemData> inventory = new List<InventoryItemData>(); 
    [SerializeField] private InventoryUI inventoryUI; 

    public void AddItem(InventoryItemData item)
    {
        inventory.Add(item); 
        inventoryUI.UpdateInventoryUI(inventory); 
        Debug.Log($"Objet ramassé : {item.displayName}");
    }
}
