using UnityEngine;
using UnityEngine.AI;

public class EnemyGroupSpawner : MonoBehaviour
{
    [Header("Spawner Settings")]
    public GameObject enemyPrefab;

    [Header("Group Settings")]
    public int enemiesPerGroup = 3;
    public Transform[] spawnLocations;
    public float[] detectionLevels = { 5f, 10f, 15f, 20f, 25f };

    void Start()
    {
        SpawnGroups();
    }

    void SpawnGroups()
    {
        for (int i = 0; i < spawnLocations.Length; i++)
        {
            float levelRadius = detectionLevels[Random.Range(0, detectionLevels.Length)];

            for (int j = 0; j < enemiesPerGroup; j++)
            {
                Vector3 offset = new Vector3(Random.Range(-2f, 2f), 0, Random.Range(-2f, 2f));
                Vector3 rawPos = spawnLocations[i].position + offset;

                // Snap to nearest NavMesh position
                NavMeshHit hit;
                if (NavMesh.SamplePosition(rawPos, out hit, 5f, NavMesh.AllAreas))
                {
                    GameObject enemy = Instantiate(enemyPrefab, hit.position, Quaternion.identity);
                    Debug.Log($"Enemy spawned at {hit.position}");
                    EnemyController controller = enemy.GetComponent<EnemyController>();
                    controller.detectionRadius = levelRadius;
                }
                else
                {
                    Debug.LogWarning($"No valid NavMesh found near {rawPos}");
                }
            }
        }
    }
}