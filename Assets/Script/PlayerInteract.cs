using UnityEngine;
using Unity.Cinemachine; // <-- PENTING: Tambahkan ini di baris atas

public class PlayerInteract : MonoBehaviour
{
    [Header("Referensi Interaksi")]
    public float interactionDistance = 3.0f;
    public Camera mainCamera; // Kamera utama Anda (bukan Cinemachine)

    [Header("Referensi Kamera")]
    public CinemachineCamera freeLookCamera; // Seret CM FreeLook1 Anda ke sini
    public Transform playerCameraTarget; // Seret PlayerCameraRoot Anda ke sini

    // Variabel internal untuk melacak status
    private bool isDrivingBoat = false;
    private BoatControllerAnimation currentBoat;
    private LayerMask interactMask;

    void Start()
    {
        // Mengabaikan layer "Player" agar raycast tidak mengenai diri sendiri
        int playerLayer = LayerMask.NameToLayer("Player");
        interactMask = ~(1 << playerLayer);
    }

    void Update()
    {
        // Cek tombol 'E'
        if (Input.GetKeyDown(KeyCode.E))
        {
            // --- JIKA KITA SEDANG MENGEMUDI ---
            if (isDrivingBoat)
            {
                ExitBoat();
            }
            // --- JIKA KITA TIDAK SEDANG MENGEMUDI ---
            else
            {
                TryEnterBoat();
            }
        }
    }

    void TryEnterBoat()
    {
        if (mainCamera == null) return;

        Ray ray = mainCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, interactionDistance, interactMask))
        {
            BoatControllerAnimation boat = hit.collider.GetComponentInParent<BoatControllerAnimation>();

            if (boat != null && boat.isEngineOn == false)
            {
                // Simpan referensi kapal
                currentBoat = boat;
                isDrivingBoat = true;

                // --- INI KUNCINYA ---
                // Pindahkan target kamera ke kapal
                freeLookCamera.Follow = boat.boatCameraTarget;
                freeLookCamera.LookAt = boat.boatCameraTarget;
                // --------------------

                // Nyalakan mesin kapal
                boat.isEngineOn = true;

                // Sembunyikan pemain
                this.gameObject.SetActive(false);
            }
        }
    }

    void ExitBoat()
    {
        if (currentBoat == false) return;

        // Matikan mesin kapal
        currentBoat.isEngineOn = false;

        // --- INI KUNCINYA ---
        // Kembalikan target kamera ke pemain
        freeLookCamera.Follow = playerCameraTarget;
        freeLookCamera.LookAt = playerCameraTarget;
        // --------------------

        // Pindahkan pemain ke posisi 'keluar'
        this.transform.position = currentBoat.exitPosition.position;
        this.transform.rotation = currentBoat.exitPosition.rotation;

        // Tampilkan kembali pemain
        this.gameObject.SetActive(true);

        // Hapus referensi
        currentBoat = null;
        isDrivingBoat = false;
    }
}