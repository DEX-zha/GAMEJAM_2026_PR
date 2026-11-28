using UnityEngine;

public class WindArea : MonoBehaviour
{
    [SerializeField] private float _windForce = 100f;
    [SerializeField] private float _windRange = 30f;
    [SerializeField] private Vector3 _windDirection = Vector3.forward;
    [SerializeField] private Transform _windOrigin;

    private void OnTriggerStay(Collider other)
    {
        Rigidbody rb = other.attachedRigidbody;
        if (rb == null || rb.isKinematic || rb.CompareTag("Player"))
            return;

        Vector3 origin = _windOrigin != null ? _windOrigin.position : transform.position;
        float distance = Vector3.Distance(origin, other.transform.position);
        if (distance >= _windRange || _windRange <= 0f)
            return;

        Vector3 direction = transform.TransformDirection(_windDirection).normalized;
        float force = _windForce * (1f - (distance / _windRange));

        if (other.TryGetComponent(out WindableElement windable))
            force *= windable.GetWindMultiplier();

        Vector3 hitPoint = other.ClosestPoint(origin) + Vector3.up * (other.bounds.extents.y * 0.3f);
        rb.AddForceAtPosition((direction + Vector3.up * 0.2f).normalized * force, hitPoint, ForceMode.Force);
    }
}
