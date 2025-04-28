using UnityEngine;

public class PickupItem : MonoBehaviour
{
    public InventoryItemData itemData; // Référence aux données de l'objet

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player") && Input.GetKeyDown(KeyCode.E))
        {
            InventorySystem inventory = other.GetComponent<InventorySystem>();
            if (inventory != null)
            {
                inventory.AddItem(itemData); // Ajoute l'objet à l'inventaire
                Destroy(gameObject); // Supprime l'objet du monde
            }
        }
    }
}
