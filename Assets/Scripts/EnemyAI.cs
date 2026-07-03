using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    [Header("=== Detection & Navigation ===")]
    public NavMeshAgent agent;
    public Transform player;
    public float detectionRange = 20f;
    public float stoppingDistance = 3f;
    public float shootingRange = 15f;

    [Header("=== Combat Setup ===")]
    public Animator animator;
    public int damageToPlayer = 10;
    public float fireRate = 2f;
    private float nextFireTime = 0f;

    [Header("=== Audio ===")]
    public AudioSource audioSource;
    public AudioClip shootSound;

    private bool isPlayerDetected = false;

    void Start()
    {
        if (player == null) player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        if (player == null) return;

        float distance = Vector3.Distance(player.position, transform.position);

        // --- DETECTION LOGIC ---
        if (distance <= detectionRange)
        {
            isPlayerDetected = true;
        }
        else
        {
            isPlayerDetected = false;
        }

        // --- ACTION LOGIC ---
        if (isPlayerDetected)
        {
            HandleCombatAndMovement(distance);
        }
        else
        {
            agent.isStopped = true;
            animator.SetBool("IsWalking", false);
        }
    }

    void HandleCombatAndMovement(float distance)
    {
        bool canSeePlayer = CanSeePlayer(); // Check karo kya player nazar aa raha hai?

        // Agar player range mein hai AUR deewar ke peeche nahi hai
        if (distance <= shootingRange && canSeePlayer)
        {
            // Player saamne hai, ruk jao aur fire karo
            agent.isStopped = true;
            animator.SetBool("IsWalking", false);
            FacePlayer();

            if (Time.time >= nextFireTime)
            {
                nextFireTime = Time.time + fireRate;
                ShootPlayer();
            }
        }
        else
        {
            // Agar player door hai, YA range mein hone ke bawajood deewar ke pichay hai (toh uski taraf chalo)
            if (distance > stoppingDistance)
            {
                agent.isStopped = false;
                agent.SetDestination(player.position);
                animator.SetBool("IsWalking", true);
            }
            else
            {
                agent.isStopped = true;
                animator.SetBool("IsWalking", false);
                FacePlayer();
            }
        }
    }

    // --- NAYA FUNCTION: AUTO-AIM LASER ---
    bool CanSeePlayer()
    {
        // Player ka collider dhoondein taake uska exact center pata chal sake
        Collider playerCol = player.GetComponentInChildren<Collider>();
        if (playerCol == null)
        {
            Debug.Log("ERROR: Player par koi Collider nahi laga hua!");
            return false;
        }

        // Origin: Dushman ki chest (agar enemy ka size ajeeb hai toh isay 1.0f kar lein)
        Vector3 origin = transform.position + (Vector3.up * 1.0f);

        // Target: Player ke Collider ka bilkul darmiyan (No guesswork!)
        Vector3 target = playerCol.bounds.center;

        Vector3 direction = (target - origin).normalized;

        // Laser ko shoot karein
        RaycastHit[] hits = Physics.RaycastAll(origin, direction, shootingRange);
        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

        foreach (RaycastHit hit in hits)
        {
            if (hit.transform.root == this.transform.root) continue;
            if (hit.collider.isTrigger) continue;

            Debug.Log("Enemy Laser Hit: " + hit.collider.gameObject.name);

            if (hit.collider.CompareTag("Player") || hit.transform.root.CompareTag("Player"))
            {
                Debug.DrawLine(origin, hit.point, Color.green);
                return true;
            }
            else
            {
                Debug.DrawLine(origin, hit.point, Color.red);
                return false;
            }
        }

        return false;
    }

    void FacePlayer()
    {
        Vector3 direction = (player.position - transform.position).normalized;
        Quaternion lookRot = Quaternion.LookRotation(new Vector3(direction.x, 0, direction.z));
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRot, Time.deltaTime * 5f);
    }

    void ShootPlayer()
    {
        if (animator != null) animator.SetTrigger("Shoot");
        if (audioSource != null && shootSound != null) audioSource.PlayOneShot(shootSound);

        PlayerController pController = player.GetComponent<PlayerController>();
        if (pController != null)
        {
            pController.TakeDamage(damageToPlayer);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, shootingRange);
    }
}