using UnityEngine;
using TMPro;

/// <summary>
/// Gestisce l'interfaccia utente: info giorno, frequenza, sync e feedback raccolta
/// </summary>
public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("Riferimenti UI")]
    public TextMeshProUGUI syncText;
    public TextMeshProUGUI collectFeedbackText;
    public TextMeshProUGUI dayInfoText;
    public TextMeshProUGUI playerFreqText;

    private float feedbackTimer = 0f;
    private string currentFeedback = "";
    private Color feedbackColor = Color.white;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Update()
    {
        // Aggiorna UI principale
        UpdateMainUI();

        // Gestisci timer feedback
        if (feedbackTimer > 0)
        {
            feedbackTimer -= Time.deltaTime;
            if (collectFeedbackText != null)
            {
                collectFeedbackText.text = currentFeedback;
                collectFeedbackText.color = feedbackColor;
            }
        }
        else
        {
            if (collectFeedbackText != null)
            {
                collectFeedbackText.text = "";
            }
        }
    }

    private void UpdateMainUI()
    {
        PlayerResonance playerResonance = FindFirstObjectByType<PlayerResonance>();

        if (dayInfoText != null && WorldClock.Instance != null)
        {
            dayInfoText.text = $"Giorno: {WorldClock.Instance.CurrentDay}/9";
        }

        if (playerFreqText != null && playerResonance != null)
        {
            playerFreqText.text = $"Frequenza: {playerResonance.Frequency}";
        }

        if (syncText != null && playerResonance != null)
        {
            bool isSync = playerResonance.IsInSync;
            syncText.text = isSync ? "SYNC ATTIVO" : "NON SYNC";
            syncText.color = isSync ? Color.green : Color.red;
        }
    }

    /// <summary>
    /// Mostra feedback temporaneo per la raccolta con colore condizionale
    /// </summary>
    public void ShowCollectFeedback(string message, bool isBonus)
    {
        currentFeedback = message;
        feedbackColor = isBonus ? Color.yellow : Color.white;
        feedbackTimer = 2.5f;
    }
}
