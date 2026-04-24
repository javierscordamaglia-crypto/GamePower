using UnityEngine;

/// <summary>
/// Controller del player con movimento stile Skyrim/GTA
/// Mouse ruota il personaggio sull'asse Y, camera locale per X
/// </summary>
public class FirstPersonController : MonoBehaviour
{
    [Header("Camera")]
    public Transform playerCamera;

    [Header("Impostazioni Movimento")]
    public float walkSpeed = 5f;
    public float runSpeed = 8f;
    public float jumpForce = 5f;
    public float gravity = -20f;

    [Header("Impostazioni Look")]
    public float mouseSensitivity = 2f;
    public float minVerticalAngle = -80f;
    public float maxVerticalAngle = 80f;

    private CharacterController characterController;
    private Vector3 velocity;
    private float verticalRotation = 0f;
    private bool isGrounded;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();

        if (playerCamera == null)
        {
            playerCamera = Camera.main.transform;
        }
    }

    private void Start()
    {
        // Inizializza rotazione camera
        verticalRotation = playerCamera.localEulerAngles.x;
        if (verticalRotation > 180f)
        {
            verticalRotation -= 360f;
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        HandleLook();
        HandleMovement();
        ApplyGravity();
    }

    /// <summary>
    /// Gestisce input mouse: Y-axis ruota player, X-axis ruota camera locale
    /// </summary>
    private void HandleLook()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        // Ruota il personaggio sull'asse Y (orizzontale)
        transform.Rotate(Vector3.up, mouseX);

        // Ruota la camera localmente sull'asse X (verticale) con clamp
        verticalRotation -= mouseY;
        verticalRotation = Mathf.Clamp(verticalRotation, minVerticalAngle, maxVerticalAngle);

        playerCamera.localRotation = Quaternion.Euler(verticalRotation, 0f, 0f);
    }

    /// <summary>
    /// Gestisce movimento WASD relativo alla direzione del personaggio
    /// </summary>
    private void HandleMovement()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        // Determina velocità (corsa o cammino)
        float currentSpeed = Input.GetKey(KeyCode.LeftShift) ? runSpeed : walkSpeed;

        // Calcola direzione relativa al player
        Vector3 moveDirection = transform.TransformDirection(horizontal, 0f, vertical).normalized;

        // Muovi character controller
        if (moveDirection.magnitude >= 0.1f)
        {
            characterController.Move(moveDirection * currentSpeed * Time.deltaTime);
        }

        // Salto
        if (isGrounded && Input.GetKeyDown(KeyCode.Space))
        {
            velocity.y = jumpForce;
            isGrounded = false;
        }
    }

    /// <summary>
    /// Applica gravità e gestisce stato a terra
    /// </summary>
    private void ApplyGravity()
    {
        isGrounded = characterController.isGrounded;

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }
        else
        {
            velocity.y += gravity * Time.deltaTime;
        }

        characterController.Move(velocity * Time.deltaTime);
    }
}
