using UnityEngine;
using VehicleTest;

public class Checkpoint : MonoBehaviour
{
    [Header("Urutan Checkpoint (Mulai dari 0)")]
    public int checkpointIndex;

    private LapManager lapManager;

    void Start()
    {
        // Mencari LapManager yang ada di dalam Scene
        lapManager = FindFirstObjectByType<LapManager>();
    }

    private void OnTriggerEnter(Collider other)
    {
        // Pemain (objek ber-Tag "Player")
        if (other.CompareTag("Player"))
        {
            if (lapManager != null)
            {
                lapManager.PlayerPassedCheckpoint(checkpointIndex);
            }
            return;
        }

        // Mobil AI (cari AICarController di objek itu atau parent-nya)
        AICarController ai = other.GetComponentInParent<AICarController>();
        if (ai != null)
        {
            ai.PassedCheckpoint(checkpointIndex);
        }
    }
}