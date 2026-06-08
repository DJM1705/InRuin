using UnityEngine;

public class FadeToBlack : MonoBehaviour
{
    public CanvasGroup canvasGroup;
    public float fadeSpeed = 1.5f;

    public bool IsFading { get; private set; }

    public void StartFade()
    {
        IsFading = true;
    }

    void Update()
    {
        if (!IsFading) return;

        canvasGroup.alpha += Time.deltaTime * fadeSpeed;

        if (canvasGroup.alpha >= 1f)
            canvasGroup.alpha = 1f;
    }
}