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

            if (cinematicTrigger != null)
                StartCoroutine(PlayCinematicWithDelay(2f));

            // Affiche la montre quand le tiroir est ouvert
            if (montre != null)
                montre.SetActive(true);
        }
        else
        {
            // Empêche de fermer si la montre est encore là
            if (montre != null && montre.activeSelf)
            {
                ThoughtDisplay.Instance.ShowThought("Je devrais prendre la montre avant de refermer.", 2f);
                return;
            }

            animator.ResetTrigger(openTrigger);
            animator.SetTrigger(closeTrigger);
            isOpen = false;

            // Cache la montre quand le tiroir est fermé (sécurité, mais normalement inutile)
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
