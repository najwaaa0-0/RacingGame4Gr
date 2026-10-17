using UnityEngine;

namespace VehicleTest
{
    [RequireComponent(typeof(Rigidbody))]
    public class AICarController : MonoBehaviour
    {
        [Header("Wheel Colliders")]
        public WheelCollider frontLeftCollider;
        public WheelCollider frontRightCollider;
        public WheelCollider rearLeftCollider;
        public WheelCollider rearRightCollider;

        [Header("Wheel Meshes")]
        public Transform frontLeftMesh;
        public Transform frontRightMesh;
        public Transform rearLeftMesh;
        public Transform rearRightMesh;

        [Header("Drive Settings")]
        public float motorTorque = 1200f;
        public float brakeTorque = 3000f;
        public float maxSteerAngle = 30f;
        [Tooltip("Batas sudut belok (0-1) di mana AI mulai mengerem saat belok tajam")]
        public float brakeAngleThreshold = 0.3f;

        [Header("AI Waypoint Target")]
        public Transform waypointContainer; 
        public float nodeDistanceThreshold = 6f; 

        private Transform[] waypoints;
        private int currentWaypointIndex = 0;

        private float throttleInput;
        private float brakeInput;
        private float steerInput;
        private Rigidbody rb;

        void Awake()
        {
            rb = GetComponent<Rigidbody>();
            // Menurunkan Center of Mass lebih rendah agar tidak mudah terbalik/tergelincir
            rb.centerOfMass = new Vector3(0f, -0.7f, 0f);
        }

        void Start()
        {
            GetWaypoints();
        }

        void GetWaypoints()
        {
            if (waypointContainer == null) return;

            int childCount = waypointContainer.childCount;
            waypoints = new Transform[childCount];
            for (int i = 0; i < childCount; i++)
            {
                waypoints[i] = waypointContainer.GetChild(i);
            }
        }

        void Update()
        {
            RaceManager raceManager = FindFirstObjectByType<RaceManager>();
            if (raceManager != null && !raceManager.raceStarted)
            {
                throttleInput = 0f;
                brakeInput = 1f; // Rem tangan aktif sebelum balapan mulai
                steerInput = 0f;
                return;
            }

            CalculateAISteeringAndThrottle();
            UpdateWheelMeshes();
        }

        void FixedUpdate()
        {
            HandleMotor();
            HandleSteering();
        }

        void CalculateAISteeringAndThrottle()
        {
            if (waypoints == null || waypoints.Length == 0) return;

            Transform targetWaypoint = waypoints[currentWaypointIndex];
            Vector3 relativeVector = transform.InverseTransformPoint(targetWaypoint.position);

            // Hitung sudut kemudi (-1 sampai 1)
            steerInput = (relativeVector.x / relativeVector.magnitude);

            // LOGIKA PENGEREMAN TIKUNGAN:
            // Jika AI harus berbelok tajam (steerInput lebih dari threshold), kurangi gas dan rem!
            float turnAbs = Mathf.Abs(steerInput);
            if (turnAbs > brakeAngleThreshold)
            {
                throttleInput = 0.1f; // Turunkan gas
                brakeInput = turnAbs; // Berikan rem proporsional sesuai tajamnya tikungan
            }
            else
            {
                throttleInput = 1f;   // Gas penuh jika jalan lurus
                brakeInput = 0f;     // Lepas rem
            }

            // Pindah ke waypoint berikutnya jika sudah dekat
            if (relativeVector.magnitude < nodeDistanceThreshold)
            {
                currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Length;
            }
        }

        void HandleMotor()
        {
            // Aplikasikan Gas
            float torque = throttleInput * motorTorque;
            rearLeftCollider.motorTorque = torque;
            rearRightCollider.motorTorque = torque;

            // Aplikasikan Rem ke keempat roda
            float currentBrake = brakeInput * brakeTorque;
            frontLeftCollider.brakeTorque = currentBrake;
            frontRightCollider.brakeTorque = currentBrake;
            rearLeftCollider.brakeTorque = currentBrake;
            rearRightCollider.brakeTorque = currentBrake;
        }

        void HandleSteering()
        {
            float steer = steerInput * maxSteerAngle;
            frontLeftCollider.steerAngle = steer;
            frontRightCollider.steerAngle = steer;
        }

        void UpdateWheelMeshes()
        {
            UpdateSingleWheel(frontLeftCollider, frontLeftMesh);
            UpdateSingleWheel(frontRightCollider, frontRightMesh);
            UpdateSingleWheel(rearLeftCollider, rearLeftMesh);
            UpdateSingleWheel(rearRightCollider, rearRightMesh);
        }

        void UpdateSingleWheel(WheelCollider collider, Transform mesh)
        {
            if (collider == null || mesh == null) return;
            collider.GetWorldPose(out Vector3 pos, out Quaternion rot);
            mesh.position = pos;
            mesh.rotation = rot;
        }

        void OnDrawGizmos()
        {
            if (waypointContainer == null) return;

            int count = waypointContainer.childCount;
            if (count == 0) return;

            Gizmos.color = Color.yellow;

            for (int i = 0; i < count; i++)
            {
                Transform currentPoint = waypointContainer.GetChild(i);
                if (currentPoint == null) continue;

                Gizmos.DrawSphere(currentPoint.position, 0.5f);

                Transform nextPoint = waypointContainer.GetChild((i + 1) % count);
                if (nextPoint != null)
                {
                    Gizmos.DrawLine(currentPoint.position, nextPoint.position);
                }
            }
        }
    }
}