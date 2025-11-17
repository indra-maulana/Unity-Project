using UnityEngine;
using UnityEngine.UI; // Penting untuk Slider (Health Bar)
using TMPro; // Penting untuk TextMeshPro
using UnityEngine.InputSystem;

public class PlayerStatsManager : MonoBehaviour
{
    // --- Singleton Pattern ---
    public static PlayerStatsManager instance;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    // -------------------------

    [Header("Statistik Utama")]
    public int currentPoints = 0;
    public int currentHealth = 100;
    public int maxHealth = 100;
    public int playerDamage = 10;
    public float playerRegeneration = 1.0f;

    [Header("Biaya Upgrade")]
    public int upgradeHealthCost = 50;
    public int upgradeDamageCost = 75;

    [Header("Referensi UI (Drag di Inspector)")]
    // 1. UI Gameplay
    public Slider healthBar;
    public TextMeshProUGUI pointsText;

    [Header("Referensi Kontrol Pemain")]
    [Tooltip("Seret skrip yang mengontrol rotasi kamera dengan mouse ke sini")]
    public PlayerInput playerInputComponent;

    // 2. UI Menu Upgrade
    public GameObject upgradeMenuPanel; // Panel yang menampung menu
    public TextMeshProUGUI menuPointsText; // Teks poin di dalam menu
    public TextMeshProUGUI menuHealthText; // Teks stat health
    public TextMeshProUGUI menuDamageText; // Teks stat damage

    // (Tambahkan referensi teks lain jika perlu)

    void Start()
    {
        // Pastikan menu tersembunyi saat mulai
        upgradeMenuPanel.SetActive(false);
        // Set nilai awal UI
        UpdateHealthBar();
        UpdatePointsText();
    }

    void Update()
    {
        // Buka/Tutup Menu Upgrade dengan tombol 'Tab'
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            ToggleUpgradeMenu();
        }
    }

    // --- FUNGSI UTAMA ---

    public void AddPoints(int pointsToAdd)
    {
        currentPoints += pointsToAdd;
        UpdatePointsText();
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        if (currentHealth < 0) currentHealth = 0;
        UpdateHealthBar();

        // (Tambahkan logika 'Game Over' di sini jika currentHealth == 0)
    }

    public void Heal(int amount)
    {
        currentHealth += amount;
        if (currentHealth > maxHealth) currentHealth = maxHealth;
        UpdateHealthBar();
    }

    // --- FUNGSI UPGRADE ---

    public void AttemptUpgradeHealth()
    {
        if (currentPoints >= upgradeHealthCost)
        {
            currentPoints -= upgradeHealthCost;
            maxHealth += 20; // Tambah max health
            currentHealth = maxHealth; // Langsung sembuhkan

            // (Opsional: buat biaya lebih mahal)
            // upgradeHealthCost += 25; 

            UpdateAllUI();
        }
        else
        {
            Debug.Log("Poin tidak cukup!");
        }
    }

    public void AttemptUpgradeDamage()
    {
        if (currentPoints >= upgradeDamageCost)
        {
            currentPoints -= upgradeDamageCost;
            playerDamage += 5;

            UpdateAllUI();
        }
        else
        {
            Debug.Log("Poin tidak cukup!");
        }
    }

    // --- FUNGSI KONTROL UI ---

public void ToggleUpgradeMenu()
    {
        bool isNowOpen = !upgradeMenuPanel.activeInHierarchy;
        upgradeMenuPanel.SetActive(isNowOpen);

        if (isNowOpen)
        {
            // Buka Menu
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
            
            // MATIKAN seluruh input pemain (gerakan DAN mouse)
            if (playerInputComponent != null)
            {
                playerInputComponent.enabled = false;
            }
            
            UpdateStatDisplayTexts();
        }
        else
        {
            // Tutup Menu
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;

            // NYALAKAN kembali input pemain
            if (playerInputComponent != null)
            {
                playerInputComponent.enabled = true;
            }
        }
    }

    // Memperbarui teks di dalam menu upgrade
    void UpdateStatDisplayTexts()
    {
        menuPointsText.text = "Poin: " + currentPoints;
        menuHealthText.text = "Health: " + maxHealth;
        menuDamageText.text = "Damage: " + playerDamage;
        // (Update teks stat lain di sini)
    }

    // Memperbarui UI Poin di layar game
    void UpdatePointsText()
    {
        pointsText.text = "Poin: " + currentPoints;
    }

    // Memperbarui Health Bar
    void UpdateHealthBar()
    {
        healthBar.maxValue = maxHealth;
        healthBar.value = currentHealth;
    }

    // Fungsi gabungan untuk memperbarui semuanya
    void UpdateAllUI()
    {
        UpdatePointsText();
        UpdateHealthBar();
        UpdateStatDisplayTexts();
    }
}