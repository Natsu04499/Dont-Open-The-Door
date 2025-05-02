using System.Collections.Generic;
using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] private GameObject inventorySlotPrefab; 
    [SerializeField] private Transform inventoryGrid; 

    private List<GameObject> slots = new List<GameObject>();

    public void UpdateInventoryUI(List<InventoryItemData> inventory)
    {
       
        foreach (var slot in slots)
        {
            Destroy(slot);
        }
        slots.Clear();

      
        foreach (var item in inventory)
        {
            GameObject slot = Instantiate(inventorySlotPrefab, inventoryGrid);
            slot.GetComponent<InventorySlot>().SetItem(item);
            slots.Add(slot);
        }
    }
}