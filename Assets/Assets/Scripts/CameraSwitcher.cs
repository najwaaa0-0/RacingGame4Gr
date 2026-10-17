using UnityEngine;

public class CameraSwitcher : MonoBehaviour
{
    [Header("Main Camera")]
    public Camera mainCamera;

    [Header("Camera Positions (Transform)")]
    public Transform chaseCamPos;
    public Transform cockpitCamPos;

    private int currentCamIndex = 0;

    void Update()
    {
        // Ganti kamera saat tekan tombol C
        if (Input.GetKeyDown(KeyCode.C))
        {
            currentCamIndex = (currentCamIndex + 1) % 2;
        }
    }

    void LateUpdate()
{
    if (mainCamera == null) return;

    Transform targetPos = (currentCamIndex == 0) ? chaseCamPos : cockpitCamPos;

    if (targetPos != null)
    {
        // 1. Pindahkan posisi kamera mengikuti target
        mainCamera.transform.position = targetPos.position;

        // 2. Paksa kamera SELALU melihat ke depan searah mobil (tapi rotasi Z dikunci 0 agar gak miring)
        Vector3 lookAtPoint = targetPos.position + targetPos.forward * 10f;
        mainCamera.transform.LookAt(lookAtPoint, Vector3.up);
    }
} 
}