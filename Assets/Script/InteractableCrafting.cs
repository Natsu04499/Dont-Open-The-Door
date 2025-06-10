using UnityEngine;

public class InteractableCrafting : MonoBehaviour, Interactable
{
    [SerializeField] private GameObject craftingUI;
    [SerializeField] private GameObject inventoryUI;
    [SerializeField] private FPSController fpsController;

    private bool isUIOpen = false;

    public string InteractMessage => "Appuyez sur E pour ouvrir l'établi";

    public void Interact()
    {
        if (!isUIOpen)
        {
            if (craftingUI != null)
                craftingUI.SetActive(true);
            if (inventoryUI != null)
                inventoryUI.SetActive(true);

            if (fpsController != null)
                fpsController.SetMovementEnabled(false);

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            isUIOpen = true;
        }
        else
        {
            if (craftingUI != null)
                craftingUI.SetActive(false);
            if (inventoryUI != null)
                inventoryUI.SetActive(false);

            if (fpsController != null)
                fpsController.SetMovementEnabled(true);

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            isUIOpen = false;
        }
    }
}
