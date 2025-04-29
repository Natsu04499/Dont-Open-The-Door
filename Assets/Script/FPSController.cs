using UnityEngine;

public class FPSController : MonoBehaviour
{
    public float moveSpeed = 5f; 
    public float mouseSensitivity = 2f; 
    public float jumpForce = 5f; 
    public Transform cameraTransform;
    public CharacterController characterController; 

    private float verticalRotation = 0f; 
    private float gravity = -9.81f; 
    private Vector3 velocity;

    private InventoryToggle inventoryToggle; 

    private SecretCode secretCode;

    // Téléportation
    public Vector3 teleportPosition = new Vector3(0, 10, 0); 
    public float teleportCooldown = 5f; 
    private float lastTeleportTime = -Mathf.Infinity; 
    private bool isTeleportedToHigh = false; 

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
            Debug.LogError("");
        }
    }

    void Update()
    {
        if (inventoryToggle != null && inventoryToggle.IsInventoryOpen())
        {
            return;
        }

        if (secretCode != null && secretCode.IsCodeUIActive())
        {
            return;
        }

        HandleMovement();
        HandleTeleportation();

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

          
            float newY = isTeleportedToHigh ? 1.566f : 20f;
            Vector3 newPosition = new Vector3(currentPosition.x, newY, currentPosition.z);

          
            transform.position = newPosition;

           
            characterController.enabled = true;

           
            lastTeleportTime = Time.time;

           
            isTeleportedToHigh = !isTeleportedToHigh;

            Debug.Log($"Téléportation effectuée à Y = {newY} !");
        }
        else if (Input.GetKeyDown(KeyCode.T))
        {
            Debug.Log("Téléportation en cooldown !");
        }
    }
}