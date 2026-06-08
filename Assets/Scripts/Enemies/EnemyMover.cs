using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyMover : MonoBehaviour
{
    public float speed = 5f;
    public float repulsionStrength = 1f;
    public float repulsionRadius = 0.8f;

    private Rigidbody2D rb;
    private Vector2 targetPoint;
    private DoorArea door;
    private Transform killZone;
    private bool doorDestroyed = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        GameObject doorObj = GameObject.FindGameObjectWithTag("Door");
        if (doorObj != null)
            door = doorObj.GetComponent<DoorArea>();

        GameObject killZoneObj = GameObject.FindGameObjectWithTag("KillZone");
        if (killZoneObj != null)
            killZone = killZoneObj.transform;

        PickNewTargetPoint();
    }

    [System.Obsolete]
    void FixedUpdate()
    {
        if (doorDestroyed)
        {
            MoveTowardKillZone();
            return;
        }

        float distanceToDoor = Vector2.Distance(transform.position, targetPoint);

        // Stop steering when close to the door
        if (distanceToDoor < 0.5f)
        {
            rb.velocity = Vector2.zero;
            return;
        }

        Vector2 force = Vector2.zero;

        // Move toward door
        Vector2 toDoor = (targetPoint - (Vector2)transform.position).normalized;
        force += toDoor * speed;

        // Repel from nearby enemies
        foreach (Collider2D hit in Physics2D.OverlapCircleAll(transform.position, repulsionRadius))
        {
            if (hit.CompareTag("Enemy") && hit.gameObject != gameObject)
            {
                Vector2 away = (Vector2)(transform.position - hit.transform.position).normalized;
                force += away * repulsionStrength;
            }
        }

        // Re‑pick target if stuck
        if (rb.velocity.magnitude < 0.1f && distanceToDoor > 1f)
            PickNewTargetPoint();

        rb.AddForce(force);
        rb.velocity = Vector2.ClampMagnitude(rb.velocity, 2f);
    }

    [System.Obsolete]
    void MoveTowardKillZone()
    {
        if (killZone == null) return;

        Vector2 direction = ((Vector2)killZone.position - (Vector2)transform.position).normalized;
        rb.AddForce(direction * speed);
        rb.velocity = Vector2.ClampMagnitude(rb.velocity, 2f);
    }

    [System.Obsolete]
    void MoveTowardDoor()
    {
        if (door == null) return;

        Vector2 direction = (targetPoint - (Vector2)transform.position).normalized;
        rb.AddForce(direction * speed);
        rb.velocity = Vector2.ClampMagnitude(rb.velocity, 2f);
    }

    void PickNewTargetPoint()
    {
        if (door != null)
            targetPoint = door.GetRandomPoint();
    }

    public void OnDoorDestroyed()
    {
        doorDestroyed = true;
    }
}