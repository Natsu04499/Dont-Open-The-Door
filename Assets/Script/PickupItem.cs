using UnityEngine;

public class PickupItem : MonoBehaviour
{
    public InventoryItemData itemData; 

    private bool isPickedUp = false; 

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player") && Input.GetKeyDown(KeyCode.E) && !isPickedUp)
        {
            isPickedUp = true; 
            InventorySystem inventory = other.GetComponent<InventorySystem>();
            if (inventory != null)
            {
                inventory.AddItem(itemData); 
                Debug.Log($"Objet ajouté : {itemData.displayName}"); // Message de débogage
                gameObject.SetActive(false);
                Destroy(gameObject); 
            }
            else
            {
                Debug.LogError("Le joueur n'a pas de composant InventorySystem !");
            }
        }
    }
}
