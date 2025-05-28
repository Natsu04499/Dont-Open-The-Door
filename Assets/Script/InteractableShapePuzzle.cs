using UnityEngine;

public class InteractableShapePuzzle : MonoBehaviour, Interactable
{
    [SerializeField] private GameObject puzzleUI;
    [SerializeField] private FPSController fpsController;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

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
}
