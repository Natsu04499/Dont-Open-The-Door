using UnityEngine;

public class InteractableDoorDrawer : MonoBehaviour, Interactable
{
    [SerializeField] private Animator animator;
    [SerializeField] private string openTrigger = "Open";
    [SerializeField] private string closeTrigger = "Close";
    [SerializeField] private bool isOpen = false;

    public string InteractMessage => isOpen ? "Fermer" : "Ouvrir";

    private void Start()
    {
        // S'assurer que la porte commence fermée
        animator.Play("Closed", 0, 0f);
        isOpen = false;
    }

    public void Interact()
    {
        if (animator == null) return;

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
