using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public BoxCollider2D spawnZone;
    public float spawnInterval = 2f;
    private bool canSpawn = true;

    void Start()
    {
        InvokeRepeating(nameof(SpawnEnemy), 1f, spawnInterval);
    }

    void SpawnEnemy()
    {
        if (!canSpawn || enemyPrefab == null || spawnZone == null) return;

        Bounds b = spawnZone.bounds;
        float x = Random.Range(b.min.x, b.max.x);
        float y = Random.Range(b.min.y, b.max.y);
        Vector2 spawnPos = new Vector2(x, y);

        Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
    }

    public void StopSpawning()
    {
        canSpawn = false;
    }
}