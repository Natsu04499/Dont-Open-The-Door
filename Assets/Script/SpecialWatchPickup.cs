using UnityEngine;

public class SpecialWatchPickup : MonoBehaviour
{
    [SerializeField] private GameObject[] uiElementsToActivate;
    [SerializeField] private FPSController fpsController;
    [TextArea]
    [SerializeField] private string pickupThought = "Je peux maintenant me téléporter !";
    [SerializeField] private float thoughtDuration = 3f;
    [SerializeField] private AudioClip voiceClip;
    [SerializeField] private AudioSource audioSource;

    private bool isPickedUp = false;

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player") && !isPickedUp)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                isPickedUp = true;

                foreach (var ui in uiElementsToActivate)
                    if (ui != null) ui.SetActive(true);

                if (fpsController != null)
                    fpsController.EnableTeleportation();

                // Joue la voix si présente
                if (voiceClip != null && audioSource != null)
                    audioSource.PlayOneShot(voiceClip);

                ThoughtDisplay.Instance.ShowThought(pickupThought, thoughtDuration);

                Destroy(gameObject);
            }
        }
    }
}
