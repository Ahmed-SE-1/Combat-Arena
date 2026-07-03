using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// COMBAT ARENA - FACTORY SCENE BUILDER
/// ===================================
/// FEATURES:
/// - Modular Factory Generation
/// - Generate Button
/// - Auto Clear Old Scene
/// - Proper Wall Alignment
/// - Fixed Pillars
/// - Modular Tile System
/// </summary>

public class FactorySceneBuilder : MonoBehaviour
{
    // ======================================================
    // FACTORY SETTINGS
    // ======================================================

    [Header("=== FACTORY SIZE ===")]

    public float factoryLength = 80f;
    public float factoryWidth = 25f;
    public float factoryHeight = 10f;

    [Header("=== TILE SETTINGS ===")]

    public float tileSize = 5f;

    // ======================================================
    // PREFABS
    // ======================================================

    [Header("=== MODULAR PREFABS ===")]

    public GameObject floorPrefab;
    public GameObject wallPrefab;
    public GameObject ceilingPrefab;
    public GameObject columnPrefab;

    [Header("=== CRANE ===")]

    public GameObject cranePrefab;

    [Header("=== COVER OBJECTS ===")]

    public GameObject greenBoxPrefab;

    [Header("=== BARRELS ===")]

    public GameObject barrelBluePrefab;
    public GameObject barrelRedPrefab;
    public GameObject barrelYellowPrefab;

    [Header("=== PROPS ===")]

    public GameObject electricBoxGreenPrefab;
    public GameObject electricBoxGrayPrefab;

    public GameObject fireExtinguisherPrefab;
    public GameObject cableReelPrefab;
    public GameObject ventFanPrefab;

    public GameObject debrisPrefab;

    // ======================================================
    // LIGHTING
    // ======================================================

    [Header("=== LIGHTING ===")]

    public Light directionalLight;

    public Color ambientColor =
        new Color(0.15f, 0.15f, 0.2f);

    // ======================================================
    // ROOTS
    // ======================================================

    private GameObject factoryRoot;
    private GameObject coverRoot;
    private GameObject propsRoot;
    private GameObject spawnRoot;

    // ======================================================
    // START
    // ======================================================

    void Start()
    {
      
    }

    // ======================================================
    // GENERATE FACTORY
    // ======================================================

    [ContextMenu("GENERATE FACTORY")]
    public void GenerateFactory()
    {
        ClearOldFactory();

        BuildFactory();

        Debug.Log("=== FACTORY GENERATED SUCCESSFULLY ===");
    }

    // ======================================================
    // CLEAR OLD FACTORY
    // ======================================================

    void ClearOldFactory()
    {
        GameObject oldFactory =
            GameObject.Find("=== FACTORY ROOT ===");

        GameObject oldCover =
            GameObject.Find("=== COVER OBJECTS ===");

        GameObject oldProps =
            GameObject.Find("=== PROPS ===");

        GameObject oldSpawn =
            GameObject.Find("=== SPAWN POINTS ===");

        if (oldFactory != null)
            DestroyImmediate(oldFactory);

        if (oldCover != null)
            DestroyImmediate(oldCover);

        if (oldProps != null)
            DestroyImmediate(oldProps);

        if (oldSpawn != null)
            DestroyImmediate(oldSpawn);
    }

    // ======================================================
    // MAIN BUILD
    // ======================================================

    void BuildFactory()
    {
        factoryRoot =
            new GameObject("=== FACTORY ROOT ===");

        coverRoot =
            new GameObject("=== COVER OBJECTS ===");

        propsRoot =
            new GameObject("=== PROPS ===");

        spawnRoot =
            new GameObject("=== SPAWN POINTS ===");

        SetupLighting();

        BuildFloor();
        BuildWalls();
        BuildCeiling();

        PlaceColumns();

        PlaceCrane();

        PlaceCoverObjects();

        PlaceProps();

        PlaceDebris();

        CreateSpawnPoints();

        SetupSkybox();
    }

    // ======================================================
    // LIGHTING
    // ======================================================

    void SetupLighting()
    {
        RenderSettings.ambientMode =
            UnityEngine.Rendering.AmbientMode.Flat;

        RenderSettings.ambientLight =
            ambientColor;

        if (directionalLight == null)
        {
            GameObject dl =
                new GameObject("Directional Light");

            directionalLight =
                dl.AddComponent<Light>();

            directionalLight.type =
                LightType.Directional;
        }

        directionalLight.intensity = 0.4f;

        directionalLight.color =
            new Color(0.6f, 0.6f, 0.75f);

        directionalLight.transform.rotation =
            Quaternion.Euler(45f, -30f, 0f);
    }

    // ======================================================
    // FLOOR
    // ======================================================

    void BuildFloor()
    {
        int floorX =
            Mathf.RoundToInt(factoryWidth / tileSize);

        int floorZ =
            Mathf.RoundToInt(factoryLength / tileSize);

        for (int x = 0; x < floorX; x++)
        {
            for (int z = 0; z < floorZ; z++)
            {
                Vector3 pos =
                    new Vector3(
                        -factoryWidth / 2f +
                        x * tileSize +
                        tileSize / 2f,

                        0f,

                        -factoryLength / 2f +
                        z * tileSize +
                        tileSize / 2f
                    );

                CreateFactoryPiece(
                    floorPrefab,
                    pos,
                    Quaternion.identity,
                    "FloorTile"
                );
            }
        }
    }

