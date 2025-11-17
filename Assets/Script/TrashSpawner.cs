using System.Collections;
using UnityEngine;

public class TrashSpawner : MonoBehaviour
{
    [Header("Referensi")]
    public GameObject trashPrefab; // Seret TrashPrefab Anda ke sini
    public Transform boatTransform; // Seret Physics_Boat Anda ke sini

    [Header("Pengaturan Spawner")]
    public float spawnInterval = 3.0f; // Waktu antar spawn (detik)
    public float waterLevel = 0.0f; // Ketinggian Y air
    public float spawnRadius = 50.0f; // Jarak maksimum spawn
    public float minSpawnRadius = 10.0f; // Jarak minimum (agar tidak spawn di kapal)

    void Start()
    {
        // Memulai loop spawner
        StartCoroutine(SpawnTrashLoop());
    }

    IEnumerator SpawnTrashLoop()
    {
        // Loop tak terbatas
        while (true)
        {
            // 1. Tunggu sesuai interval
            yield return new WaitForSeconds(spawnInterval);

            // 2. Tentukan posisi spawn
            
            // Dapatkan lingkaran acak di sumbu X dan Z
            Vector2 randomCircle = Random.insideUnitCircle.normalized * Random.Range(minSpawnRadius, spawnRadius);
            
            // Terapkan posisi relatif terhadap kapal
            Vector3 spawnPosition = new Vector3(randomCircle.x, 0, randomCircle.y) + boatTransform.position;
            
            // Paksa ketinggian Y agar pas di permukaan air
            spawnPosition.y = waterLevel;

            // 3. Munculkan sampah
            Instantiate(trashPrefab, spawnPosition, Quaternion.identity);
        }
    }
}