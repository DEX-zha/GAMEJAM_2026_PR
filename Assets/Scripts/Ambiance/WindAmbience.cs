using UnityEngine;

public class WindAmbience : MonoBehaviour
{
    public static float Gust;

    public float gustPeriod = 6f;
    [Range(0f, 1f)] public float baseStrength = 0.25f;
    public WindZone windZone;
    public float windZoneMainCalm = 0.3f;
    public float windZoneMainGust = 1.4f;

    void Update()
    {
        float t = Time.time / gustPeriod;
        float g = Mathf.PerlinNoise(t, 0.37f) * 0.7f + Mathf.PerlinNoise(t * 3.1f, 1.7f) * 0.3f;
        g = Mathf.Clamp01((g - 0.35f) * 1.8f);
        Gust = baseStrength + (1f - baseStrength) * g * g;

        if (windZone)
        {
            windZone.windMain = Mathf.Lerp(windZoneMainCalm, windZoneMainGust, Gust);
            windZone.windTurbulence = Mathf.Lerp(0.3f, 1.2f, Gust);
        }
    }
}
