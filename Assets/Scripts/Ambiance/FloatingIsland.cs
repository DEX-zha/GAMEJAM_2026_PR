using UnityEngine;

public class FloatingIsland : MonoBehaviour
{
    public float bobAmplitude = 0.08f;
    public float bobPeriod = 6f;
    public float sway = 2f;
    public float spin = 1.5f;

    Vector3 startPos;
    Quaternion startRot;
    float offset;

    void Start()
    {
        startPos = transform.localPosition;
        startRot = transform.localRotation;
        offset = Random.Range(0f, 10f);
    }

    void Update()
    {
        float t = (Time.time + offset) * 6.28f / bobPeriod;
        transform.localPosition = startPos + Vector3.up * Mathf.Sin(t) * bobAmplitude;
        transform.localRotation = startRot * Quaternion.Euler(Mathf.Sin(t * 0.7f) * sway, Time.time * spin, Mathf.Cos(t * 0.5f) * sway);
    }
}
