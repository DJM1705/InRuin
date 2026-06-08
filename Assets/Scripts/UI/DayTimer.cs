using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class DayTimer : MonoBehaviour
{
    public Image circleFill;
    public TMP_Text clockText;
    public FadeToBlack fadePanel;

    private float realSecondsPerHour = 120f;
    private float totalRealSeconds;
    private float timer = 0f;

    private int startHour = 8;
    private int endHour = 20;

    private bool dayFinished = false;
    private bool fadeStarted = false;

    void Start()
    {
        totalRealSeconds = (endHour - startHour) * realSecondsPerHour;
    }

    void Update()
    {
        if (dayFinished)
        {
            if (!fadeStarted)
            {
                fadeStarted = true;
                fadePanel.StartFade();
                Invoke(nameof(LoadNightScene), 2f); // wait for fade
            }
            return;
        }

        timer += Time.deltaTime;

        float t = Mathf.Clamp01(timer / totalRealSeconds);
        circleFill.fillAmount = t;

        UpdateClock(t);

        if (t >= 1f)
            dayFinished = true;
    }

    void UpdateClock(float t)
    {
        float inGameHoursPassed = t * (endHour - startHour);
        float currentHourFloat = startHour + inGameHoursPassed;

        int hour = Mathf.FloorToInt(currentHourFloat);
        int minute = Mathf.FloorToInt((currentHourFloat - hour) * 60);

        string suffix = hour >= 12 ? "PM" : "AM";
        int displayHour = hour > 12 ? hour - 12 : hour;
        if (displayHour == 0) displayHour = 12;

        clockText.text = $"{displayHour}:{minute:00} {suffix}";
    }

    public void SkipDay()
    {
        timer = totalRealSeconds;
    }

    void LoadNightScene()
    {
        SceneManager.LoadScene("NightScene");
    }
}