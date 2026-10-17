using UnityEngine;

public class RearBrakeLightsController : MonoBehaviour
{
    [Header("References")]
    public CarTestController playerController;
    [Tooltip("Masukkan semua Renderer lampu rem (kanan, kiri, tengah) di sini")]
    public Renderer[] brakeLightRenderers; 

    [Header("Material Settings")]
    public Material brakeLightOnMat;
    public Material brakeLightOffMat;

    private bool isCurrentlyOn = false;

    void Update()
    {
        if (playerController == null || brakeLightRenderers == null || brakeLightRenderers.Length == 0) return;

        // Cek apakah mobil sedang direm
        bool isBraking = playerController.isBraking;

        // Update material hanya jika status rem berubah (efisien)
        if (isBraking != isCurrentlyOn)
        {
            isCurrentlyOn = isBraking;
            SetBrakeLightsMaterial(isCurrentlyOn ? brakeLightOnMat : brakeLightOffMat);
        }
    }

    void SetBrakeLightsMaterial(Material mat)
    {
        if (mat == null) return;

        foreach (Renderer rend in brakeLightRenderers)
        {
            if (rend != null)
            {
                rend.material = mat;
            }
        }
    }
}