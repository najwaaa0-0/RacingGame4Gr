using System.Collections;
using UnityEngine;

public class CarTestController : MonoBehaviour
{
    [Header("Race")]
    public RaceManager raceManager;   // kalau kosong, dicari otomatis

    [Header("Wheel Colliders")]
    public WheelCollider frontLeftWheel;
    public WheelCollider frontRightWheel;
    public WheelCollider rearLeftWheel;
    public WheelCollider rearRightWheel;

    [Header("Wheel Meshes")]
    public Transform frontLeftTransform;
    public Transform frontRightTransform;
    public Transform rearLeftTransform;
    public Transform rearRightTransform;

    [Header("Drive Settings")]
    public float motorTorque = 5000f;
    public float brakeTorque = 9000f;
    public float maxSteerAngle = 30f;

    [Header("Speed (Read Only)")]
    public float currentSpeedKmh = 0f;
    public float maxAeroSpeed = 180f;
    public float normalizedSpeed = 0f;

    [Header("State (Read Only)")]
    public bool isBraking = false;

    [Header("Boost Settings")]
    public float boostForce = 3000f;
    public float boostDuration = 2f;
    public float boostCooldown = 5f;
    public bool canBoost = true;
    public bool isBoosting = false;

    [Header("Boost Visuals & SFX")]
    public ParticleSystem boostParticles;
    public AudioClip boostSFX;

    [Header("Engine Audio Settings")]
    public AudioSource engineAudioSource;
    public float minPitch = 0.8f;
    public float maxPitch = 2.5f;
    public float maxReferenceSpeed = 40f;

    [Header("SFX Settings")]
    public AudioSource sfxAudioSource;
    public AudioClip collisionSFX;
    public float minCollisionForce = 5f;

    [Header("Tire Smoke VFX")]
    public ParticleSystem tireSmokeLeft;
    public ParticleSystem tireSmokeRight;

    private float steerInput;
    private float throttleInput;
    private float brakeInput;
    private CarControls controls;
    private Rigidbody rb;

    // Mobil boleh dikendalikan hanya kalau balapan sudah mulai
    private bool RaceActive => raceManager == null || raceManager.raceStarted;

    private void Awake()
    {
        controls = new CarControls();
        rb = GetComponent<Rigidbody>();
        if (raceManager == null)
            raceManager = FindFirstObjectByType<RaceManager>();
    }

    private void OnEnable()  { controls.Enable(); }
    private void OnDisable() { controls.Disable(); }

    private void Start()
    {
        if (engineAudioSource != null)
        {
            engineAudioSource.loop = true;
            engineAudioSource.playOnAwake = false;
            engineAudioSource.Play();
        }
    }

    private void Update()
    {
        if (rb != null)
        {
            currentSpeedKmh = rb.linearVelocity.magnitude * 3.6f;
            normalizedSpeed = Mathf.Clamp01(currentSpeedKmh / maxAeroSpeed);
        }

        bool active = RaceActive && Time.timeScale > 0f;

        steerInput    = active ? controls.Driving.Steer.ReadValue<float>()    : 0f;
        throttleInput = active ? controls.Driving.Throttle.ReadValue<float>() : 0f;
        brakeInput    = active ? controls.Driving.Brake.ReadValue<float>()    : 0f;

        isBraking = brakeInput > 0.1f;

        if (active && controls.Driving.Boost.WasPressedThisFrame())
        {
            if (canBoost) StartCoroutine(BoostRoutine());
            else Debug.LogWarning("<color=orange>[BOOST WARNING]</color> Boost masih COOLDOWN! Tunggu sebentar lagi.");
        }

        UpdateWheelVisuals();
        UpdateEngineAudio();
        UpdateTireSmoke();
    }

    private void FixedUpdate()
    {
        ApplyMotor();
        ApplySteering();
        ApplyBraking();
    }

    private void ApplyMotor()
    {
        float appliedForce = motorTorque;
        if (isBoosting) appliedForce += (boostForce * 0.5f);

        rearLeftWheel.motorTorque  = throttleInput * appliedForce;
        rearRightWheel.motorTorque = throttleInput * appliedForce;
    }

    private void ApplySteering()
    {
        float steerAngle = steerInput * maxSteerAngle;
        frontLeftWheel.steerAngle  = steerAngle;
        frontRightWheel.steerAngle = steerAngle;
    }

    private void ApplyBraking()
    {
        // Sebelum balapan mulai (countdown), mobil ditahan penuh
        float currentBrake = RaceActive ? brakeInput * brakeTorque : brakeTorque;

        frontLeftWheel.brakeTorque  = currentBrake;
        frontRightWheel.brakeTorque = currentBrake;
        rearLeftWheel.brakeTorque   = currentBrake;
        rearRightWheel.brakeTorque  = currentBrake;
    }

    private void UpdateEngineAudio()
    {
        if (engineAudioSource == null || rb == null) return;

        float speedRatio = Mathf.Clamp01(rb.linearVelocity.magnitude / maxReferenceSpeed);
        engineAudioSource.pitch = Mathf.Lerp(minPitch, maxPitch, speedRatio);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.relativeVelocity.magnitude > minCollisionForce &&
            sfxAudioSource != null && collisionSFX != null)
        {
            sfxAudioSource.PlayOneShot(collisionSFX);
        }
    }

    private void UpdateTireSmoke()
    {
        if (tireSmokeLeft == null || tireSmokeRight == null || rb == null) return;

        bool shouldEmit = isBraking && rb.linearVelocity.magnitude > 3f;

        if (shouldEmit)
        {
            if (!tireSmokeLeft.isPlaying)  tireSmokeLeft.Play();
            if (!tireSmokeRight.isPlaying) tireSmokeRight.Play();
        }
        else
        {
            if (tireSmokeLeft.isPlaying)  tireSmokeLeft.Stop();
            if (tireSmokeRight.isPlaying) tireSmokeRight.Stop();
        }
    }

    public IEnumerator BoostRoutine()
    {
        canBoost = false;
        isBoosting = true;

        Debug.Log($"<color=green>[BOOST AKTIF!]</color> Durasi: {boostDuration} detik.");

        if (rb != null)
            rb.AddForce(transform.forward * boostForce, ForceMode.Impulse);

        if (boostParticles != null) boostParticles.Play();
        if (sfxAudioSource != null && boostSFX != null) sfxAudioSource.PlayOneShot(boostSFX);

        yield return new WaitForSeconds(boostDuration);

        isBoosting = false;
        if (boostParticles != null) boostParticles.Stop();

        yield return new WaitForSeconds(boostCooldown);

        canBoost = true;
        Debug.Log("<color=cyan>[BOOST SIAP!]</color> Cooldown selesai.");
    }

    private void UpdateWheelVisuals()
    {
        UpdateSingleWheel(frontLeftWheel, frontLeftTransform);
        UpdateSingleWheel(frontRightWheel, frontRightTransform);
        UpdateSingleWheel(rearLeftWheel, rearLeftTransform);
        UpdateSingleWheel(rearRightWheel, rearRightTransform);
    }

    private void UpdateSingleWheel(WheelCollider wc, Transform tf)
    {
        if (wc == null || tf == null) return;
        wc.GetWorldPose(out Vector3 pos, out Quaternion rot);
        tf.position = pos;
        tf.rotation = rot;
    }
}