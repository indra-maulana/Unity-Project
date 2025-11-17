using UnityEngine;

public class TrashItem : MonoBehaviour
{
    [Header("Pengaturan Sampah")]
    public int pointsValue = 1; // Poin yang didapat saat diambil
    public float lifeTime = 15.0f; // Waktu (detik) sebelum hilang sendiri

    void Start()
    {
        // Ini akan menghancurkan sampah secara otomatis setelah 'lifeTime'
        Destroy(gameObject, lifeTime);
    }

    // Fungsi ini berjalan saat ada sesuatu MASUK ke Trigger
    void OnTriggerEnter(Collider other)
    {
        // Kita cek apakah yang menabrak adalah kapal
        // (Kita akan menandai kapal kita dengan "Boat" di langkah selanjutnya)
        if (other.CompareTag("Boat"))
        {
            // 1. Beri tahu Manajer Poin untuk menambah skor
            if (PlayerStatsManager.instance != null)
            {
                PlayerStatsManager.instance.AddPoints(pointsValue);
            }

            // 2. Hancurkan objek sampah ini
            Destroy(gameObject);
        }
    }
}