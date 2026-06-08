using UnityEngine;

public class DoorArea : MonoBehaviour
{
    public BoxCollider2D col;

    void Reset()
    {
        col = GetComponent<BoxCollider2D>();
    }

    public Vector2 GetRandomPoint()
    {
        Bounds b = col.bounds;
        float x = Random.Range(b.min.x, b.max.x);
        float y = Random.Range(b.min.y, b.max.y);
        return new Vector2(x, y);
    }
}