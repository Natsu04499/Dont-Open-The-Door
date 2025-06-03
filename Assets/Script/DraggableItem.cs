using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DraggableItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler
{
    public InventoryItemData itemData;
    public InventorySlot slot; // Reference to the slot this item is in
    private CanvasGroup canvasGroup;
    private Transform originalParent;
    private Vector2 originalPosition;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        originalParent = transform.parent;
        originalPosition = transform.position;
        canvasGroup.blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        transform.position = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = true;
        // Si pas déposé sur un slot, retourne à la position d'origine
        if (transform.parent == originalParent)
            transform.position = originalPosition;
        // Sinon, il reste dans le slot de craft
    }

    public void OnDrop(PointerEventData eventData)
    {
        var dragged = eventData.pointerDrag?.GetComponent<DraggableItem>();
        if (dragged != null && slot != null)
        {
            // Retire l'item de l'inventaire
            var inventorySystem = FindObjectOfType<InventorySystem>();
            if (inventorySystem != null)
                inventorySystem.RemoveItem(dragged.itemData);

            // Place l'item dans le slot de craft
            slot.SetItem(dragged.itemData);

            // Déplace le DraggableItem dans le slot de craft
            dragged.transform.SetParent(slot.transform, false);
            dragged.transform.localPosition = Vector3.zero;

            // Notifie le CraftingSystem
            var crafting = FindObjectOfType<CraftingSystem>();
            if (crafting != null)
                crafting.OnIngredientChanged();
        }
    }
}
