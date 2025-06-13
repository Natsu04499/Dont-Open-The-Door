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

    private InteractableCode CodeUI;

    [SerializeField] private float teleportCooldown = 5f;
    private float lastTeleportTime = -Mathf.Infinity;
    private bool isTeleportedToHigh = false;
    private bool canTeleport = false;

    private PlayerInputActions inputActions;
    private Vector2 moveInput;
    private Vector2 lookInput;

    [SerializeField] private GameObject uiBas;
    [SerializeField] private GameObject uiHaut;
    [SerializeField] private GameObject blackAndWhiteFilter;

    private bool movementEnabled = true;

    [SerializeField] private AudioSource footstepAudioSource;
    [SerializeField] private AudioClip[] footstepClips;
    [SerializeField] private float footstepInterval = 0.5f; // Temps entre chaque pas (ajuste selon la vitesse)
    private float footstepTimer = 0f;

    private float gravity = -9.81f;
    private float verticalVelocity = 0f;

    public object CadreCode { get; private set; }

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
        CodeUI = FindObjectOfType<InteractableCode>();
    }

    private void Update()
    {
        if (!movementEnabled)
            return;

        if ((inventoryToggle != null && inventoryToggle.IsInventoryOpen()) ||
            (secretCode != null && secretCode.IsCodeUIActive()) ||
            (canvasToggle != null && canvasToggle.IsCanvasOpen()) ||
            (CodeUI != null && CodeUI.IsCodeUIOpen()))
        {
            return;
        }

        HandleMovement();
        HandleLook();
        HandleFootsteps();
    }

    private void HandleMovement()
    {
        Vector3 move = transform.right * moveInput.x + transform.forward * moveInput.y;

        // Applique la gravité
        if (characterController.isGrounded)
        {
            verticalVelocity = -2f; // Petite valeur négative pour bien coller au sol
        }
        else
        {
            verticalVelocity += gravity * Time.deltaTime;
        }

        Vector3 velocity = new Vector3(0, verticalVelocity, 0);

        characterController.Move((move * moveSpeed + velocity) * Time.deltaTime);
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

            // Alterner le filtre noir et blanc
            if (blackAndWhiteFilter != null)
                blackAndWhiteFilter.SetActive(isTeleportedToHigh);

            Debug.Log($"Téléportation effectuée à Y = {newY} !");
        }
        else
        {
            Debug.Log("Téléportation en cooldown !");
        }
    }

    private void HandleFootsteps()
    {
        // On considère que le joueur marche s'il y a du mouvement au sol
        bool isMoving = moveInput.magnitude > 0.1f && characterController.isGrounded;

        if (isMoving)
        {
            footstepTimer -= Time.deltaTime;
            if (footstepTimer <= 0f)
            {
                PlayFootstep();
                footstepTimer = footstepInterval;
            }
        }
        else
        {
            footstepTimer = 0f;
        }
    }

    private void PlayFootstep()
    {
        if (footstepAudioSource != null && footstepClips != null && footstepClips.Length > 0)
        {
            int index = Random.Range(0, footstepClips.Length);
            footstepAudioSource.PlayOneShot(footstepClips[index]);
        }
    }
}