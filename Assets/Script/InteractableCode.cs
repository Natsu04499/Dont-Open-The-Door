using System;
using UnityEngine;

public class InteractableCode : MonoBehaviour, Interactable
{
    [SerializeField] private GameObject CodeUI;
    [SerializeField] private FPSController fpsController;
    private bool isCodeUIOpen = false;

    public string InteractMessage => "Appuyez sur E pour entrer le code secret";

    void ToggleCode()
    {
        isCodeUIOpen = !isCodeUIOpen;
        CodeUI.SetActive(isCodeUIOpen);


        Cursor.lockState = isCodeUIOpen ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = isCodeUIOpen;
    }

    public void Interact()
    {
        ToggleCode();
    }
    
     public bool IsCodeUIOpen()
    {
        return isCodeUIOpen;
    }

    public void ForceCloseUI()
    {
        isCodeUIOpen = false;
        CodeUI.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
