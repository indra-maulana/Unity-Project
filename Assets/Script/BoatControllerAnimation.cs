using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BoatControllerAnimation : MonoBehaviour
{
    [Header("Pengaturan Mengemudi")]
    public float moveSpeed = 10.0f;
    public float turnSpeed = 25.0f;

    [Header("Referensi (Wajib Diisi)")]
    public Transform boatCameraTarget; // Target untuk Cinemachine
    public Transform exitPosition;     // Posisi pemain 'keluar'

    [Header("Animasi Apung")]
    public float waterLevel = -0.1f;
    public float bobAmplitude = 0.2f;
    public float bobFrequency = 1.5f;

    [Header("Animasi Miring")]
    public float tiltAmount = 2.0f;
    public float tiltFrequency = 1.5f;

    // Variabel ini akan dikontrol oleh script PlayerInteract
    [HideInInspector]
    public bool isEngineOn = false;

    // --- Variabel Internal ---
    private Rigidbody rb;
    private Vector3 currentBasePosition;
    private Quaternion currentBaseRotation;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true; 
        currentBasePosition = transform.position;
        currentBaseRotation = transform.rotation;
    }

    void FixedUpdate()
    {
        // --- 1. DAPATKAN INPUT HANYA JIKA MESIN NYALA ---
        float moveInput = 0f;
        float turnInput = 0f;

        if (isEngineOn)
        {
            if (Input.GetKey(KeyCode.W)) moveInput = 1f;
            else if (Input.GetKey(KeyCode.S)) moveInput = -1f;

            if (Input.GetKey(KeyCode.D)) turnInput = 1f;
            else if (Input.GetKey(KeyCode.A)) turnInput = -1f;
        }
        
        // (Sisa script Anda SAMA seperti sebelumnya)
        // ...
        // --- 2. UPDATE 'BASE' ROTATION (Hanya dari Kemudi) ---
        Quaternion turnDelta = Quaternion.Euler(0f, turnInput * turnSpeed * Time.fixedDeltaTime, 0f);
        currentBaseRotation *= turnDelta;

        // --- 3. UPDATE 'BASE' POSITION (Hanya dari Kemudi) ---
        Vector3 moveDelta = currentBaseRotation * Vector3.left * moveInput * moveSpeed * Time.fixedDeltaTime;
        currentBasePosition += moveDelta;

        // --- 4. HITUNG OFFSET ANIMASI (Stabil) ---
        float bobOffset = Mathf.Sin(Time.time * bobFrequency) * bobAmplitude;
        float tiltZ = Mathf.Sin(Time.time * tiltFrequency) * tiltAmount;
        float tiltX = Mathf.Cos(Time.time * tiltFrequency * 0.8f) * tiltAmount;
        Quaternion tiltAnimation = Quaternion.Euler(tiltX, 0, tiltZ);

        // --- 5. GABUNGKAN 'BASE' DAN 'ANIMASI' ---
        Vector3 finalPosition = new Vector3(currentBasePosition.x, waterLevel + bobOffset, currentBasePosition.z);
        Quaternion finalRotation = currentBaseRotation * tiltAnimation;
        rb.MovePosition(finalPosition);
        rb.MoveRotation(finalRotation);
    }
}