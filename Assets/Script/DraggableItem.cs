using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DraggableItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler
{
    public InventorySlot slot; // assigné automatiquement par InventoryUI lors de l'affichage

    private CanvasGroup canvasGroup;
    private Transform originalParent;
    private Vector2 originalPosition;

    public InventoryItemData GetCurrentItemData()
    {
        return slot != null ? slot.GetItem() : null;
    }

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        Debug.Log($"[DraggableItem] OnBeginDrag : {GetCurrentItemData()?.displayName ?? "null"} depuis {slot?.name ?? "null"}");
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
        Debug.Log($"[DraggableItem] OnEndDrag : {GetCurrentItemData()?.displayName ?? "null"} sur {transform.parent?.name ?? "null"}");
        canvasGroup.blocksRaycasts = true;
        if (transform.parent == originalParent)
        {
            Debug.Log("[DraggableItem] Item non déplacé, retour à la position d'origine.");
            transform.position = originalPosition;
        }
        else
        {
            Debug.Log("[DraggableItem] Item déplacé dans un nouveau slot.");
        }
    }

    public void OnDrop(PointerEventData eventData)
    {
        Debug.Log($"[DraggableItem] OnDrop sur {slot?.name ?? "null"}");
        var dragged = eventData.pointerDrag?.GetComponent<DraggableItem>();
        if (dragged != null && slot != null)
        {
            Debug.Log($"[DraggableItem] Drop de {dragged.GetCurrentItemData()?.displayName ?? "null"} dans {slot.name}");

            var inventorySystem = FindObjectOfType<InventorySystem>();
            if (inventorySystem != null)
            {
                Debug.Log("[DraggableItem] Retrait de l'item de l'inventaire.");
                inventorySystem.RemoveItem(dragged.GetCurrentItemData());
            }

            slot.SetItem(dragged.GetCurrentItemData());

            dragged.transform.SetParent(slot.transform, false);
            dragged.transform.localPosition = Vector3.zero;
            dragged.slot = slot;

            var crafting = FindObjectOfType<CraftingSystem>();
            if (crafting != null)
            {
                Debug.Log("[DraggableItem] OnIngredientChanged appelé.");
                crafting.OnIngredientChanged();
            }
        }
        else
        {
            Debug.LogWarning("[DraggableItem] Drop échoué : dragged ou slot null.");
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.clickCount == 2)
        {
            var itemData = GetCurrentItemData();
            if (itemData != null)
            {
                Debug.Log($"[DraggableItem] Double-clic sur {itemData.displayName}");
                SendToFirstEmptyCraftSlot(itemData);
            }
        }
    }

    private void SendToFirstEmptyCraftSlot(InventoryItemData itemData)
    {
        var crafting = FindObjectOfType<CraftingSystem>();
        if (crafting == null) return;

        foreach (var slot in crafting.ingredientSlots)
        {
            if (!slot.HasItem())
            {
                slot.SetItem(itemData);
                this.slot.ClearSlot();
                crafting.OnIngredientChanged();
                break;
            }
        }
    }
}
