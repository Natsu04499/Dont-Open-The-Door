using UnityEngine;

public class InteractableDoorDrawer : MonoBehaviour, Interactable
{
    [SerializeField] private Animator animator;
    [SerializeField] private string openTrigger = "Open";
    [SerializeField] private string closeTrigger = "Close";
    [SerializeField] private bool isOpen = false;

    [Header("Verrouillage")]
    [SerializeField] private bool isLocked = false;
    [TextArea]
    [SerializeField] private string lockedThought = "La porte est verrouillée...";

    [Header("Clé requise")]
    [SerializeField] private bool needsKey = false;
    [SerializeField] private string requiredKeyId = "1";

    [SerializeField] private CinematicTrigger cinematicTrigger;
    [SerializeField] private GameObject montre; 

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip openSound;
    [SerializeField] private AudioClip closeSound;
    [SerializeField] private AudioClip lockedSound;
    [SerializeField] private AudioClip lockedVoiceClip;

    [SerializeField] private bool needsRecipe = false;

    public string InteractMessage => isLocked ? "Verrouillée" : (isOpen ? "Fermer" : "Ouvrir");

    private void Start()
    {
        animator.Play("Closed", 0, 0f);
        isOpen = false;
    }

    public void Interact()
    {
        if (animator == null) return;

        if (needsKey)
        {
            var player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                var inventory = player.GetComponent<InventorySystem>();
                if (inventory != null && !inventory.HasItem(requiredKeyId))
                {
                    ThoughtDisplay.Instance.ShowThought("Il me faut une clé pour ouvrir cette porte.", 3f);

                    // Joue le son de verrouillage
                    if (audioSource != null && lockedSound != null)
                        audioSource.PlayOneShot(lockedSound);

                    return;
                }
            }
        }

        if (needsRecipe && !RecipePickup.HasRecipe)
        {
            ThoughtDisplay.Instance.ShowThought("Je dois d'abord trouver la recette avant d'ouvrir cette porte.", 3f);
            if (audioSource != null && lockedSound != null)
                audioSource.PlayOneShot(lockedSound);
            return;
        }

        if (isLocked)
        {
            ThoughtDisplay.Instance.ShowThought(lockedThought, 3f);

            // Joue le son de verrouillage
            if (audioSource != null && lockedSound != null)
                audioSource.PlayOneShot(lockedSound);

            // Joue la voix si présente
            if (audioSource != null && lockedVoiceClip != null)
                audioSource.PlayOneShot(lockedVoiceClip);

            return;
        }

        if (!isOpen)
        {
            animator.ResetTrigger(closeTrigger);
            animator.SetTrigger(openTrigger);
            isOpen = true;

            // Joue le son d'ouverture
            if (audioSource != null && openSound != null)
                audioSource.PlayOneShot(openSound);

            // Lancer la cinématique SEULEMENT si la porte s'ouvre
            if (cinematicTrigger != null)
                StartCoroutine(PlayCinematicWithDelay(2f));

            if (montre != null)
                montre.SetActive(true);
        }
        else
        {
            if (montre != null && montre.activeSelf)
            {
                ThoughtDisplay.Instance.ShowThought("Je devrais prendre la montre avant de refermer.", 2f);
                return;
            }

            animator.ResetTrigger(openTrigger);
            animator.SetTrigger(closeTrigger);
            isOpen = false;

            // Joue le son de fermeture
            if (audioSource != null && closeSound != null)
                audioSource.PlayOneShot(closeSound);

            if (montre != null)
                montre.SetActive(false);
        }
    }

    private System.Collections.IEnumerator PlayCinematicWithDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (cinematicTrigger != null)
            cinematicTrigger.PlayCinematic();
    }
}
