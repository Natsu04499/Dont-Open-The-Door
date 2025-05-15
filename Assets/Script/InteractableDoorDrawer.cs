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

    public string InteractMessage => isLocked ? "Verrouillée" : (isOpen ? "Fermer" : "Ouvrir");

    private void Start()
    {
        animator.Play("Closed", 0, 0f);
        isOpen = false;
    }

    public void Interact()
    {
        if (animator == null) return;

        // Si la porte est verrouillée par une clé
        if (needsKey)
        {
            // Cherche l'inventaire sur le joueur
            var player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                var inventory = player.GetComponent<InventorySystem>();
                if (inventory != null && !inventory.HasItem(requiredKeyId))
                {
                    // Affiche la pensée si la clé manque
                    ThoughtDisplay.Instance.ShowThought("Il me faut une clé pour ouvrir cette porte.", 3f);
                    return;
                }
            }
        }

        if (isLocked)
        {
            ThoughtDisplay.Instance.ShowThought(lockedThought, 3f);
            return;
        }

        if (!isOpen)
        {
            animator.ResetTrigger(closeTrigger);
            animator.SetTrigger(openTrigger);
            isOpen = true;

            // Lance la cinématique si elle existe
            if (cinematicTrigger != null)
                cinematicTrigger.PlayCinematic();
        }
        else
        {
            animator.ResetTrigger(openTrigger);
            animator.SetTrigger(closeTrigger);
            isOpen = false;
        }
    }
}
