using UnityEngine;
using UnityEngine.UI;

public class InventorySlot : MonoBehaviour
{
    [SerializeField] private Image icon; 

    private void Start()
    {
       
        if (icon != null)
        {
            icon.enabled = false;
        }
        else
        {
            Debug.LogError($"Icon non assigné dans le slot {gameObject.name}");
        }
    }

    public void SetItem(InventoryItemData item)
    {
        if (icon == null)
        {
            Debug.LogError($"Icon non assigné dans le slot {gameObject.name}");
            return;
        }

        if (item == null)
        {
            Debug.LogError("Item est null !");
            return;
        }

       
        icon.sprite = item.icon;
        icon.enabled = true; 
        Debug.Log($"Icône définie pour l'objet : {item.displayName}");
    }

    public void ClearSlot()
    {
        if (icon == null)
        {
            Debug.LogError($"Icon non assigné dans le slot {gameObject.name}");
            return;
        }

       
        icon.sprite = null;
        icon.enabled = false;
    }
}