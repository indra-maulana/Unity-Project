using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class ObjectFloatScript : MonoBehaviour
{
    // Variabel publik (bisa diatur di Inspector)
    public float waterLevel = 0.0f;
    public float floatThreshold = 2.0f;
    public float waterDensity = 0.125f;
    public float downForce = 4.0f;

    // Variabel private untuk perhitungan
    private float forceFactor;
    private Vector3 floatForce;
    
    // Variabel untuk menyimpan Rigidbody (agar lebih efisien)
    private Rigidbody rb;
    
    // Variabel untuk menyimpan massa tambahan (pemain)
    private float extraMass = 0.0f;

    
    void Start()
    {
        // Mengambil komponen Rigidbody sekali saja saat mulai
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        // Menghitung seberapa dalam objek berada
        forceFactor = 1.0f - ((transform.position.y - waterLevel) / floatThreshold);

        // Jika objek masih berada di dalam air (atau di batasnya)
        if (forceFactor > 0.0f)
        {
            // Hitung massa total = massa kapal + massa pemain
            float totalMass = rb.mass + extraMass;
            
            // Hitung gaya apung (buoyant force)
            // BARIS INI SUDAH DIPERBAIKI: menggunakan .linearVelocity.y
            floatForce = -Physics.gravity * totalMass * (forceFactor - rb.linearVelocity.y * waterDensity);
            
            // Tambahkan gaya ke bawah tambahan (jika perlu, untuk stabilitas)
            floatForce += new Vector3(0.0f, -downForce * totalMass, 0.0f);
            
            // Terapkan gaya ke Rigidbody kapal
            rb.AddForceAtPosition(floatForce, transform.position);
        }
    }

    // Fungsi ini dipanggil saat ada objek MASUK ke Trigger
    void OnTriggerEnter(Collider other)
    {
        // Cek apakah itu "Player" dan punya Rigidbody
        if (other.CompareTag("Player") && other.GetComponent<Rigidbody>())
        {
            // Tambahkan massa pemain ke variabel extraMass
            extraMass += other.GetComponent<Rigidbody>().mass;
        }
    }

    // Fungsi ini dipanggil saat ada objek KELUAR dari Trigger
    void OnTriggerExit(Collider other)
    {
        // Cek apakah itu "Player" dan punya Rigidbody
        if (other.CompareTag("Player") && other.GetComponent<Rigidbody>())
        {
            // Kurangi massa pemain dari variabel extraMass
            extraMass -= other.GetComponent<Rigidbody>().mass;
        }
    }
}