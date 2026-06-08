using UnityEngine;

public class DoorHealthBarVisibility : MonoBehaviour
{
    public CanvasGroup canvasGroup;
    public float fadeSpeed = 3f;

    private int enemiesTouching = 0;

    void Update()
    {
        float targetAlpha = enemiesTouching > 0 ? 1f : 0f;
        canvasGroup.alpha = Mathf.Lerp(canvasGroup.alpha, targetAlpha, Time.deltaTime * fadeSpeed);
    }

    public void EnemyStartedTouching()
    {
        enemiesTouching++;
    }

    public void EnemyStoppedTouching()
    {
        enemiesTouching = Mathf.Max(0, enemiesTouching - 1);
    }
}