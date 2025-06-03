using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DraggableItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler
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
        Debug.Log($"[DraggableItem] OnBeginDrag : {itemData?.displayName ?? "null"} depuis {slot?.name ?? "null"}");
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
        Debug.Log($"[DraggableItem] OnEndDrag : {itemData?.displayName ?? "null"} sur {transform.parent?.name ?? "null"}");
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
            Debug.Log($"[DraggableItem] Drop de {dragged.itemData?.displayName ?? "null"} dans {slot.name}");

            var inventorySystem = FindObjectOfType<InventorySystem>();
            if (inventorySystem != null)
            {
                Debug.Log("[DraggableItem] Retrait de l'item de l'inventaire.");
                inventorySystem.RemoveItem(dragged.itemData);
            }

            slot.SetItem(dragged.itemData);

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
            Debug.Log($"[DraggableItem] Double-clic sur {itemData?.displayName ?? "null"}");
            SendToFirstEmptyCraftSlot();
        }
    }

    private void SendToFirstEmptyCraftSlot()
    {
        var crafting = FindObjectOfType<CraftingSystem>();
        if (crafting == null) return;

        foreach (var slot in crafting.ingredientSlots)
        {
            if (!slot.HasItem())
            {
                // Retire l'item de l'inventaire
                var inventorySystem = FindObjectOfType<InventorySystem>();
                if (inventorySystem != null)
                    inventorySystem.RemoveItem(itemData);

                // Place l'item dans le slot de craft
                slot.SetItem(itemData);

                // Déplace visuellement l'icône si tu utilises des DraggableItem enfants
                transform.SetParent(slot.transform, false);
                transform.localPosition = Vector3.zero;
                this.slot = slot;

                crafting.OnIngredientChanged();
                break;
            }
        }
    }
}
