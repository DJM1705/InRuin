using UnityEngine;
using UnityEngine.UI;

public class DoorHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;
    public Image healthFill;
    public EnemySpawner spawner; // assign in Inspector

    void Start()
    {
        currentHealth = maxHealth;
        UpdateBar();
    }

    [System.Obsolete]
    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        UpdateBar();

        if (currentHealth <= 0)
        {
            gameObject.SetActive(false);

            // Stop spawning new enemies
            if (spawner != null)
                spawner.StopSpawning();

            // Tell all enemies to retarget KillZone
            EnemyMover[] enemies = FindObjectsOfType<EnemyMover>();
            foreach (var e in enemies)
                e.OnDoorDestroyed();
        }
    }

    void UpdateBar()
    {
        float percent = (float)currentHealth / maxHealth;
        healthFill.fillAmount = percent;
    }
}