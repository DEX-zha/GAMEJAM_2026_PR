using UnityEngine;

public class NeonFlicker : MonoBehaviour
{
    public float baseIntensity = 1.5f;
    [Range(0f, 0.3f)] public float hum = 0.06f;
    public float burstInterval = 5f;
    public Vector2 burstDuration = new Vector2(0.15f, 0.8f);

    Light neon;
    float nextBurst, burstEnd, seed;

    void Start()
    {
        neon = GetComponent<Light>();
        seed = Random.Range(0f, 50f);
        nextBurst = Time.time + Random.Range(0.5f, burstInterval * 2f);
    }

    void Update()
    {
        if (Time.time > nextBurst)
        {
            burstEnd = Time.time + Random.Range(burstDuration.x, burstDuration.y);
            nextBurst = burstEnd + Random.Range(burstInterval * 0.4f, burstInterval * 1.6f);
        }

        float k = 1f + (Mathf.PerlinNoise(Time.time * 9f, seed) - 0.5f) * 2f * hum;
        if (Time.time < burstEnd && Mathf.PerlinNoise(Time.time * 45f, seed + 7f) < 0.45f)
            k *= 0.05f;

        neon.intensity = baseIntensity * k;
    }
}
