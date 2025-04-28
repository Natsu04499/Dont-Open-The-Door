using System.Collections.Generic;
using UnityEngine;

public class InventorySystem : MonoBehaviour
{
    public List<InventoryItemData> inventory = new List<InventoryItemData>(); // Liste des objets
    public InventoryUI inventoryUI; // Référence à l'UI de l'inventaire

    public void AddItem(InventoryItemData item)
    {
        inventory.Add(item); // Ajoute l'objet à la liste
        inventoryUI.UpdateInventoryUI(inventory); // Met à jour l'UI
        Debug.Log($"Objet ramassé : {item.displayName}");
    }
}
