using UnityEngine;

public class SpecialWatchPickup : MonoBehaviour
{
    [SerializeField] private GameObject[] uiElementsToActivate;
    [SerializeField] private FPSController fpsController; 

    private bool isPickedUp = false;

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player") && !isPickedUp)
        {
            
            if (Input.GetKeyDown(KeyCode.E))
            {
                isPickedUp = true;

             
                foreach (var ui in uiElementsToActivate)
                    if (ui != null) ui.SetActive(true);

               
                if (fpsController != null)
                    fpsController.EnableTeleportation();

                
                Destroy(gameObject);
            }
        }
    }
}