    // ======================================================
    // WALLS
    // ======================================================

    void BuildWalls()
    {
        int wallSegments =
            Mathf.RoundToInt(factoryLength / tileSize);

        // =========================
        // LEFT + RIGHT WALLS
        // =========================

        for (int i = 0; i < wallSegments; i++)
        {
            float zPos =
                -factoryLength / 2f +
                i * tileSize +
                tileSize / 2f;

            // LEFT WALL

            CreateFactoryPiece(
                wallPrefab,

                new Vector3(
                    -factoryWidth / 2f,
                    0f,
                    zPos
                ),

                Quaternion.Euler(0f, 90f, 0f),

                "Wall_Left"
            );

            // RIGHT WALL

            CreateFactoryPiece(
                wallPrefab,

                new Vector3(
                    factoryWidth / 2f,
                    0f,
                    zPos
                ),

                Quaternion.Euler(0f, -90f, 0f),

                "Wall_Right"
            );
        }

        // =========================
        // BACK WALL
        // =========================

        int backSegments =
            Mathf.RoundToInt(factoryWidth / tileSize);

        for (int i = 0; i < backSegments; i++)
        {
            float xPos =
                -factoryWidth / 2f +
                i * tileSize +
                tileSize / 2f;

            CreateFactoryPiece(
                wallPrefab,

                new Vector3(
                    xPos,
                    0f,
                    -factoryLength / 2f
                ),

                Quaternion.identity,

                "Wall_Back"
            );
        }
    }

    // ======================================================
    // CEILING
    // ======================================================

    void BuildCeiling()
    {
        int ceilingX =
            Mathf.RoundToInt(factoryWidth / tileSize);

        int ceilingZ =
            Mathf.RoundToInt(factoryLength / tileSize);

        for (int x = 0; x < ceilingX; x++)
        {
            for (int z = 0; z < ceilingZ; z++)
            {
                Vector3 pos =
                    new Vector3(
                        -factoryWidth / 2f +
                        x * tileSize +
                        tileSize / 2f,

                        factoryHeight,

                        -factoryLength / 2f +
                        z * tileSize +
                        tileSize / 2f
                    );

                CreateFactoryPiece(
                    ceilingPrefab,
                    pos,
                    Quaternion.identity,
                    "CeilingTile"
                );
            }
        }
    }

    // ======================================================
    // CREATE FACTORY PIECE
    // ======================================================

    void CreateFactoryPiece(
        GameObject prefab,
        Vector3 pos,
        Quaternion rot,
        string objName)
    {
        if (prefab == null)
        {
            Debug.LogWarning(objName + " Prefab Missing!");
            return;
        }

        GameObject obj =
            Instantiate(prefab, pos, rot);

        obj.name = objName;

        obj.transform.parent =
            factoryRoot.transform;
    }

    // ======================================================
    // COLUMNS
    // ======================================================

    void PlaceColumns()
    {
        int columnCount = 5;

        float spacing =
            factoryLength / (columnCount + 1);

        // FIXED OFFSET
        float offsetX =
            factoryWidth / 2f - 4f;

        for (int i = 0; i < columnCount; i++)
        {
            float zPos =
                -factoryLength / 2f +
                spacing * (i + 1);

            CreateColumn(
                "Column_L_" + i,

                new Vector3(
                    -offsetX,
                    0f,
                    zPos
                )
            );

            CreateColumn(
                "Column_R_" + i,

                new Vector3(
                    offsetX,
                    0f,
                    zPos
                )
            );
        }
    }

    void CreateColumn(
        string name,
        Vector3 pos)
    {
        if (columnPrefab == null)
            return;

        GameObject col =
            Instantiate(
                columnPrefab,
                pos,
                Quaternion.identity
            );

        col.name = name;

        col.transform.parent =
            factoryRoot.transform;
    }

    // ======================================================
    // CRANE
    // ======================================================

    void PlaceCrane()
    {
        if (cranePrefab == null)
            return;

        Vector3 pos =
            new Vector3(
                0f,
                0f,
                factoryLength / 4f
            );

        GameObject crane =
            Instantiate(
                cranePrefab,
                pos,
                Quaternion.identity
            );

        crane.name = "FactoryCrane";

        crane.transform.parent =
            factoryRoot.transform;
    }

    // ======================================================
    // COVER OBJECTS
    // ======================================================

    void PlaceCoverObjects()
    {
        PlaceCoverBox(
            new Vector3(-4f, 0f, 5f),
            0f
        );

        PlaceCoverBox(
            new Vector3(5f, 0f, 10f),
            45f
        );

        PlaceCoverBox(
            new Vector3(-6f, 0f, 20f),
            90f
        );

        PlaceBarrel(
            barrelBluePrefab,
            new Vector3(-7f, 0f, 8f)
        );

        PlaceBarrel(
            barrelRedPrefab,
            new Vector3(-5.5f, 0f, 8f)
        );

        PlaceBarrel(
            barrelYellowPrefab,
            new Vector3(-6.5f, 0f, 10f)
        );
    }

