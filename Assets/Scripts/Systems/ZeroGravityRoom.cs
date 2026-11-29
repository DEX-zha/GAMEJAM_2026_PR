using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class ZeroGravityRoom : MonoBehaviour
{
    [SerializeField] private float drift = 0.6f;
    [SerializeField] private float lift = 0.8f;
    [SerializeField] private float maxSpeed = 1.2f;
    [SerializeField] private float playerGravity = 0.15f;

    private BoxCollider _box;

    private void Awake()
    {
        _box = GetComponent<BoxCollider>();
    }

    private void Start()
    {
        WakeAll();
    }

    public void WakeAll()
    {
        foreach (Collider c in Physics.OverlapBox(_box.bounds.center, _box.bounds.extents, transform.rotation))
        {
            Rigidbody rb = c.attachedRigidbody;
            if (rb == null || c.CompareTag("Player"))
                continue;
            rb.isKinematic = false;
            rb.useGravity = false;
            rb.sleepThreshold = 0f;
            rb.maxAngularVelocity = 1.5f;
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.TryGetComponent(out PlayerController player))
        {
            player.GravityScale = playerGravity;
            return;
        }

        Rigidbody rb = other.attachedRigidbody;
        if (rb == null || rb.isKinematic)
            return;

        rb.useGravity = false;
        float seed = rb.GetHashCode() % 1000;
        float t = Time.time * 0.2f;
        Vector3 wander = new Vector3(Mathf.PerlinNoise(t, seed), Mathf.PerlinNoise(seed, t), Mathf.PerlinNoise(t + seed, seed)) - Vector3.one * 0.5f;
        float height = _box.bounds.center.y + (Mathf.PerlinNoise(seed, 0f) - 0.5f) * _box.bounds.size.y * 0.6f;
        wander.y += (height - rb.position.y) * lift;

        rb.AddForce(wander * drift, ForceMode.Acceleration);
        rb.AddTorque(wander * 0.3f, ForceMode.Acceleration);
        if (rb.linearVelocity.sqrMagnitude > maxSpeed * maxSpeed)
            rb.linearVelocity *= 0.98f;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out PlayerController player))
            player.GravityScale = 1f;
        else if (other.attachedRigidbody != null)
            other.attachedRigidbody.useGravity = true;
    }
}
