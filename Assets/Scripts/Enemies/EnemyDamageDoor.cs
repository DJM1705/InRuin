using UnityEngine;

public class EnemyDamageDoor : MonoBehaviour
{
    public int damage = 5;
    public float attackCooldown = 5f;

    private float nextAttackTime = 0f;
    private DoorHealthBarVisibility barVisibility;

    [System.Obsolete]
    void Start()
    {
        barVisibility = FindObjectOfType<DoorHealthBarVisibility>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Door"))
            barVisibility.EnemyStartedTouching();
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Door"))
            barVisibility.EnemyStoppedTouching();
    }

    [System.Obsolete]
    void OnCollisionStay2D(Collision2D collision)
    {
        if (!collision.collider.CompareTag("Door"))
            return;

        if (Time.time >= nextAttackTime)
        {
            DoorHealth dh = collision.collider.GetComponent<DoorHealth>();
            if (dh != null)
                dh.TakeDamage(damage);

            nextAttackTime = Time.time + attackCooldown;
        }
    }
}