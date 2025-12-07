using UnityEngine;
using System.Collections.Generic;

public class HealthPowerupSpawner : MonoBehaviour
{
    [Header("Spawner Settings")]
    public GameObject powerupPrefab;          // prefab to spawn
    public int numberOfPowerups = 10;         // how many to spawn
    public float minDistanceBetween = 100f;   // spacing requirement
    public float heightAboveGround = 3f;      // offset above terrain

    [Header("Terrain Settings")]
    public Terrain terrain;                   // assign your terrain in inspector

    private List<Vector3> spawnedPositions = new List<Vector3>();

    void Start()
    {
        SpawnPowerups();
    }

    void SpawnPowerups()
    {
        if (terrain == null)
        {
            Debug.LogError("Terrain not assigned in HealthPowerupSpawner!");
            return;
        }

        TerrainData tData = terrain.terrainData;
        Vector3 terrainPos = terrain.transform.position;

        int attempts = 0;
        int spawnedCount = 0;

        while (spawnedCount < numberOfPowerups && attempts < numberOfPowerups * 20)
        {
            attempts++;

            // Pick random X/Z within terrain bounds
            float randX = Random.Range(0f, tData.size.x);
            float randZ = Random.Range(0f, tData.size.z);

            // World position candidate
            Vector3 candidatePos = new Vector3(
                terrainPos.x + randX,
                0f, // temp Y
                terrainPos.z + randZ
            );

            // Sample terrain height at this world position
            float terrainHeight = terrain.SampleHeight(candidatePos);

            candidatePos.y = terrainPos.y + terrainHeight + heightAboveGround;

            // Check spacing against already spawned positions
            bool tooClose = false;
            foreach (Vector3 pos in spawnedPositions)
            {
                if (Vector3.Distance(candidatePos, pos) < minDistanceBetween)
                {
                    tooClose = true;
                    break;
                }
            }

            if (!tooClose)
            {
                Instantiate(powerupPrefab, candidatePos, Quaternion.identity);
                spawnedPositions.Add(candidatePos);
                spawnedCount++;
            }
        }

        Debug.Log($"Spawned {spawnedCount} powerups across terrain.");
    }
}