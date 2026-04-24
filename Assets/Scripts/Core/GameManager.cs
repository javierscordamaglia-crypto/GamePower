using UnityEngine;

/// <summary>
/// Singleton per la gestione globale del gioco e moltiplicatori
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    /// <summary>
    /// Restituisce il moltiplicatore bonus basato sulla sincronizzazione
    /// </summary>
    /// <param name="frequency">Frequenza del player</param>
    /// <returns>2.0f se in sync, 1.0f altrimenti</returns>
    public float GetBonusMultiplier(int frequency)
    {
        if (WorldClock.Instance == null)
        {
            return 1.0f;
        }

        bool isSync = frequency == WorldClock.Instance.CurrentDay;
        return isSync ? 2.0f : 1.0f;
    }
}
