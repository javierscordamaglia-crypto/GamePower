using UnityEngine;

/// <summary>
/// Gestisce il cambio camera tra FPS e TPS con transizione fluida
/// Mani sempre visibili in entrambe le modalità
/// </summary>
public class CameraSwitcher : MonoBehaviour
{
    [Header("Riferimenti")]
    public Transform playerCamera;
    public Transform hands;

    [Header("Offset Camera")]
    public Vector3 fpsOffset = new Vector3(0f, 1.6f, 0f);
    public Vector3 tpsOffset = new Vector3(0f, 2.5f, -4f);

    [Header("Transizione")]
    public float transitionSpeed = 5f;

    [Header("Orbita TPS")]
    public float orbitYaw = 0f;
    public float orbitPitch = 10f;
    public float orbitRadius = 4.5f;

    private bool isTPS = false;
    private Vector3 currentOffset;
    private Transform playerTransform;

    private void Awake()
    {
        if (playerCamera == null)
        {
            playerCamera = Camera.main.transform;
        }

        playerTransform = transform.parent;
        if (playerTransform == null)
        {
            playerTransform = transform;
        }
    }

    private void Start()
    {
        // Posiziona camera in modalità FPS iniziale
        playerCamera.localPosition = fpsOffset;
        playerCamera.localRotation = Quaternion.identity;

        if (hands != null)
        {
            hands.gameObject.SetActive(true);
        }
    }

    private void Update()
    {
        // Toggle camera con tasto V
        if (Input.GetKeyDown(KeyCode.V))
        {
            isTPS = !isTPS;
        }

        // Calcola offset target
        Vector3 targetOffset = isTPS ? CalculateTPSOffset() : fpsOffset;

        // Transizione fluida con Lerp
        currentOffset = Vector3.Lerp(playerCamera.localPosition, targetOffset, Time.deltaTime * transitionSpeed);
        playerCamera.localPosition = currentOffset;

        // In TPS, applica LookAt sul busto del player
        if (isTPS)
        {
            ApplyTPSLookAt();
        }
        else
        {
            // In FPS, resetta rotazione locale
            playerCamera.localRotation = Quaternion.Euler(playerCamera.localEulerAngles.x, 0f, 0f);
        }

        // Mani sempre attive
        if (hands != null)
        {
            hands.gameObject.SetActive(true);
        }
    }

    /// <summary>
    /// Calcola offset per camera TPS con orbita
    /// </summary>
    private Vector3 CalculateTPSOffset()
    {
        float yawRad = orbitYaw * Mathf.Deg2Rad;
        float pitchRad = orbitPitch * Mathf.Deg2Rad;

        float x = orbitRadius * Mathf.Sin(yawRad) * Mathf.Cos(pitchRad);
        float y = orbitRadius * Mathf.Sin(pitchRad);
        float z = -orbitRadius * Mathf.Cos(yawRad) * Mathf.Cos(pitchRad);

        return new Vector3(x, tpsOffset.y + y, z);
    }

    /// <summary>
    /// Applica LookAt della camera verso il busto del player in TPS
    /// </summary>
    private void ApplyTPSLookAt()
    {
        Vector3 lookTarget = playerTransform.position + Vector3.up * 1.5f;
        playerCamera.LookAt(lookTarget);
    }
}
