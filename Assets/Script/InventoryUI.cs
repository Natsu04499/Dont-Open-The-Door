using System.Collections.Generic;
using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] private List<Transform> inventorySlots; 
    [SerializeField] private GameObject draggableItemPrefab; 

    public void UpdateInventoryUI(List<InventoryItemData> inventory)
    {

        foreach (var slot in inventorySlots)
        {
            var slotComponent = slot.GetComponent<InventorySlot>();
            if (slotComponent != null)
            {
                slotComponent.ClearSlot();
            }
            else
            {
                Debug.LogError($"Le slot {slot.name} n'a pas de composant InventorySlot !");
            }
        }


        for (int i = 0; i < inventory.Count; i++)
        {
            if (i < inventorySlots.Count)
            {
                var slotComponent = inventorySlots[i].GetComponent<InventorySlot>();
                if (slotComponent != null)
                {
                    slotComponent.SetItem(inventory[i]);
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