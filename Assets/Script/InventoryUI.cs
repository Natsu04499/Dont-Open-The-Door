using System.Collections.Generic;
using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    public GameObject inventorySlotPrefab; // Prefab pour chaque slot
    public Transform inventoryGrid; // Grille où les slots seront affichés

    private List<GameObject> slots = new List<GameObject>();

    public void UpdateInventoryUI(List<InventoryItemData> inventory)
    {
        // Supprime les anciens slots
        foreach (var slot in slots)
        {
            Destroy(slot);
        }
        slots.Clear();

        // Crée de nouveaux slots
        foreach (var item in inventory)
        {
            GameObject slot = Instantiate(inventorySlotPrefab, inventoryGrid);
            slot.GetComponent<InventorySlot>().SetItem(item);
            slots.Add(slot);
        }
    }
}