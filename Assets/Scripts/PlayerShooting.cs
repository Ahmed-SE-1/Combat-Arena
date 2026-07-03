using UnityEngine;
using UnityEngine.UI;

public class PlayerShooting : MonoBehaviour
{
    [Header("=== Shooting Stats ===")]
    public int damage = 20;
    public float range = 100f;
    public float fireRate = 0.5f;
    private float nextTimeToFire = 0f;

    [Header("=== Ammo System ===")]
    public int currentAmmo = 10;
    public int maxAmmo = 10;
    public Text ammoText;
    public GameObject reloadButton;

    [Header("=== Setup ===")]
    public Camera mainCamera;
    public Animator animator;
    public LayerMask ignoreLayer;

    [Header("=== Audio ===")]
    public AudioSource audioSource;
    public AudioClip shootingSound;
    public AudioClip reloadSound;

    void Start()
    {
        UpdateAmmoUI();
        if (reloadButton != null) reloadButton.SetActive(false);
    }

    public void Shoot()
    {
        if (currentAmmo <= 0)
        {
            Debug.Log("Out of Ammo!");
            return;
        }

        if (Time.time >= nextTimeToFire)
        {
            nextTimeToFire = Time.time + fireRate;
            currentAmmo--;
            UpdateAmmoUI();

            if (audioSource != null && shootingSound != null)
                audioSource.PlayOneShot(shootingSound);

            if (animator != null) animator.SetTrigger("Shoot");

            if (mainCamera == null) mainCamera = Camera.main;

            Ray ray = mainCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, range, ~ignoreLayer))
            {
                // 1. Purane Enemy ko damage dene ke liye
                EnemyHealth enemy = hit.transform.GetComponent<EnemyHealth>();
                if (enemy == null) enemy = hit.transform.GetComponentInParent<EnemyHealth>();
                if (enemy != null) enemy.TakeDamage(damage);

                // 2. NAYA MONSTER: MonsterAI ko damage dene ke liye
                MonsterAI monster = hit.transform.GetComponent<MonsterAI>();
                if (monster == null) monster = hit.transform.GetComponentInParent<MonsterAI>();

                if (monster != null)
                {
                    monster.TakeDamage(damage);
                    Debug.Log("Monster ko goli lagi!");
                }
            }
        }
    }

    public void UpdateAmmoUI()
    {
        if (ammoText != null)
            ammoText.text = "Ammo: " + currentAmmo + " / " + maxAmmo;
    }

    public void Reload()
    {
        if (animator != null) animator.SetTrigger("Reload");
        if (audioSource != null && reloadSound != null) audioSource.PlayOneShot(reloadSound);

        currentAmmo = maxAmmo;
        UpdateAmmoUI();

        if (reloadButton != null) reloadButton.SetActive(false);
    }
}