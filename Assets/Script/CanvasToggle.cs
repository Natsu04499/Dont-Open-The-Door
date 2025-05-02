using UnityEngine;

public class CanvasToggle : MonoBehaviour
{
    public GameObject canvas;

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

       
        Cursor.lockState = isCanvasOpen ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = isCanvasOpen;
    }

    public bool IsCanvasOpen()
    {
        return isCanvasOpen;
    }
}
