using System.Collections;
using UnityEngine;

public class CarTestController : MonoBehaviour
{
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
    public float boostForce = 3000f;       // Dorongan tenaga instan
    public float boostDuration = 2f;        // Durasi efek boost aktif
    public float boostCooldown = 5f;        // Waktu tunggu sebelum bisa boost lagi
    public bool canBoost = true;
    public bool isBoosting = false;

    [Header("Boost Visuals & SFX")]
    public ParticleSystem boostParticles;
    public AudioClip boostSFX;

    [Header("Engine Audio Settings")]
    public AudioSource engineAudioSource;
    public float minPitch = 0.8f;
    public float maxPitch = 2.5f;
    public float maxReferenceSpeed = 40f; // Kecepatan dalam m/s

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

    private void Awake()
    {
        controls = new CarControls();
        rb = GetComponent<Rigidbody>();
    }

    private void OnEnable()
    {
        controls.Enable();
    }

    private void OnDisable()
    {
        controls.Disable();
    }

    private void Start()
    {
        // Jalankan audio mesin saat game dimulai
        if (engineAudioSource != null)
        {
            engineAudioSource.loop = true;
            engineAudioSource.playOnAwake = false;
            engineAudioSource.Play();
        }

        Debug.Log("<color=cyan>[BOOST SYSTEM]</color> Sistem Siap! Tekan tombol Boost untuk mencoba.");
    }

    private void Update()
    {
        if (rb != null)
        {
            currentSpeedKmh = rb.linearVelocity.magnitude * 3.6f;
            normalizedSpeed = Mathf.Clamp01(currentSpeedKmh / maxAeroSpeed);
        }

        steerInput = controls.Driving.Steer.ReadValue<float>();
        throttleInput = controls.Driving.Throttle.ReadValue<float>();
        brakeInput = controls.Driving.Brake.ReadValue<float>();

        isBraking = brakeInput > 0.1f;

        // Pemicu Boost menggunakan New Input System
        if (controls.Driving.Boost.WasPressedThisFrame())
        {
            if (canBoost)
            {
                StartCoroutine(BoostRoutine());
            }
            else
            {
                Debug.LogWarning("<color=orange>[BOOST WARNING]</color> Boost masih COOLDOWN! Tunggu sebentar lagi.");
            }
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

        // Tambahan torsi ekstra selama durasi boost berlangsung
        if (isBoosting) 
        {
            appliedForce += (boostForce * 0.5f);
        }

        rearLeftWheel.motorTorque = throttleInput * appliedForce;
        rearRightWheel.motorTorque = throttleInput * appliedForce;
    }

    private void ApplySteering()
    {
        float steerAngle = steerInput * maxSteerAngle;
        frontLeftWheel.steerAngle = steerAngle;
        frontRightWheel.steerAngle = steerAngle;
    }

    private void ApplyBraking()
    {
        float currentBrake = brakeInput * brakeTorque;
        frontLeftWheel.brakeTorque = currentBrake;
        frontRightWheel.brakeTorque = currentBrake;
        rearLeftWheel.brakeTorque = currentBrake;
        rearRightWheel.brakeTorque = currentBrake;
    }

    // --- FITUR AUDIO MESIN ---
    private void UpdateEngineAudio()
    {
        if (engineAudioSource == null || rb == null) return;

        float currentSpeedMPS = rb.linearVelocity.magnitude;
        float speedRatio = Mathf.Clamp01(currentSpeedMPS / maxReferenceSpeed);
        engineAudioSource.pitch = Mathf.Lerp(minPitch, maxPitch, speedRatio);
    }

    // --- FITUR SFX TABRAKAN ---
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.relativeVelocity.magnitude > minCollisionForce &&
            sfxAudioSource != null && collisionSFX != null)
        {
            sfxAudioSource.PlayOneShot(collisionSFX);
        }
    }

    // --- FITUR TIRE SMOKE VFX ---
    private void UpdateTireSmoke()
    {
        if (tireSmokeLeft == null || tireSmokeRight == null || rb == null) return;

        // Asap muncul jika sedang mengerem/handbrake DAN mobil sedang melaju
        bool shouldEmit = isBraking && rb.linearVelocity.magnitude > 3f;

        if (shouldEmit)
        {
            if (!tireSmokeLeft.isPlaying) tireSmokeLeft.Play();
            if (!tireSmokeRight.isPlaying) tireSmokeRight.Play();
        }
        else
        {
            if (tireSmokeLeft.isPlaying) tireSmokeLeft.Stop();
            if (tireSmokeRight.isPlaying) tireSmokeRight.Stop();
        }
    }

    // --- FITUR BOOST COROUTINE (Sistem Boost + Cooldown + Himbauan Console) ---
    public IEnumerator BoostRoutine()
    {
        canBoost = false;
        isBoosting = true;

        Debug.Log($"<color=green>[BOOST AKTIF!]</color> Mobil terdorong! Durasi: {boostDuration} detik.");

        // 1. Berikan dorongan fisik instan ke depan
        if (rb != null)
        {
            rb.AddForce(transform.forward * boostForce, ForceMode.Impulse);
        }

        // 2. Mainkan Visual VFX & Suara SFX Boost
        if (boostParticles != null) boostParticles.Play();
        if (sfxAudioSource != null && boostSFX != null) sfxAudioSource.PlayOneShot(boostSFX);

        // 3. Tunggu hingga durasi boost selesai
        yield return new WaitForSeconds(boostDuration);

        isBoosting = false;
        if (boostParticles != null) boostParticles.Stop();

        Debug.Log($"<color=yellow>[BOOST HABIS]</color> Memulai Cooldown selama {boostCooldown} detik...");

        // 4. Proses Cooldown (tunggu sebelum bisa menekan boost lagi)
        yield return new WaitForSeconds(boostCooldown);

        canBoost = true;
        Debug.Log("<color=cyan>[BOOST SIAP!]</color> Cooldown selesai! Kamu bisa Boost lagi sekarang.");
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