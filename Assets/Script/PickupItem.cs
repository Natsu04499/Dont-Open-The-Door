using UnityEngine;

public class PickupItem : MonoBehaviour
{
    public InventoryItemData itemData;

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player") && Input.GetKeyDown(KeyCode.E))
        {
            InventorySystem inventory = other.GetComponent<InventorySystem>();
            if (inventory != null)
            {
                inventory.AddItem(itemData);
                Destroy(gameObject); 
            }
        }
    }
}
