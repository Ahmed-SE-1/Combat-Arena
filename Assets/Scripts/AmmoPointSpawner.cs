using UnityEngine;

public class AmmoPointSpawner : MonoBehaviour
{
    [Header("=== Spawner Settings ===")]
    public GameObject ammoBoxPrefab;    // Yahan Ammo Box ka Prefab aayega
    public Transform[] spawnPoints;     // Yahan wo saare khali points aayenge

    void Start()
    {
        SpawnAmmoBox();
    }

    void SpawnAmmoBox()
    {
        if (spawnPoints.Length == 0) return;

        int randomIndex = Random.Range(0, spawnPoints.Length);
        Transform selectedPoint = spawnPoints[randomIndex];

        // Box ko spawn karein aur ek variable mein save karein
        GameObject newBox = Instantiate(ammoBoxPrefab, selectedPoint.position, selectedPoint.rotation);

        // --- THE ULTIMATE TRUTH TEST ---
        Debug.Log("Yeh script is object se chal rahi hai: " + gameObject.name); // Yeh line add karein
        Debug.Log("1. Point ki asli jagah hai: " + selectedPoint.position);
    }
}