using UnityEngine;

public class KinematicFloatAnimation : MonoBehaviour
{
    [Header("Pengaturan Posisi (Naik-Turun)")]
    public float waterLevel = 0.0f;     // Ketinggian air
    public float bobAmplitude = 0.25f;  // Seberapa tinggi/rendah ombaknya
    public float bobFrequency = 0.5f;   // Seberapa cepat naik-turun

    [Header("Pengaturan Rotasi (Miring)")]
    public float tiltAmount = 2.0f;     // Seberapa miring kapalnya (derajat)
    public float tiltFrequency = 0.4f;  // Seberapa cepat miringnya

    private Vector3 startPosition;
    private Quaternion startRotation;

    void Start()
    {
        // Simpan posisi & rotasi awal
        startPosition = transform.position;
        startRotation = transform.rotation;
    }

    // Gunakan FixedUpdate agar sinkron dengan Rigidbody Kinematic
    void FixedUpdate()
    {
        // --- GERAKAN NAIK-TURUN (BOBBING) ---
        // Kita gunakan Sin (gelombang sinus) untuk gerakan naik-turun yang mulus
        float bobOffset = Mathf.Sin(Time.time * bobFrequency) * bobAmplitude;
        
        // Atur posisi Y = ketinggian air + offset ombak
        // Kita pertahankan X dan Z dari posisi awal
        transform.position = new Vector3(startPosition.x, 
                                       waterLevel + bobOffset, 
                                       startPosition.z);

        // --- GERAKAN MIRING (TILTING) ---
        // Kita gunakan Sin dan Cos agar gerakan miringnya tidak monoton
        float tiltZ = Mathf.Sin(Time.time * tiltFrequency) * tiltAmount;
        float tiltX = Mathf.Cos(Time.time * tiltFrequency * 0.8f) * tiltAmount; // 0.8f agar sedikit beda

        // Terapkan rotasi
        transform.rotation = startRotation * Quaternion.Euler(tiltX, 0, tiltZ);
    }
}