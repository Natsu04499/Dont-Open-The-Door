using UnityEngine;
using UnityEngine.UI;

public class InventorySlot : MonoBehaviour
{
    public Image icon; // Référence à l'image de l'icône

    public void SetItem(InventoryItemData item)
    {
        icon.sprite = item.icon; // Définit l'icône
        icon.enabled = true;
    }

    public void ClearSlot()
    {
        icon.sprite = null;
        icon.enabled = false;
    }
}