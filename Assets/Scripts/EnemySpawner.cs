using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("=== Spawner Settings ===")]
    public GameObject enemyPrefab;    // Jo neela box (Prefab) humne banaya tha
    public int numberOfEnemies = 4;   // Kitne enemies chahiye?

    [Header("=== Spawn Locations ===")]
    public Transform[] spawnPoints;   // Wo jaghein jahan enemy paida honge

    void Start()
    {
        SpawnEnemies();
    }

    void SpawnEnemies()
    {
        // Agar spawn points nahi hain, to error se bachne ke liye check
        if (spawnPoints.Length == 0)
        {
            Debug.LogError("Spawn Points assign nahi kiye!");
            return;
        }

        for (int i = 0; i < numberOfEnemies; i++)
        {
            // Kisi bhi random spawn point ko select karein
            int randomIndex = Random.Range(0, spawnPoints.Length);
            Transform randomPoint = spawnPoints[randomIndex];

            // Enemy ko us point par paida (Instantiate) karein
            Instantiate(enemyPrefab, randomPoint.position, randomPoint.rotation);
        }
    }
}