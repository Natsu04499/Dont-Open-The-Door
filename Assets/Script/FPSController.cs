using UnityEngine;

public class FPSController : MonoBehaviour
{
    public float moveSpeed = 5f; 
    public float mouseSensitivity = 2f; 
    public float jumpForce = 5f; 
    public Transform cameraTransform;
    public CharacterController characterController; 

    private float verticalRotation = 0f; 
    private Vector3 velocity;

    private InventoryToggle inventoryToggle; 
    private SecretCode secretCode;
    private CanvasToggle canvasToggle; // Référence au script CanvasToggle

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
        // Désactiver les mouvements si l'inventaire, le code secret ou le canvas est ouvert
        if ((inventoryToggle != null && inventoryToggle.IsInventoryOpen()) ||
            (secretCode != null && secretCode.IsCodeUIActive()) ||
            (canvasToggle != null && canvasToggle.IsCanvasOpen()))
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
        if (Input.GetKeyDown(KeyCode.T))
        {
            Debug.Log("Téléportation désactivée lorsque le canvas est ouvert.");
        }
    }
}