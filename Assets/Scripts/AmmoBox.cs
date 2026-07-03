using UnityEngine;

public class AmmoBox : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // PlayerShooting script dhoondein (chahe parent mein ho ya child mein)
            PlayerShooting shooter = other.GetComponentInChildren<PlayerShooting>();

            if (shooter != null)
            {
                shooter.reloadButton.SetActive(true);

                // Box ko foran destroy karne ke bajaye hum isay 
                // Reload button ke function mein destroy karwa sakte hain.
                // Lekin agar aap chahte hain ke paas jate hi ammo mil jaye aur box gayab ho jaye:

                // shooter.Reload(); // Direct reload karwana ho to
                // Destroy(gameObject);
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerShooting shooter = other.GetComponentInChildren<PlayerShooting>();
            if (shooter != null)
            {
                // Agar player baghair reload kiye door chala jaye to button chhupa dein
                shooter.reloadButton.SetActive(false);
            }
        }
    }
}