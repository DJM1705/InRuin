using UnityEngine;

public class TurretMK3 : MonoBehaviour
{
    public float range = 12f;
    public float fireRate = 0.1f; // VERY fast
    public GameObject bulletPrefab;

    public Transform firePointA;
    public Transform firePointB;

    private float nextFireTime = 0f;
    private bool useA = true; // alternate between A and B

    void Update()
    {
        GameObject target = FindClosestEnemy();
        if (target == null) return;

        // Rotate turret to face enemy
        Vector2 direction = target.transform.position - transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);

        // Fire bullets rapidly
        if (Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    GameObject FindClosestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        GameObject closest = null;
        float closestDist = Mathf.Infinity;

        foreach (GameObject e in enemies)
        {
            float dist = Vector2.Distance(transform.position, e.transform.position);
            if (dist < closestDist && dist <= range)
            {
                closestDist = dist;
                closest = e;
            }
        }

        return closest;
    }

    void Shoot()
    {
        Transform fp = useA ? firePointA : firePointB;
        Instantiate(bulletPrefab, fp.position, fp.rotation);

        useA = !useA; // alternate barrels
    }
}