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

    public string InteractMessage => isLocked ? "Verrouillée" : (isOpen ? "Fermer" : "Ouvrir");

    private void Start()
    {
        animator.Play("Closed", 0, 0f);
        isOpen = false;
    }

    public void Interact()
    {
        if (animator == null) return;

        if (isLocked)
        {
            // Affiche la pensée si la porte est verrouillée
            ThoughtDisplay.Instance.ShowThought(lockedThought, 3f);
            return;
        }

        if (!isOpen)
        {
            animator.ResetTrigger(closeTrigger);
            animator.SetTrigger(openTrigger);
            isOpen = true;
        }
        else
        {
            animator.ResetTrigger(openTrigger);
            animator.SetTrigger(closeTrigger);
            isOpen = false;
        }
    }
}
