using UnityEngine;

/// <summary>
/// Gestisce il movimento oscillatorio delle mani (sway e bobbing)
/// </summary>
public class HandSway : MonoBehaviour
{
    [Header("Mouse Sway")]
    public float swayAmount = 0.5f;
    public float swaySmoothness = 10f;

    [Header("Movement Bobbing")]
    public float bobbingAmount = 0.1f;
    public float bobbingSpeed = 10f;
    public float bobbingThreshold = 0.1f;

    private Vector3 initialPosition;
    private float horizontalSway = 0f;
    private float verticalSway = 0f;
    private float bobbingTimer = 0f;

    private void Start()
    {
        initialPosition = transform.localPosition;
    }

    private void Update()
    {
        HandleMouseSway();
        HandleMovementBobbing();
    }

    /// <summary>
    /// Applica sway basato sul movimento del mouse
    /// </summary>
    private void HandleMouseSway()
    {
        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");

        // Calcola target sway
        float targetHorizontal = -mouseX * swayAmount;
        float targetVertical = -mouseY * swayAmount;

        // Interpolazione smooth
        horizontalSway = Mathf.Lerp(horizontalSway, targetHorizontal, Time.deltaTime * swaySmoothness);
        verticalSway = Mathf.Lerp(verticalSway, targetVertical, Time.deltaTime * swaySmoothness);
    }

    /// <summary>
    /// Applica bobbing quando il player si muove
    /// </summary>
    private void HandleMovementBobbing()
    {
        // Controlla se il player si sta muovendo
        CharacterController characterController = GetComponentInParent<CharacterController>();
        
        if (characterController != null && characterController.velocity.magnitude > bobbingThreshold)
        {
            bobbingTimer += Time.deltaTime * bobbingSpeed;
            
            float bobbingX = Mathf.Sin(bobbingTimer) * bobbingAmount;
            float bobbingY = Mathf.Cos(bobbingTimer * 2f) * bobbingAmount;

            transform.localPosition = initialPosition + new Vector3(horizontalSway + bobbingX, verticalSway + bobbingY, 0f);
        }
        else
        {
            // Reset bobbing quando fermo
            bobbingTimer = 0f;
            transform.localPosition = initialPosition + new Vector3(horizontalSway, verticalSway, 0f);
        }
    }
}
