using UnityEngine;
using UnityEngine.UI; // UI ke liye zaroori

public class EnemyHealth : MonoBehaviour
{
    public int health = 100;
    public Slider healthBar; // Enemy ke sar wala UI Slider
    public Animator animator;
    private bool isDead = false;

    public void TakeDamage(int amount)
    {
        if (isDead) return;

        health -= amount;
        Debug.Log("Enemy Health: " + health);

        // UI Bar update karo
        if (healthBar != null) healthBar.value = health;

        if (health <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        isDead = true;
        if (animator != null) animator.SetTrigger("Die");

        // Collider aur AI band kar dein taake wo hil/shoot na sake
        GetComponent<Collider>().enabled = false;
        GetComponent<EnemyAI>().enabled = false; // AI roko
        this.enabled = false;

        Destroy(gameObject, 5f); // 5 second baad body gayab
    }
}