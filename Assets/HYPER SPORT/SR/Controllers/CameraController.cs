using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SAT1
{
    public class CameraController : MonoBehaviour
    {
        public Transform player;
        private Rigidbody playerRB;
        public Vector3 Offset;
        public Vector3 Offset2;
        public float speed;
        public Vector3 velocity;
        public float smoothTime;

        [Header("Speed Zoom / Dynamic FOV Settings")]
        [Tooltip("Centang untuk kamera belakang/chase (luar). UNCENTANG jika ini kamera kokpit (dalam).")]
        public bool enableSpeedZoom = true;
        
        public Camera cam;
        public float normalFOV = 60f;      // FOV standar / kokpit (tidak akan nge-zoom)
        public float maxSpeedFOV = 75f;    // FOV maks saat ngegas kencang di kamera luar
        public float maxSpeed = 150f;      // Batas kecepatan maksimal (km/h)
        public float fovSmoothness = 5f;   // Kelancaran transisi zoom

        // Start is called before the first frame update
        void Start()
        {
            if (player != null)
            {
                playerRB = player.GetComponent<Rigidbody>();
            }

            // Ambil komponen Camera jika belum ditarik di Inspector
            if (cam == null)
            {
                cam = GetComponent<Camera>();
            }
        }

        // Update is called once per frame
        void FixedUpdate()
        {
            if (player == null) return;

            // Logika pergerakan kamera bawaan
            transform.LookAt(player.position + Offset2);
            Vector3 targetPosition = player.position + player.transform.TransformVector(Offset) + player.forward * (-5f);
            transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref velocity, smoothTime);

            // Logika Pengaturan FOV Kamera
            if (cam != null)
            {
                // JIKA KAMERA LUAR (enableSpeedZoom Dicentang) -> Aktifkan Dynamic Zoom Out saat kencang
                if (enableSpeedZoom && playerRB != null)
                {
                    float currentSpeed = playerRB.linearVelocity.magnitude * 3.6f; // Kecepatan km/h
                    float speedRatio = Mathf.Clamp01(currentSpeed / maxSpeed);

                    float targetFOV = Mathf.Lerp(normalFOV, maxSpeedFOV, speedRatio);
                    cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, targetFOV, fovSmoothness * Time.fixedDeltaTime);
                }
                // JIKA KAMERA KOKPIT (enableSpeedZoom TIDAK Dicentang) -> Kunci/Kembalikan FOV ke Normal (60)
                else
                {
                    cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, normalFOV, fovSmoothness * Time.fixedDeltaTime);
                }
            }
        }
    }
}