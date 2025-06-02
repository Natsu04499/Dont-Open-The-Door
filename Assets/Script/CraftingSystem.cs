using System.Collections.Generic;
using UnityEngine;

public class CraftingSystem : MonoBehaviour
{
    [SerializeField] private InventorySystem inventorySystem;
    [SerializeField] private InventoryUI inventoryUI;
    [SerializeField] private InventorySlot[] ingredientSlots; // 3 slots de craft
    [SerializeField] private InventorySlot resultSlot;        // slot résultat
    [SerializeField] private InventoryItemData craftedItem;   // l'objet à obtenir
    [SerializeField] private List<InventoryItemData> requiredItems; // les 3 objets nécessaires

    public void OnIngredientChanged()
    {
        // Vérifie si les 3 bons objets sont présents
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
        // Vérifie que chaque requiredItems est présent dans current (ordre indifférent)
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

        // Retire les ingrédients de l'inventaire
        foreach (var slot in ingredientSlots)
        {
            var item = slot.GetItem();
            if (item != null)
            {
                inventorySystem.RemoveItem(item);
                slot.ClearSlot();
            }
        }

        // Ajoute l'objet crafté à l'inventaire
        inventorySystem.AddItem(craftedItem);
        resultSlot.ClearSlot();
        inventoryUI.UpdateInventoryUI(inventorySystem.GetInventory());
    }
}
