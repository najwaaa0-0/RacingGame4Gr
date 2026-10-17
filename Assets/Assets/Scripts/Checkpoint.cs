using UnityEngine;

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
        // Memastikan hanya objek yang ber-Tag "Player" yang memicu Checkpoint
        if (other.CompareTag("Player"))
        {
            if (lapManager != null)
            {
                lapManager.PlayerPassedCheckpoint(checkpointIndex);
            }
        }
    }
}