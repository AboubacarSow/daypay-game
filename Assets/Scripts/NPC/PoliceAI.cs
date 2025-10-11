using UnityEngine;

// Minimal PoliceAI stub to satisfy PlayerShooting references during development.
// If you have a full PoliceAI implementation, replace this file with the real one.
public class PoliceAI : MonoBehaviour
{
    public int health = 100;

    public void TakeDamage(int amount)
    {
        health -= amount;
        Debug.Log($"PoliceAI: took {amount} damage. Remaining health: {health}");
        if (health <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log("PoliceAI: died.");
        // Basitçe objeyi kaldır
        Destroy(gameObject);
    }
}
