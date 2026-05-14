using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectSpawner : MonoBehaviour
{
    [Header("Pengaturan Spawn")]
    public GameObject prefabToSpawn; // Masukkan Prefab Sapi di sini
    public float spawnInterval = 3f; // Muncul setiap 3 detik
    public Transform[] spawnPoints;  // Lokasi tempat muncul (bisa lebih dari satu)

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnObject();
            timer = 0;
        }
    }

    void SpawnObject()
    {
        // Memilih lokasi spawn secara acak dari daftar spawnPoints
        int randomIndex = Random.Range(0, spawnPoints.Length);
        Transform selectedPoint = spawnPoints[randomIndex];

        // Memunculkan objek di lokasi yang dipilih
        Instantiate(prefabToSpawn, selectedPoint.position, Quaternion.identity);
    }
}