    void PlaceCoverBox(
        Vector3 pos,
        float rotY)
    {
        if (greenBoxPrefab == null)
            return;

        GameObject box =
            Instantiate(
                greenBoxPrefab,
                pos,
                Quaternion.Euler(0f, rotY, 0f)
            );

        box.name = "CoverBox";

        box.transform.parent =
            coverRoot.transform;
    }

    void PlaceBarrel(
        GameObject prefab,
        Vector3 pos)
    {
        if (prefab == null)
            return;

        GameObject barrel =
            Instantiate(
                prefab,
                pos,
                Quaternion.Euler(
                    0f,
                    Random.Range(0f, 360f),
                    0f
                )
            );

        barrel.name = "Barrel";

        barrel.transform.parent =
            coverRoot.transform;
    }

    // ======================================================
    // PROPS
    // ======================================================

    void PlaceProps()
    {
        float wallRight =
            factoryWidth / 2f - 0.5f;

        float wallLeft =
            -factoryWidth / 2f + 0.5f;

        // =====================================
        // VENT FAN
        // =====================================

        if (ventFanPrefab != null)
        {
            GameObject fan =
                Instantiate(
                    ventFanPrefab,

                    new Vector3(
                        wallRight,
                        3f,
                        2f
                    ),

                    Quaternion.Euler(0f, -90f, 0f)
                );

            fan.transform.parent =
                propsRoot.transform;
        }

        // =====================================
        // FIRE EXTINGUISHERS
        // =====================================

        PlaceFireExtinguisher(
            new Vector3(
                wallLeft,
                1f,
                0f
            )
        );

        PlaceFireExtinguisher(
            new Vector3(
                wallLeft,
                1f,
                20f
            )
        );
    }

    void PlaceFireExtinguisher(
        Vector3 pos)
    {
        if (fireExtinguisherPrefab == null)
            return;

        GameObject obj =
            Instantiate(
                fireExtinguisherPrefab,
                pos,
                Quaternion.identity
            );

        obj.name =
            "FireExtinguisher";

        obj.transform.parent =
            propsRoot.transform;
    }

    // ======================================================
    // DEBRIS
    // ======================================================

    void PlaceDebris()
    {
        if (debrisPrefab == null)
            return;

        Vector3[] positions =
        {
            new Vector3(-3f,0f,-5f),
            new Vector3(2f,0f,-8f),
            new Vector3(5f,0f,12f),
            new Vector3(-2f,0f,22f),
        };

        foreach (Vector3 pos in positions)
        {
            GameObject d =
                Instantiate(
                    debrisPrefab,
                    pos,
                    Quaternion.identity
                );

            d.transform.parent =
                propsRoot.transform;

            d.transform.localScale =
                Vector3.one *
                Random.Range(0.5f, 2f);
        }
    }

    // ======================================================
    // SPAWN POINTS
    // ======================================================

    void CreateSpawnPoints()
    {
        Vector3[] positions =
        {
            new Vector3(-8f,1f,30f),
            new Vector3(8f,1f,28f),
            new Vector3(-7f,1f,10f),
            new Vector3(7f,1f,12f),
            new Vector3(-6f,1f,-25f),
            new Vector3(6f,1f,-23f),
        };

        for (int i = 0; i < positions.Length; i++)
        {
            GameObject sp =
                new GameObject(
                    "SpawnPoint_" + (i + 1));

            sp.transform.position =
                positions[i];

            sp.transform.parent =
                spawnRoot.transform;

#if UNITY_EDITOR
            sp.AddComponent<SpawnPointGizmo>();
#endif
        }

        GameObject playerSpawn =
            new GameObject("PlayerSpawn");

        playerSpawn.transform.position =
            new Vector3(0f, 1f, -35f);

        playerSpawn.transform.parent =
            spawnRoot.transform;
    }

    // ======================================================
    // SKYBOX
    // ======================================================

    void SetupSkybox()
    {
        RenderSettings.fog = true;

        RenderSettings.fogColor =
            new Color(0.3f, 0.3f, 0.35f);

        RenderSettings.fogMode =
            FogMode.Exponential;

        RenderSettings.fogDensity =
            0.01f;
    }

    // ======================================================
    // GIZMOS
    // ======================================================

    void OnDrawGizmos()
    {
        Gizmos.color =
            new Color(1f, 1f, 0f, 0.3f);

        Gizmos.DrawWireCube(
            Vector3.zero,

            new Vector3(
                factoryWidth,
                factoryHeight,
                factoryLength
            )
        );
    }
}

#if UNITY_EDITOR
public class SpawnPointGizmo : MonoBehaviour
{
    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;

        Gizmos.DrawSphere(
            transform.position,
            0.5f
        );

        Gizmos.color = Color.yellow;

        Gizmos.DrawWireSphere(
            transform.position,
            1f
        );

        Handles.Label(
            transform.position +
            Vector3.up * 1.5f,

            gameObject.name
        );
    }
}
#endif