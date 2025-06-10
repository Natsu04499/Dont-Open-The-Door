using UnityEngine;
using System.Collections;

public class InteractableShapePuzzle : MonoBehaviour, Interactable
{
    [SerializeField] private GameObject puzzleUI;
    [SerializeField] private FPSController fpsController;
    [SerializeField] private CinematicTrigger cinematicTrigger; // à assigner dans l’inspecteur
    [SerializeField] private string thoughtAfterCinematic;
    [SerializeField] private float thoughtDuration = 4f;

    public string InteractMessage => "Appuyez sur E pour résoudre le puzzle des formes";

    public void Interact()
    {
        if (puzzleUI != null)
            puzzleUI.SetActive(true);

        // Bloque le mouvement du joueur
        if (fpsController != null)
            fpsController.SetMovementEnabled(false);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ForceCloseUI()
    {
        if (puzzleUI != null)
            puzzleUI.SetActive(false);

        if (fpsController != null)
            fpsController.SetMovementEnabled(true);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void OnPuzzleSolved()
    {
        if (cinematicTrigger != null)
        {
            cinematicTrigger.PlayCinematic();
            StartCoroutine(ShowThoughtAfterCinematic());
        }
    }

    private IEnumerator ShowThoughtAfterCinematic()
    {
        // Attend la durée de la cinématique (récupère la durée depuis le CinematicTrigger si besoin)
        float duration = 5f;
        if (cinematicTrigger != null)
            duration = cinematicTrigger.CinematicDuration; // Ajoute une propriété publique dans CinematicTrigger si besoin

        yield return new WaitForSeconds(duration);

        if (!string.IsNullOrEmpty(thoughtAfterCinematic))
            ThoughtDisplay.Instance.ShowThought(thoughtAfterCinematic, thoughtDuration);
    }
}
