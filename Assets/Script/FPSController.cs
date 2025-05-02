using UnityEngine;

public class FPSController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f; 
    [SerializeField] private float mouseSensitivity = 2f; 
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private CharacterController characterController; 

    private float verticalRotation = 0f; 
    private Vector3 velocity;

    private InventoryToggle inventoryToggle; 
    private SecretCode secretCode;
    private CanvasToggle canvasToggle;

     [SerializeField] private Vector3 teleportPosition = new Vector3(0, 10, 0); 
     [SerializeField] private float teleportCooldown = 5f; 
     private float lastTeleportTime = -Mathf.Infinity; 
     private bool isTeleportedToHigh = false;

    [System.Obsolete]
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;

        if (characterController == null)
        {
            characterController = GetComponent<CharacterController>();
        }

        inventoryToggle = FindObjectOfType<InventoryToggle>();
        if (inventoryToggle == null)
        {
            Debug.LogError("InventoryToggle non trouvé dans la scène.");
        }

        secretCode = FindObjectOfType<SecretCode>();
        if (secretCode == null)
        {
            Debug.LogError("SecretCode non trouvé dans la scène.");
        }

        canvasToggle = FindObjectOfType<CanvasToggle>();
        if (canvasToggle == null)
        {
            Debug.LogError("CanvasToggle non trouvé dans la scène.");
        }
    }

    void Update()
    {
        
        HandleTeleportation();

       
        if ((inventoryToggle != null && inventoryToggle.IsInventoryOpen()) ||
            (secretCode != null && secretCode.IsCodeUIActive()) ||
            (canvasToggle != null && canvasToggle.IsCanvasOpen()))
        {
            return;
        }

        HandleMovement();
    }

    void HandleMovement()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        transform.Rotate(Vector3.up * mouseX); 
        verticalRotation -= mouseY;
        verticalRotation = Mathf.Clamp(verticalRotation, -90f, 90f); 
        cameraTransform.localRotation = Quaternion.Euler(verticalRotation, 0f, 0f);

        float moveX = Input.GetAxis("Horizontal"); 
        float moveZ = Input.GetAxis("Vertical"); 
        Vector3 move = transform.right * moveX + transform.forward * moveZ;
        characterController.Move(move * moveSpeed * Time.deltaTime);

        characterController.Move(velocity * Time.deltaTime);
    }

     void HandleTeleportation()
     {
         if (Input.GetKeyDown(KeyCode.T) && Time.time >= lastTeleportTime + teleportCooldown)
         {
             
             characterController.enabled = false;
 
            
             Vector3 currentPosition = transform.position;
 
           
             float newY = isTeleportedToHigh ? 1.146f : 20f;
             Vector3 newPosition = new Vector3(currentPosition.x, newY, currentPosition.z);
 
           
             transform.position = newPosition;
 
            
             characterController.enabled = true;
 
            
             lastTeleportTime = Time.time;
 
            
             isTeleportedToHigh = !isTeleportedToHigh;
 
             Debug.Log($"Téléportation effectuée à Y = {newY} !");
         }
         else if (Input.GetKeyDown(KeyCode.T))
         if (Input.GetKeyDown(KeyCode.T))
         {
             Debug.Log("Téléportation en cooldown !");
         }
     }
}