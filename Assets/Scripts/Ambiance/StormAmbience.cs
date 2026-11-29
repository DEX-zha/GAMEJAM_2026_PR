using UnityEngine;

public class StormAmbience : MonoBehaviour
{
    public Light lightning;
    public float flashIntensity = 6f;
    public Vector2 strikeInterval = new Vector2(9f, 22f);

    float[] flash = { 1f, 0.15f, 0.7f, 0.05f, 0.4f, 0f };
    float nextStrike, flashTime = -1f;

    void Start()
    {
        lightning.intensity = 0f;
        nextStrike = Time.time + Random.Range(3f, strikeInterval.x);
    }

    void Update()
    {
        if (Time.time > nextStrike)
        {
            flashTime = 0f;
            nextStrike = Time.time + Random.Range(strikeInterval.x, strikeInterval.y);
        }

        if (flashTime < 0f) return;

        flashTime += Time.deltaTime;
        int i = (int)(flashTime / 0.07f);
        if (i < flash.Length)
            lightning.intensity = flash[i] * flashIntensity * Random.Range(0.85f, 1.15f);
        else
        {
            lightning.intensity = 0f;
            flashTime = -1f;
        }
    }
}
