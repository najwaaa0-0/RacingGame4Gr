using UnityEngine;

public class controller : MonoBehaviour
{
    [Header("Race Reference (Bab 11)")]
    public RaceManager raceManager;

    [Header("Wheel Colliders (Fisika)")]
    public WheelCollider[] wheels; // 0: Depan Kiri, 1: Depan Kanan, 2: Belakang Kiri, 3: Belakang Kanan

    [Header("Wheel Visuals (Model Ban 3D)")]
    public Transform[] wheelTransforms; 

    [Header("Car Settings")]
    public float motorTorque = 2500f;
    public float brakeTorque = 1500f; 
    public float steeringMax = 30f;
    public float steerSpeed = 15f; // Naikkan agar setir lincah merespons input

    // Input System
    private InputSystem_Actions controls;
    private float inputVertical;
    private float inputHorizontal;
    private float currentSteerAngle;

    void Awake()
    {
        controls = new InputSystem_Actions();
    }

    void Start()
{
    Rigidbody rb = GetComponent<Rigidbody>();
    if (rb != null)
    {
        // Ubah dari -0.4f menjadi -1.0f
        rb.centerOfMass = new Vector3(0f, -1.0f, 0f);
    }
}

    void OnEnable()
    {
        controls.Player.Enable();
    }

    void OnDisable()
    {
        controls.Player.Disable();
    }

    void Update()
    {
        Vector2 moveInput = controls.Player.Move.ReadValue<Vector2>();
        inputHorizontal = moveInput.x;
        inputVertical = moveInput.y;
    }

    void FixedUpdate()
    {
        // 1. Perhalus Belokan Setir
        float targetSteer = inputHorizontal * steeringMax;
        currentSteerAngle = Mathf.MoveTowards(currentSteerAngle, targetSteer, steerSpeed * 10f * Time.fixedDeltaTime);

        if (wheels != null && wheels.Length >= 2)
        {
            if (wheels[0] != null) wheels[0].steerAngle = currentSteerAngle;
            if (wheels[1] != null) wheels[1].steerAngle = currentSteerAngle;
        }

        // 2. Kunci Gas Saat Countdown Race
        float effectiveInput = (raceManager != null && !raceManager.raceStarted) ? 0f : inputVertical;

        // 3. Tenaga Mesin & Rem (Roda Belakang sebagai Penggerak)
        if (wheels != null)
        {
            for (int i = 0; i < wheels.Length; i++)
            {
                if (wheels[i] == null) continue;

                if (Mathf.Abs(effectiveInput) > 0.05f)
                {
                    wheels[i].motorTorque = effectiveInput * motorTorque;
                    wheels[i].brakeTorque = 0f;
                }
                else
                {
                    wheels[i].motorTorque = 0f;
                    wheels[i].brakeTorque = brakeTorque;
                }
            }
        }

        UpdateWheelVisuals();
    }

    void UpdateWheelVisuals()
    {
        if (wheels == null || wheelTransforms == null) return;

        for (int i = 0; i < wheels.Length; i++)
        {
            if (wheels[i] != null && i < wheelTransforms.Length && wheelTransforms[i] != null)
            {
                Vector3 pos;
                Quaternion rot;
                wheels[i].GetWorldPose(out pos, out rot);

                wheelTransforms[i].position = pos;
                wheelTransforms[i].rotation = rot;
            }
        }
    }
}