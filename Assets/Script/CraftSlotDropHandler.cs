using UnityEngine;
using UnityEngine.EventSystems;

public class CraftSlotDropHandler : MonoBehaviour, IDropHandler
{
    public InventorySlot slot;

    public void OnDrop(PointerEventData eventData)
    {
        var dragged = eventData.pointerDrag?.GetComponent<DraggableItem>();
        if (dragged != null && slot != null)
        {
            Debug.Log($"[CraftSlotDropHandler] Drop de {dragged.GetCurrentItemData()?.displayName ?? "null"} dans {slot.name}");

            var inventorySystem = FindObjectOfType<InventorySystem>();
            if (inventorySystem != null)
            {
                Debug.Log("[CraftSlotDropHandler] Retrait de l'item de l'inventaire.");
                inventorySystem.RemoveItem(dragged.GetCurrentItemData());
            }

            slot.SetItem(dragged.GetCurrentItemData());

            dragged.transform.SetParent(slot.transform, false);
            dragged.transform.localPosition = Vector3.zero;
            dragged.slot = slot;

            var crafting = FindObjectOfType<CraftingSystem>();
            if (crafting != null)
            {
                Debug.Log("[CraftSlotDropHandler] OnIngredientChanged appelé.");
                crafting.OnIngredientChanged();
            }
        }
        else
        {
            Debug.LogWarning("[CraftSlotDropHandler] Drop échoué : dragged ou slot null.");
        }
    }
}
