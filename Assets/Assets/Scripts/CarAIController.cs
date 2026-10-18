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

        [Header("AI Tuning")]
        [Tooltip("Kecepatan maksimal di jalan lurus (m/s). 25 m/s = 90 km/jam")]
        public float maxSpeed = 35f;
        [Tooltip("Kecepatan target di tikungan paling tajam (m/s)")]
        public float maxCornerSpeed = 16f;
        [Tooltip("Semakin besar, setir semakin cepat merespons. Semakin kecil, semakin halus")]
        public float steerSmoothing = 5f;
        [Tooltip("Toleransi kelebihan kecepatan sebelum rem aktif (m/s)")]
        public float speedTolerance = 2f;
        [Tooltip("Pembagi kekuatan rem. Semakin besar, rem semakin lembut")]
        public float brakeSoftness = 10f;
        [Tooltip("Kurva kelambatan di tikungan. 1 = linear, 2 = baru melambat banyak di tikungan tajam")]
        public float cornerCurve = 2f;

        [Header("Anti Stuck")]
        [Tooltip("Di bawah kecepatan ini (m/s) saat gas dianggap macet")]
        public float stuckSpeedThreshold = 1.5f;
        [Tooltip("Berapa detik macet sebelum mundur")]
        public float stuckTime = 2.5f;
        [Tooltip("Berapa detik mundur")]
        public float reverseTime = 1.5f;

        [Header("AI Waypoint Target")]
        public Transform waypointContainer;
        [Tooltip("Jarak minimal untuk dianggap sampai di waypoint")]
        public float nodeDistanceThreshold = 6f;
        [Tooltip("Tambahan jarak sampai waypoint per m/s kecepatan")]
        public float nodeDistanceSpeedFactor = 0.4f;
        [Tooltip("Geser jalur ke kiri/kanan (meter) supaya banyak AI tidak bertumpuk. Contoh: -3, 0, 3")]
        public float laneOffset = 0f;

        [Header("Race Progress (Read Only)")]
        public string racerName = "AI 1";
        public int currentLap = 1;
        public int nextCheckpoint = 0;
        public bool finished = false;

        private Transform[] waypoints;
        private int currentWaypointIndex = 0;

        private float throttleInput;
        private float brakeInput;
        private float steerInput;
        private Rigidbody rb;
        private RaceManager raceManager;
        private LapManager lapManager;
        private float stuckTimer;
        private float reverseTimer;

        private float CurrentSpeed
        {
            get
            {
#if UNITY_6000_0_OR_NEWER
                return rb.linearVelocity.magnitude;
#else
                return rb.velocity.magnitude;
#endif
            }
        }

        void Awake()
        {
            rb = GetComponent<Rigidbody>();
            // Menurunkan Center of Mass agar tidak mudah terbalik/tergelincir
            rb.centerOfMass = new Vector3(0f, -0.7f, 0f);
        }

        void Start()
        {
            GetWaypoints();
            // Cari sekali saja, jangan tiap frame
            raceManager = FindFirstObjectByType<RaceManager>();
            lapManager = FindFirstObjectByType<LapManager>();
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

            // Mulai dari waypoint terdekat, bukan selalu dari index 0
            currentWaypointIndex = GetClosestWaypointIndex();
        }

        int GetClosestWaypointIndex()
        {
            if (waypoints == null || waypoints.Length == 0) return 0;

            int best = 0;
            float bestDist = float.MaxValue;
            for (int i = 0; i < waypoints.Length; i++)
            {
                float d = (waypoints[i].position - transform.position).sqrMagnitude;
                if (d < bestDist)
                {
                    bestDist = d;
                    best = i;
                }
            }
            return best;
        }

        // Dipanggil oleh Checkpoint.cs saat mobil AI melewati checkpoint
        public void PassedCheckpoint(int index)
        {
            if (finished || lapManager == null) return;
            if (index != nextCheckpoint) return; // urutan harus benar

            nextCheckpoint++;
            if (nextCheckpoint >= lapManager.totalCheckpoints)
            {
                nextCheckpoint = 0;

                if (currentLap >= lapManager.totalLaps)
                {
                    finished = true;
                    if (raceManager != null) raceManager.RegisterFinish(racerName, false);
                    Debug.Log($"{racerName} FINISH!");
                }
                else
                {
                    currentLap++;
                }
            }
        }

        void Update()
        {
            if (raceManager != null && !raceManager.raceStarted)
            {
                // Rem tangan aktif sebelum balapan mulai (atau setelah balapan dihentikan)
                throttleInput = 0f;
                brakeInput = 1f;
                steerInput = 0f;
                stuckTimer = 0f;
                reverseTimer = 0f;
            }
            else if (finished)
            {
                // Sudah finish: lepas gas, rem pelan sampai berhenti
                throttleInput = 0f;
                brakeInput = 0.5f;
                steerInput = 0f;
            }
            else
            {
                CalculateAISteeringAndThrottle();
            }

            // Mesh roda tetap di-update meski balapan belum mulai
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

            float speed = CurrentSpeed;

            Transform target = waypoints[currentWaypointIndex];

            // Geser target ke samping sesuai laneOffset (arah jalur = waypoint saat ini ke berikutnya)
            Vector3 nextPos = waypoints[(currentWaypointIndex + 1) % waypoints.Length].position;
            Vector3 dir = (nextPos - target.position).normalized;
            Vector3 side = Vector3.Cross(Vector3.up, dir);
            Vector3 targetPos = target.position + side * laneOffset;

            Vector3 local = transform.InverseTransformPoint(targetPos);

            // Abaikan beda tinggi supaya jarak dan sudut tidak terpengaruh sumbu Y
            local.y = 0f;

            // --- STEERING ---
            // Sudut ke target dalam derajat, lalu dibagi sudut setir maksimal
            float angle = Mathf.Atan2(local.x, local.z) * Mathf.Rad2Deg;
            float targetSteer = Mathf.Clamp(angle / maxSteerAngle, -1f, 1f);

            // Haluskan supaya setir tidak loncat-loncat
            steerInput = Mathf.Lerp(steerInput, targetSteer, Time.deltaTime * steerSmoothing);

            // --- KECEPATAN ---
            // Makin tajam tikungan, makin rendah kecepatan targetnya
            float turn = Mathf.Pow(Mathf.Abs(targetSteer), cornerCurve);
            float desiredSpeed = Mathf.Lerp(maxSpeed, maxCornerSpeed, turn);

            if (speed > desiredSpeed + speedTolerance)
            {
                // Terlalu cepat: lepas gas dan rem lembut
                throttleInput = 0f;
                brakeInput = Mathf.Clamp01((speed - desiredSpeed) / brakeSoftness);
            }
            else if (speed > desiredSpeed)
            {
                // Sedikit kelebihan: cukup lepas gas
                throttleInput = 0f;
                brakeInput = 0f;
            }
            else
            {
                throttleInput = 1f;
                brakeInput = 0f;
            }

            // --- ANTI STUCK ---
            if (reverseTimer > 0f)
            {
                // Mundur sambil setir berlawanan supaya lepas dari tabrakan
                reverseTimer -= Time.deltaTime;
                throttleInput = -1f;
                brakeInput = 0f;
                steerInput = -targetSteer;
            }
            else
            {
                if (throttleInput > 0.5f && speed < stuckSpeedThreshold)
                    stuckTimer += Time.deltaTime;
                else
                    stuckTimer = 0f;

                if (stuckTimer >= stuckTime)
                {
                    stuckTimer = 0f;
                    reverseTimer = reverseTime;
                }
            }

            // --- PINDAH WAYPOINT ---
            // Threshold makin besar kalau mobil makin kencang
            float threshold = nodeDistanceThreshold + speed * nodeDistanceSpeedFactor;

            // Pindah kalau sudah dekat, atau waypoint sudah terlewat (ada di belakang)
            bool closeEnough = local.magnitude < threshold;
            bool passed = local.z < 0f && local.magnitude < threshold * 2f;

            if (closeEnough || passed)
            {
                currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Length;
            }
        }

        void HandleMotor()
        {
            // Gas ke roda belakang
            float torque = throttleInput * motorTorque;
            rearLeftCollider.motorTorque = torque;
            rearRightCollider.motorTorque = torque;

            // Rem ke keempat roda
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

            // Garis dari mobil ke waypoint target (saat Play)
            if (Application.isPlaying && waypoints != null && waypoints.Length > 0)
            {
                Gizmos.color = Color.green;
                Gizmos.DrawLine(transform.position, waypoints[currentWaypointIndex].position);
            }
        }
    }
}