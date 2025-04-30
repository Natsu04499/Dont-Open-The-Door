using UnityEngine;

public class CanvasToggle : MonoBehaviour
{
    public GameObject canvas; // Référence au canvas à afficher/masquer

    private bool isCanvasOpen = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.O))
        {
            ToggleCanvas();
        }
    }

    void ToggleCanvas()
    {
        isCanvasOpen = !isCanvasOpen;
        canvas.SetActive(isCanvasOpen);

        // Verrouille ou libère le curseur en fonction de l'état du canvas
        Cursor.lockState = isCanvasOpen ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = isCanvasOpen;
    }

    public bool IsCanvasOpen()
    {
        return isCanvasOpen;
    }
}
