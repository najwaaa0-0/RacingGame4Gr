using System;
using UnityEngine;

public class LapManager : MonoBehaviour
{
    [Header("Pengaturan Lap")]
    public int totalCheckpoints; // Total seluruh Checkpoint (termasuk Finish)
    public int totalLaps = 3;    // Target lap untuk selesai

    [Header("Status Pemain (Read Only)")]
    public int currentLap = 1;
    public int nextRequiredCheckpoint = 0;
    public bool raceFinished = false;
    public int finishPosition = 0; // Posisi akhir pemain (1 = juara)

    [Header("References")]
    public RaceManager raceManager;
    public PopupUI popup;

    [Header("Popup")]
    public bool showCheckpointPopup = false;

    public event Action<int> OnLapCompleted;
    public event Action OnRaceFinished;

    void Start()
    {
        Debug.Log($"Gim Dimulai! Lap {currentLap}/{totalLaps}. Silakan lewati Checkpoint 0.");
    }

    public void PlayerPassedCheckpoint(int checkpointIndex)
    {
        if (raceFinished) return;

        if (checkpointIndex == nextRequiredCheckpoint)
        {
            Debug.Log($"[VALID] Pemain berhasil melewati Checkpoint: {checkpointIndex}");
            nextRequiredCheckpoint++;

            if (nextRequiredCheckpoint >= totalCheckpoints)
            {
                CompleteLap();
            }
            else if (popup != null && showCheckpointPopup)
            {
                popup.Show($"CHECKPOINT {nextRequiredCheckpoint}/{totalCheckpoints}",
                           Color.white, 1f, 0.6f);
            }
        }
        else
        {
            Debug.LogWarning($"[SALAH / CURANG] Menembus CP {checkpointIndex}, padahal seharusnya CP {nextRequiredCheckpoint}!");
        }
    }

    private void CompleteLap()
    {
        Debug.Log($"LAP {currentLap} SELESAI!");

        // Catat waktu lap ke RaceManager (untuk Best Lap)
        if (raceManager != null) raceManager.OnLapCompleted();
        OnLapCompleted?.Invoke(currentLap);

        if (currentLap < totalLaps)
        {
            currentLap++;
            nextRequiredCheckpoint = 0;
            Debug.Log($"Mulai Lap {currentLap}! Target berikutnya: Checkpoint 0");

            if (popup != null)
                popup.Show($"LAP {currentLap}/{totalLaps}", Color.yellow, 1.5f, 1f);
        }
        else
        {
            raceFinished = true;

            // Catat posisi finish pemain (1 = juara)
            finishPosition = (raceManager != null) ? raceManager.RegisterFinish("Kamu", true) : 1;
            Debug.Log($"FINISH! Balapan selesai di posisi {finishPosition}");

            // Hentikan timer
            if (raceManager != null) raceManager.StopRace();

            if (popup != null)
            {
                if (finishPosition == 1)
                    popup.Show("YOU WIN!", Color.green, 3f, 1.5f);
                else
                    popup.Show($"FINISH! POSISI {finishPosition}", new Color(1f, 0.6f, 0f), 3f, 1.5f);
            }

            OnRaceFinished?.Invoke();
        }
    }
}