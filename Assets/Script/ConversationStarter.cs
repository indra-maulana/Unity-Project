using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DialogueEditor;
// Tambahkan ini jika Anda menggunakan Input System baru
// using UnityEngine.InputSystem; 

public class ConversationStarter : MonoBehaviour
{
    [Header("Conversation")]
    [SerializeField] private NPCConversation myConversation;

    [Header("Player References")]
    // Seret (drag) komponen skrip input player Anda ke sini
    // (misalnya skrip 'PlayerMovement' atau 'PlayerInput')
    [SerializeField] private MonoBehaviour playerInputComponent;
    
    // Variabel privat untuk melacak status
    private bool isPlayerInArea = false;
    private Collider playerCollider = null;

    // --- PENTING: Berlangganan Event ---
    private void OnEnable()
    {
        // Beri tahu ConversationManager, "Hei, saat percakapan selesai,
        // panggil fungsiku yang bernama HandleConversationEnd"
        ConversationManager.OnConversationEnded += HandleConversationEnd;
    }

    private void OnDisable()
    {
        // Saat script ini nonaktif/hancur, berhenti berlangganan
        // untuk menghindari error
        ConversationManager.OnConversationEnded -= HandleConversationEnd;
    }

    // --- Deteksi Area ---
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInArea = true;
            playerCollider = other; // Simpan referensi collider player
            Debug.Log("Player MEMASUKI area trigger.");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInArea = false;
            playerCollider = null; // Hapus referensi
            Debug.Log("Player KELUAR dari area trigger.");
        }
    }

    // --- Cek Input di Update ---
    private void Update()
    {
        // Cek hanya jika player ada di dalam area
        if (isPlayerInArea && Input.GetKeyDown(KeyCode.F))
        {
            Debug.Log("Tombol 'F' terdeteksi, memulai percakapan...");
            
            // 1. Panggil fungsi untuk mengunci player
            LockPlayerInput();

            // 2. Mulai percakapan
            ConversationManager.Instance.StartConversation(myConversation);
        }
    }

    // --- Fungsi Buka Menu (dari kode Anda) ---
    private void LockPlayerInput()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        
        // Coba gunakan komponen yang sudah di-set di Inspector
        if (playerInputComponent != null)
        {
            playerInputComponent.enabled = false;
        }
        // Jika di Inspector kosong, coba cari otomatis di player
        else if (playerCollider != null)
        {
            // GANTI 'PlayerInput' DENGAN NAMA SKRIP INPUT ANDA
            var inputScript = playerCollider.GetComponent<ConversationStarter>(); 
            if (inputScript != null)
            {
                inputScript.enabled = false;
                playerInputComponent = inputScript; // Simpan referensinya
            }
            else
            {
                Debug.LogWarning("Tidak menemukan komponen 'PlayerInput' di player!");
            }
        }
    }

    // --- PENTING: Fungsi Tutup Menu (dipanggil oleh event) ---
    private void HandleConversationEnd()
    {
        Debug.Log("Percakapan selesai, mengembalikan input player.");

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        // Nyalakan kembali input player HANYA jika kita yang mematikannya
        if (playerInputComponent != null)
        {
            playerInputComponent.enabled = true;
        }
    }
}