using UnityEngine;

public class PlayerInteractNew : MonoBehaviour
{
    [Header("Referensi Interaksi")]
    public float interactionDistance = 3.0f;
    public Camera mainCamera; // Kamera utama Anda (bukan Cinemachine)
    
    // Seret 'MainCamera' (yang punya VehicleManager) ke sini
    public VehicleManager vehicleManager; 

    private LayerMask interactMask;

    void Start()
    {
        // Mengabaikan layer "Player"
        int playerLayer = LayerMask.NameToLayer("Player");
        interactMask = ~(1 << playerLayer);
    }

    void Update()
    {
        // Hanya cek 'E' jika vehicleManager ada
        if (vehicleManager == null) return;
        
        if (Input.GetKeyDown(KeyCode.E))
        {
            TryInteract();
        }
    }

    void TryInteract()
    {
        if (mainCamera == null) return;

        Ray ray = mainCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, interactionDistance, interactMask))
        {
            // Coba cari skrip kapal
            BoatControllerAnimation boat = hit.collider.GetComponentInParent<BoatControllerAnimation>();

            if (boat != null)
            {
                // Beritahu "Otak" (VehicleManager) untuk mencoba masuk
                vehicleManager.AttemptEnterBoat(boat);
            }
        }
    }
}