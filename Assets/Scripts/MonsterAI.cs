using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI; // UI (Health Bar) ke liye zaroori hai

public class MonsterAI : MonoBehaviour
{
    [Header("=== Target & AI Setup ===")]
    public Transform player;
    private NavMeshAgent agent;
    private Animator animator;

    [Header("=== Monster Text ===")]
    public GameObject monsterNameText; // Monster ke naam wala text object

    [Header("=== Damage ===")]
    public int attackDamage;

    [Header("=== Health System ===")]
    public float maxHealth = 100f;
    private float currentHealth;
    public Slider healthBar;            // Oopar show hone wali Health Bar
    private bool isDead = false;        // Check karne ke liye ke monster zinda hai ya nahi

    [Header("=== Range Settings ===")]
    public float detectionRange = 15f;
    public float attackRange = 2.5f;

    [Header("=== Attack Settings ===")]
    public float attackCooldown = 2f;
    private float lastAttackTime = 0f;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();

        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player").transform;
        }

        agent.stoppingDistance = attackRange;

        // Health ko full set karein game start hone par
        currentHealth = maxHealth;
        if (healthBar != null)
        {
            healthBar.maxValue = maxHealth;
            healthBar.value = currentHealth;
        }
    }

    void Update()
    {
        // Agar monster mar chuka hai ya player nahi hai, toh kuch mat karo
        if (isDead || player == null) return;

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        if (distanceToPlayer <= attackRange)
        {
            AttackPlayer();
        }
        else if (distanceToPlayer <= detectionRange)
        {
            ChasePlayer();
        }
        else
        {
            IdleState();
        }
    }

    // --- DAMAGE LENE KA FUNCTION ---
    public void TakeDamage(float damageAmount)
    {
        if (isDead) return;

        // --- BUG FIX: Health kabhi 0 se neeche nahi jayegi ---
        currentHealth -= damageAmount;
        currentHealth = Mathf.Max(0, currentHealth);

        // Health bar ko update karein
        if (healthBar != null)
        {
            healthBar.value = currentHealth;
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;

        agent.isStopped = true;

        // Sab layers ka weight 0 kar dein taake Base Layer ki Death animation nazar aaye
        for (int i = 1; i < animator.layerCount; i++)
        {
            animator.SetLayerWeight(i, 0f);
        }

        animator.SetTrigger("Die"); // Trigger chalao     

        Collider col = GetComponent<Collider>();
        if (col != null) col.enabled = false;

        if (healthBar != null)
        {
            healthBar.gameObject.SetActive(false);
        }

        if (monsterNameText != null)
        {
            monsterNameText.SetActive(false);
        }

        Destroy(gameObject, 3f);
    }

    void IdleState()
    {
        agent.isStopped = true;
        animator.SetBool("IsWalking", false);
    }

    void ChasePlayer()
    {
        agent.isStopped = false;
        agent.SetDestination(player.position);
        animator.SetBool("IsWalking", true);
    }

    void AttackPlayer()
    {
        agent.isStopped = true;
        animator.SetBool("IsWalking", false);

        // --- BUG FIX: Rotation mein Zero Vector check lagaya ---
        Vector3 direction = (player.position - transform.position).normalized;
        Vector3 lookDir = new Vector3(direction.x, 0, direction.z);

        // Check karein ke direction zero toh nahi (NaN error se bachne ke liye)
        if (lookDir != Vector3.zero)
        {
            Quaternion lookRotation = Quaternion.LookRotation(lookDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 5f);
        }

        // Cooldown check aur Attack (Baqi code wahi rahega)
        if (Time.time >= lastAttackTime + attackCooldown)
        {
            animator.SetTrigger("Attack");
            lastAttackTime = Time.time;

            // --- DIRECT DAMAGE (Bina Animation Event Ke) ---
            // Yahan hum check kar rahe hain ke player ke paas PlayerController script hai ya nahi
            PlayerController playerScript = player.GetComponent<PlayerController>();

            if (playerScript != null)
            {
                playerScript.TakeDamage(20); // Player ko 20 damage do
                Debug.Log("Monster ne Attack kiya aur Direct Damage lag gaya!");
            }
            else
            {
                Debug.LogWarning("Masla: Monster ko PlayerController script nahi mil rahi! Check karein ke Player object par script lagi hai.");
            }
        }
    }

    // --- NAYA FUNCTION: MELEE DAMAGE SENSE (Animation Event ke liye) ---
    public void HitPlayerEvent()
    {
        if (player == null || isDead) return;

        // Check karein ke kya player abhi bhi attack range mein mojud hai
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        if (distanceToPlayer <= attackRange + 0.5f) // 0.5f thoda margin rakha hai
        {
            // Yahan CharacterController ki jagah PlayerController aayega
            PlayerController playerScript = player.GetComponent<PlayerController>();

            if (playerScript != null)
            {
                // 20f ki jagah sirf 20 likhna hai kyunke aapki script mein int use hua hai
                playerScript.TakeDamage(attackDamage);
                Debug.Log("Monster ne Player ko hit kiya! Damage Hua.");
            }
            else
            {
                Debug.LogWarning("Player object par 'PlayerController' naam ka component nahi mila!");
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}