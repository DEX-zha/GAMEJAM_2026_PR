using UnityEngine;

public class MedievalFlicker : MonoBehaviour
{
    public float baseIntensity = 3f;
    [Range(0f, 0.6f)] public float flickerAmount = 0.18f;
    public float flickerSpeed = 7f;
    [Range(0f, 0.6f)] public float windExtra = 0.2f;
    public float positionJitter = 0.015f;
    public Color calmColor = new Color(1f, 0.62f, 0.30f);
    public Color hotColor = new Color(1f, 0.78f, 0.45f);

    Light flame;
    Vector3 startPos;
    float seed;

    void Start()
    {
        flame = GetComponent<Light>();
        startPos = transform.localPosition;
        seed = Random.Range(0f, 100f);
    }

    void Update()
    {
        float t = Time.time * flickerSpeed + seed;
        float wind = WindAmbience.Gust;
        float n = Mathf.PerlinNoise(t, seed) * 0.65f + Mathf.PerlinNoise(t * 2.7f, seed + 3f) * 0.35f;

        flame.intensity = baseIntensity * (1f + (n - 0.5f) * 2f * (flickerAmount + windExtra * wind));
        flame.color = Color.Lerp(calmColor, hotColor, n);

        float j = positionJitter * (1f + wind);
        transform.localPosition = startPos + new Vector3(Mathf.PerlinNoise(t * 0.8f, 11f) - 0.5f, Mathf.PerlinNoise(t * 0.8f, 23f) - 0.5f, Mathf.PerlinNoise(t * 0.8f, 37f) - 0.5f) * j;
    }
}
