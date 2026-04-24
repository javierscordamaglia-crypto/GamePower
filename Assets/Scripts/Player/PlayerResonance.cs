using UnityEngine;

/// <summary>
/// Gestisce la risonanza del player, le stats e lo stato di sincronizzazione
/// </summary>
public class PlayerResonance : MonoBehaviour
{
    [Header("Configurazione Risonanza")]
    [Range(1, 9)]
    public int Frequency = 1;

    [Header("Stats Player")]
    public float Hunger = 100f;
    public float Thirst = 100f;
    public float Fatigue = 100f;
    public float Stress = 100f;

    [Header("Degrado Stats (al secondo)")]
    public float hungerDecay = 0.5f;
    public float thirstDecay = 0.7f;
    public float fatigueDecay = 0.3f;
    public float stressDecay = 0.4f;

    /// <summary>
    /// True se la frequenza del player corrisponde al giorno corrente
    /// </summary>
    public bool IsInSync
    {
        get
        {
            if (WorldClock.Instance == null)
            {
                return false;
            }
            return Frequency == WorldClock.Instance.CurrentDay;
        }
    }

    /// <summary>
    /// Evento chiamato quando le stats cambiano
    /// </summary>
    public event System.Action OnStatsChanged;

    private void Update()
    {
        // Degrado stats nel tempo
        Hunger -= hungerDecay * Time.deltaTime;
        Thirst -= thirstDecay * Time.deltaTime;
        Fatigue -= fatigueDecay * Time.deltaTime;
        Stress -= stressDecay * Time.deltaTime;

        // Clamp tra 0 e 100
        Hunger = Mathf.Clamp(Hunger, 0f, 100f);
        Thirst = Mathf.Clamp(Thirst, 0f, 100f);
        Fatigue = Mathf.Clamp(Fatigue, 0f, 100f);
        Stress = Mathf.Clamp(Stress, 0f, 100f);

        // Notifica cambio stats
        OnStatsChanged?.Invoke();
    }
}
