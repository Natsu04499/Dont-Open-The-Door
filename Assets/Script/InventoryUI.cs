using System.Collections.Generic;
using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] private List<Transform> inventorySlots; // Liste des slots d'inventaire

    public void UpdateInventoryUI(List<InventoryItemData> inventory)
    {
        // Réinitialiser les slots
        foreach (var slot in inventorySlots)
        {
            var slotComponent = slot.GetComponent<InventorySlot>();
            if (slotComponent != null)
            {
                slotComponent.ClearSlot(); // Efface l'icône précédente
            }
            else
            {
                Debug.LogError($"Le slot {slot.name} n'a pas de composant InventorySlot !");
            }
        }

        // Ajouter les objets dans les slots
        for (int i = 0; i < inventory.Count; i++)
        {
            if (i < inventorySlots.Count) // S'assurer qu'on ne dépasse pas le nombre de slots
            {
                var slotComponent = inventorySlots[i].GetComponent<InventorySlot>();
                if (slotComponent != null)
                {
                    slotComponent.SetItem(inventory[i]); // Assigner l'objet au slot
                    Debug.Log($"Objet ajouté au slot {inventorySlots[i].name} : {inventory[i].displayName}");
                }
                else
                {
                    Debug.LogError($"Le slot {inventorySlots[i].name} n'a pas de composant InventorySlot !");
                }
            }
            else
            {
                Debug.LogWarning("Pas assez de slots pour afficher tous les objets !");
            }
        }
    }
}