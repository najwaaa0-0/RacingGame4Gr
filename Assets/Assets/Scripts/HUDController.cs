using UnityEngine;
using TMPro;

public class HUDController : MonoBehaviour
{
    [Header("References")]
    public Rigidbody carRigidbody;
    public LapManager lapManager;
    public RaceManager raceManager;
    public int totalLaps = 3;

    [Header("UI Elements")]
    public TMP_Text speedText;
    public TMP_Text lapText;
    public TMP_Text timerText;
    public TMP_Text bestLapText;
    public TMP_Text positionText;

    [Header("Speedometer Needle")]
    public RectTransform needle;       // objek jarum
    public float maxSpeed = 180f;      // angka paling besar di dial
    public float minAngle = 135f;      // sudut jarum saat 0 km/h
    public float maxAngle = -135f;     // sudut jarum saat maxSpeed
    public float needleSmooth = 8f;    // makin besar makin cepat mengikuti

    private float currentNeedleAngle;

    void Start()
    {
        currentNeedleAngle = minAngle;
        if (needle != null)
            needle.localRotation = Quaternion.Euler(0f, 0f, minAngle);
    }

    void Update()
    {
        UpdateSpeed();
        UpdateNeedle();
        UpdateLap();
        UpdateTimer();
        UpdateBestLap();
        UpdatePosition();
    }

    void UpdateSpeed()
    {
        if (carRigidbody == null || speedText == null) return;

        // Ambil kecepatan mobil dari Rigidbody
        float speedMs = carRigidbody.linearVelocity.magnitude;
        float speedKmh = speedMs * 3.6f;
        speedText.text = Mathf.RoundToInt(speedKmh) + " km/h";
    }

    void UpdateNeedle()
    {
        if (carRigidbody == null || needle == null) return;

        float speedKmh = carRigidbody.linearVelocity.magnitude * 3.6f;
        float t = Mathf.Clamp01(speedKmh / maxSpeed);
        float targetAngle = Mathf.Lerp(minAngle, maxAngle, t);

        // Gerak halus (tanpa LerpAngle supaya tidak lompat lewat jalur terpendek)
        currentNeedleAngle = Mathf.Lerp(currentNeedleAngle, targetAngle, Time.deltaTime * needleSmooth);
        needle.localRotation = Quaternion.Euler(0f, 0f, currentNeedleAngle);
    }

    void UpdateLap()
    {
        if (lapText == null) return;

        // Membaca lap dari LapManager jika ada, atau default ke 1
        int currentLap = 1;
        if (lapManager != null)
        {
            currentLap = lapManager.currentLap;
        }

        int displayLap = Mathf.Min(currentLap, totalLaps);
        lapText.text = "Lap " + displayLap + "/" + totalLaps;
    }

    void UpdateTimer()
    {
        if (raceManager == null || timerText == null) return;

        timerText.text = raceManager.FormatTime(raceManager.raceTimer);
    }

    void UpdateBestLap()
    {
        if (raceManager == null || bestLapText == null) return;

        if (raceManager.bestLapTime == Mathf.Infinity)
        {
            bestLapText.text = "Best: --:--.--";
        }
        else
        {
            bestLapText.text = "Best: " + raceManager.FormatTime(raceManager.bestLapTime);
        }
    }

    void UpdatePosition()
    {
        if (positionText == null) return;

        // Menampilkan 1/1 karena AI sedang di-skip/belum siap
        positionText.text = "1/1";
    }
}