using UnityEngine;
using UnityEngine.Rendering.Universal;

public class LightFlicker : MonoBehaviour
{
    private Light2D light2D;

    [Header("Base Settings")]
    public float baseIntensity = 1f;
    public float baseOuterRadius = 5f;

    [Header("Smooth Flicker")]
    public float flickerAmount = 0.1f;
    public float flickerSpeed = 2f;

    [Header("Random Radius Drops")]
    public float radiusDropAmount = 1f;     // how much smaller it gets
    public float radiusDropChance = 0.02f;  // 2% chance per second
    public float radiusDropDuration = 0.2f;

    [Header("Full Blackout Flicker")]
    public float blackoutChance = 0.005f;   // 0.5% chance per second
    public float blackoutDuration = 0.1f;

    private float radiusDropTimer = 0f;
    private float blackoutTimer = 0f;

    void Start()
    {
        light2D = GetComponent<Light2D>();
        light2D.intensity = baseIntensity;
        light2D.pointLightOuterRadius = baseOuterRadius;
    }

    void Update()
    {
        float dt = Time.deltaTime;

        // -----------------------------
        // Smooth Perlin flicker
        // -----------------------------
        float noise = Mathf.PerlinNoise(Time.time * flickerSpeed, 0f);
        float smoothFlicker = baseIntensity + (noise - 0.5f) * flickerAmount;

        // -----------------------------
        // Random radius drop event
        // -----------------------------
        if (radiusDropTimer <= 0f && Random.value < radiusDropChance * dt)
        {
            radiusDropTimer = radiusDropDuration;
        }

        float radius = baseOuterRadius;
        if (radiusDropTimer > 0f)
        {
            radiusDropTimer -= dt;
            radius -= radiusDropAmount;
        }

        // -----------------------------
        // Full blackout event
        // -----------------------------
        if (blackoutTimer <= 0f && Random.value < blackoutChance * dt)
        {
            blackoutTimer = blackoutDuration;
        }

        if (blackoutTimer > 0f)
        {
            blackoutTimer -= dt;
            light2D.intensity = 0f;
        }
        else
        {
            light2D.intensity = smoothFlicker;
        }

        // Apply radius
        light2D.pointLightOuterRadius = radius;
    }
}
