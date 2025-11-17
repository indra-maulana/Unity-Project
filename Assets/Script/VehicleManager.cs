using UnityEngine;
using Unity.Cinemachine; // Gunakan ini untuk Unity 6

public class VehicleManager : MonoBehaviour
{
    [Header("Referensi Objek")]
    public GameObject playerArmature; // Seret PlayerArmature Anda
    
    [Header("Referensi Kamera (PENTING)")]
    // Seret 'PlayerFollowCamera' asli Anda (Priority 10) ke sini
    public CinemachineCamera playerCamera; 
    
    // Seret 'BoatFollowCamera' baru Anda (Priority 9) ke sini
    public CinemachineCamera boatCamera; 

    // Variabel internal
    private bool isDrivingBoat = false;
    private BoatControllerAnimation currentBoat;

    void Update()
    {
        // Hanya cek 'E' untuk KELUAR jika kita sedang mengemudi
        if (isDrivingBoat && Input.GetKeyDown(KeyCode.E))
        {
            ExitBoat();
        }
    }

    // Fungsi ini akan dipanggil oleh script di Pemain
    public void AttemptEnterBoat(BoatControllerAnimation boat)
    {
        if (!isDrivingBoat && boat != null && !boat.isEngineOn)
        {
            currentBoat = boat;
            isDrivingBoat = true;

            // --- LOGIKA BARU: TUKAR PRIORITAS KAMERA ---
            // Naikkan prioritas kamera kapal agar aktif
            boatCamera.Priority = 11; 
            // Turunkan prioritas kamera pemain agar nonaktif
            playerCamera.Priority = 9;
            // ------------------------------------------

            // Nyalakan mesin kapal
            boat.isEngineOn = true;

            // Sembunyikan pemain
            playerArmature.SetActive(false);
        }
    }

    void ExitBoat()
    {
        if (currentBoat == null) return;

        // Matikan mesin kapal
        currentBoat.isEngineOn = false;

        // --- LOGIKA BARU: KEMBALIKAN PRIORITAS KAMERA ---
        // Kembalikan prioritas kamera kapal ke default (nonaktif)
        boatCamera.Priority = 9;
        // Kembalikan prioritas kamera pemain ke default (aktif)
        playerCamera.Priority = 10; 
        // ------------------------------------------

        // Pindahkan pemain ke posisi 'keluar'
        playerArmature.transform.position = currentBoat.exitPosition.position;
        playerArmature.transform.rotation = currentBoat.exitPosition.rotation;

        // Tampilkan kembali pemain
        playerArmature.SetActive(true);

        // Hapus referensi
        currentBoat = null;
        isDrivingBoat = false;
    }
}