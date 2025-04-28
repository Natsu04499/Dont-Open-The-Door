using UnityEngine;

public class InventoryToggle : MonoBehaviour
{
    public GameObject inventoryCanvas; 

    private bool isInventoryOpen = false; 

    void Update()
    {
        
        if (Input.GetKeyDown(KeyCode.I))
        {
            ToggleInventory();
        }
    }

    void ToggleInventory()
    {
        isInventoryOpen = !isInventoryOpen; 
        inventoryCanvas.SetActive(isInventoryOpen);

        
        Cursor.lockState = isInventoryOpen ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = isInventoryOpen;
    }

   
    public bool IsInventoryOpen()
    {
        return isInventoryOpen;
    }
}
