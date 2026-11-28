using UnityEngine;

public class PoliceLights : MonoBehaviour
{
    public Light red;
    public Light blue;
    public float intensity = 2.5f;
    public float cycle = 0.9f;

    void Update()
    {
        float p = Time.time / cycle % 1f;
        red.intensity = Flash(p) * intensity;
        blue.intensity = Flash((p + 0.5f) % 1f) * intensity;
    }

    float Flash(float p) => p < 0.12f || (p > 0.18f && p < 0.3f) ? 1f : 0f;
}
