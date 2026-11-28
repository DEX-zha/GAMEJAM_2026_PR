using UnityEngine;

public class BioluminescentPulse : MonoBehaviour
{
    public Light glowLight;
    public float baseIntensity = 2f;
    [Range(0f, 1f)] public float depth = 0.35f;
    public float period = 4f;
    public Renderer[] renderers;
    [ColorUsage(false, true)] public Color emission = new Color(0.1f, 1.6f, 1.8f);

    MaterialPropertyBlock block;
    float offset;

    void Start()
    {
        block = new MaterialPropertyBlock();
        offset = Random.Range(0f, 10f);
    }

    void Update()
    {
        float glow = 1f - depth * 0.5f + Mathf.Sin((Time.time + offset) * 6.28f / period) * depth * 0.5f;

        if (glowLight) glowLight.intensity = baseIntensity * glow;

        block.SetColor("_EmissionColor", emission * glow);
        foreach (var r in renderers)
            if (r) r.SetPropertyBlock(block);
    }
}
