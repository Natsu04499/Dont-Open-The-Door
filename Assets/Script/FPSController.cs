using UnityEngine;
using UnityEngine.InputSystem;

public class FPSController : MonoBehaviour
{

    // FPSController.cs
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float mouseSensitivity = 2f;
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private CharacterController characterController;

    private float verticalRotation = 0f;
    private Vector3 velocity;

    private InventoryToggle inventoryToggle;
    private SecretCode secretCode;
    private CanvasToggle canvasToggle;

    [SerializeField] private float teleportCooldown = 5f;
    private float lastTeleportTime = -Mathf.Infinity;
    private bool isTeleportedToHigh = false;
    private bool canTeleport = false;

    private PlayerInputActions inputActions;
    private Vector2 moveInput;
    private Vector2 lookInput;

    [SerializeField] private GameObject uiBas;
    [SerializeField] private GameObject uiHaut;

    private bool movementEnabled = true;

    public void EnableTeleportation()
    {
        canTeleport = true;
    }

    public void SetMovementEnabled(bool enabled)
    {
        movementEnabled = enabled;
    }

    private void Awake()
    {
        inputActions = new PlayerInputActions();

        // Bind actions
        inputActions.Player.Move.performed += ctx => moveInput = ctx.ReadValue<Vector2>();
        inputActions.Player.Move.canceled += ctx => moveInput = Vector2.zero;

        inputActions.Player.Look.performed += ctx => lookInput = ctx.ReadValue<Vector2>();
        inputActions.Player.Look.canceled += ctx => lookInput = Vector2.zero;

        inputActions.Player.Teleport.performed += ctx => {
            if (canTeleport)
                HandleTeleportation();
        };
    }

    private void OnEnable()
    {
        inputActions.Enable();
    }

    private void OnDisable()
    {
        inputActions.Disable();
    }

    [System.Obsolete]
    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;

        if (characterController == null)
        {
            characterController = GetComponent<CharacterController>();
        }

        inventoryToggle = FindObjectOfType<InventoryToggle>();
        secretCode = FindObjectOfType<SecretCode>();
        canvasToggle = FindObjectOfType<CanvasToggle>();
    }

    private void Update()
    {
        if (!movementEnabled)
            return;

        if ((inventoryToggle != null && inventoryToggle.IsInventoryOpen()) ||
            (secretCode != null && secretCode.IsCodeUIActive()) ||
            (canvasToggle != null && canvasToggle.IsCanvasOpen()))
        {
            return;
        }

        HandleMovement();
        HandleLook();
    }

    private void HandleMovement()
    {
        Vector3 move = transform.right * moveInput.x + transform.forward * moveInput.y;
        characterController.Move(move * moveSpeed * Time.deltaTime);

        characterController.Move(velocity * Time.deltaTime);
    }

    private void HandleLook()
    {
        float mouseX = lookInput.x * mouseSensitivity;
        float mouseY = lookInput.y * mouseSensitivity;

        transform.Rotate(Vector3.up * mouseX);
        verticalRotation -= mouseY;
        verticalRotation = Mathf.Clamp(verticalRotation, -90f, 90f);
        cameraTransform.localRotation = Quaternion.Euler(verticalRotation, 0f, 0f);
    }

    private void HandleTeleportation()
    {
        if (Time.time >= lastTeleportTime + teleportCooldown)
        {
            characterController.enabled = false;

            Vector3 currentPosition = transform.position;

            float deltaY = 18.964f;
            float newY = isTeleportedToHigh
                ? currentPosition.y - deltaY
                : currentPosition.y + deltaY;

            Vector3 newPosition = new Vector3(currentPosition.x, newY, currentPosition.z);

            transform.position = newPosition;

            characterController.enabled = true;

            lastTeleportTime = Time.time;
            isTeleportedToHigh = !isTeleportedToHigh;

            // Alterner l'UI
            if (uiBas != null && uiHaut != null)
            {
                uiBas.SetActive(!isTeleportedToHigh);
                uiHaut.SetActive(isTeleportedToHigh);
            }

            Debug.Log($"Téléportation effectuée à Y = {newY} !");
        }
        else
        {
            Debug.Log("Téléportation en cooldown !");
        }
    }
}