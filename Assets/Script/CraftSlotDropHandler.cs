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
         
            var inventorySystem = FindObjectOfType<InventorySystem>();
            if (inventorySystem != null)
                inventorySystem.RemoveItem(dragged.itemData);

           
            slot.SetItem(dragged.itemData);

            // Déplace le DraggableItem dans le slot de craft et centre-le
            dragged.transform.SetParent(slot.transform, false);
            dragged.transform.localPosition = Vector3.zero;
        }
    }
}
