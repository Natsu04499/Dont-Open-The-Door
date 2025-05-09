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
}
