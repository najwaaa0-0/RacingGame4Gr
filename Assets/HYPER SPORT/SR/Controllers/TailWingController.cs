using UnityEngine;

namespace VehicleTest
{
    public class TailWingController : MonoBehaviour
    {
        [Header("References")]
        public CarTestController playerController;
        public AICarController aiController;

        [Tooltip("Wing transform that will rotate")]
        public Transform wingTransform;

        [Header("Deployment Settings")]
        public float deploySpeed = 120f;
        public float retractedAngle = 0f;
        public float deployedAngle = 25f;
        public float rotationSpeed = 5f;

        private float currentAngle;

        void Start()
        {
            // Deteksi otomatis script mana yang terpasang di mobil
            if (!playerController) playerController = GetComponentInParent<CarTestController>();
            if (!aiController) aiController = GetComponentInParent<AICarController>();

            if (wingTransform != null)
                currentAngle = wingTransform.localEulerAngles.x;
        }

        void Update()
        {
            if (wingTransform == null) return;

            float currentSpeedKmh = 0f;

            // Ambil speed dari Player ATAU AI
            if (playerController != null)
                currentSpeedKmh = playerController.currentSpeedKmh;
            else if (aiController != null)
                currentSpeedKmh = aiController.GetComponent<Rigidbody>().linearVelocity.magnitude * 3.6f;
            else
                return; // Jika tidak ada controller sama sekali, batalkan

            UpdateWingRotation(currentSpeedKmh);
        }

        void UpdateWingRotation(float speed)
        {
            float targetAngle = speed >= deploySpeed ? deployedAngle : retractedAngle;

            currentAngle = Mathf.Lerp(currentAngle, targetAngle, Time.deltaTime * rotationSpeed);

            Vector3 localEuler = wingTransform.localEulerAngles;
            localEuler.x = currentAngle;
            wingTransform.localEulerAngles = localEuler;
        }
    }
}