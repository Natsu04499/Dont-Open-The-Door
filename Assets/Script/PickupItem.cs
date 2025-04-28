using UnityEngine;

public class PickupItem : MonoBehaviour
{
    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player") && Input.GetKeyDown(KeyCode.E))
        {
            Destroy(gameObject); // Supprime l'objet de la scène
        }
    }
}
