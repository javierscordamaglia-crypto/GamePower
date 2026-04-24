using UnityEngine;

/// <summary>
/// Gestisce il ciclo giorno/notte e la frequenza corrente del mondo (1-9)
/// </summary>
public class WorldClock : MonoBehaviour
{
    public static WorldClock Instance { get; private set; }

    [Tooltip("Durata di ogni giorno in secondi")]
    public int dayDurationSeconds = 300;

    private int currentDay = 1;
    private float timer = 0f;

    /// <summary>
    /// Giorno corrente (1-9)
    /// </summary>
    public int CurrentDay => currentDay;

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

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= dayDurationSeconds)
        {
            timer = 0f;
            currentDay++;

            if (currentDay > 9)
            {
                currentDay = 1;
            }

            Debug.Log($"[WorldClock] Cambio giorno: {currentDay}");
        }
    }
}
