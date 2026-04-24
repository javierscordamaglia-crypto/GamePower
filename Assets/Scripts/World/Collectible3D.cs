using UnityEngine;

/// <summary>
/// Oggetto collezionabile 3D che ruota e cambia materiale in base allo sync
/// </summary>
public class Collectible3D : MonoBehaviour
{
    [Header("Info Risorsa")]
    public string resourceName = "Cristallo";
    public int baseAmount = 10;

    [Header("Materiali")]
    public Material normalMaterial;
    public Material syncMaterial;

    private MeshRenderer meshRenderer;
    private PlayerResonance playerResonance;

    private void Awake()
    {
        meshRenderer = GetComponent<MeshRenderer>();
    }

    private void Start()
    {
        // Trova riferimento al player
        playerResonance = FindFirstObjectByType<PlayerResonance>();
        
        // Aggiorna materiale iniziale
        UpdateMaterial();
    }

    private void Update()
    {
        // Rotazione su se stesso
        transform.Rotate(Vector3.up, 90f * Time.deltaTime);

        // Aggiorna materiale in base allo stato sync
        UpdateMaterial();
    }

    /// <summary>
    /// Aggiorna il materiale in base allo stato di sincronizzazione del player
    /// </summary>
    private void UpdateMaterial()
    {
        if (meshRenderer == null || playerResonance == null)
        {
            return;
        }

        bool isSync = playerResonance.IsInSync;
        meshRenderer.material = isSync ? syncMaterial : normalMaterial;
    }

    /// <summary>
    /// Raccogli l'oggetto con calcolo bonus e distruzione
    /// </summary>
    public void Collect()
    {
        if (playerResonance == null)
        {
            playerResonance = FindFirstObjectByType<PlayerResonance>();
        }

        // Calcola moltiplicatore bonus
        float multiplier = 1.0f;
        bool hasBonus = false;

        if (GameManager.Instance != null && playerResonance != null)
        {
            multiplier = GameManager.Instance.GetBonusMultiplier(playerResonance.Frequency);
            hasBonus = multiplier > 1.0f;
        }

        int finalAmount = Mathf.RoundToInt(baseAmount * multiplier);

        // Feedback UI
        if (UIManager.Instance != null)
        {
            string message = hasBonus 
                ? $"+{finalAmount} {resourceName} (BONUS x2!)" 
                : $"+{finalAmount} {resourceName}";
            
            UIManager.Instance.ShowCollectFeedback(message, hasBonus);
        }

        Debug.Log($"[Collectible] Raccolto: {finalAmount} {resourceName} (moltiplicatore: {multiplier})");

        // Distruggi oggetto
        Destroy(gameObject);
    }
}
