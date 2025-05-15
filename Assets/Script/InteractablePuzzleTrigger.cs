using UnityEngine;

public class InteractablePuzzleTrigger : MonoBehaviour, Interactable
{
    [SerializeField] private GameObject puzzleUI;
    [SerializeField] private FPSController fpsController;

    public string InteractMessage => "Intéragir";

    public void Interact()
    {
        if (puzzleUI != null)
            puzzleUI.SetActive(true);

        // Bloque le mouvement et la caméra
        if (fpsController != null)
            fpsController.SetMovementEnabled(false);

        // Affiche la souris
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
