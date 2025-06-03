using UnityEngine;

public class InteractableCrafting : MonoBehaviour, Interactable
{
    [SerializeField] private GameObject craftingUI;
    [SerializeField] private GameObject inventoryUI;
    [SerializeField] private FPSController fpsController;

    public string InteractMessage => "Appuyez sur E pour ouvrir l'établi";

    public void Interact()
    {
        if (craftingUI != null)
            craftingUI.SetActive(true);
        if (inventoryUI != null)
            inventoryUI.SetActive(true);

        if (fpsController != null)
            fpsController.SetMovementEnabled(false);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
