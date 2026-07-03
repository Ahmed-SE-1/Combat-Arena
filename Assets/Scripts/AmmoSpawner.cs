using UnityEngine;

public class AmmoSpawnerScript : MonoBehaviour
{
    public GameObject ammoBoxPrefab;

    [Header("=== Spawn Area Settings ===")]
    public Vector3 center;
    public Vector3 size;

    void Start()
    {
        SpawnTrulyRandomAmmo();
    }

    public void SpawnTrulyRandomAmmo()
    {
        // 1. Random position calculate karein
        Vector3 randomPos = center + new Vector3(
            Random.Range(-size.x / 2, size.x / 2),
            10f, // Thoda ooper se start karein taake niche Raycast kar saken
            Random.Range(-size.z / 2, size.z / 2)
        );

        // 2. Raycast se Zameen dhoondein (taake box hawa mein na rahe)
        RaycastHit hit;
        if (Physics.Raycast(randomPos, Vector3.down, out hit, 20f))
        {
            // Agar zameen mil jaye to wahan spawn karein
            Instantiate(ammoBoxPrefab, hit.point + new Vector3(0, 0.5f, 0), Quaternion.identity);
        }
        else
        {
            // Agar Raycast kuch hit na kare, to safe side par simple randomPos par spawn kar dein
            Instantiate(ammoBoxPrefab, new Vector3(randomPos.x, 0.5f, randomPos.z), Quaternion.identity);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0, 1, 0, 0.3f);
        Gizmos.DrawCube(center, size);
    }
}