using UnityEngine;

public class PickupItem : MonoBehaviour
{
    [SerializeField] private InventoryItemData itemData; 

    [TextArea]
    [SerializeField] private string pickupThought;
    [SerializeField] private float thoughtDuration = 3f;
    [SerializeField] private AudioClip voiceClip;
    [SerializeField] private AudioSource audioSource;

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
                Debug.Log($"Objet ajouté : {itemData.displayName}");

                // Joue la voix si présente
                if (voiceClip != null && audioSource != null)
                    audioSource.PlayOneShot(voiceClip);

                // Affiche la pensée si renseignée
                if (!string.IsNullOrEmpty(pickupThought))
                    ThoughtDisplay.Instance.ShowThought(pickupThought, thoughtDuration);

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
