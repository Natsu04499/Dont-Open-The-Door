using UnityEngine;
using UnityEngine.UI;

public class InventorySlot : MonoBehaviour
{
    [SerializeField] private Image icon; 

    public void SetItem(InventoryItemData item)
    {
        icon.sprite = item.icon; 
        icon.enabled = true;
    }

 
}