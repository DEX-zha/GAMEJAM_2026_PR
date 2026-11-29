using UnityEngine;
using UnityEngine.Rendering;

public class DoorBlendVolume : MonoBehaviour
{
    public Transform door;
    public float fullOpenAngle = 70f;
    [Range(0f, 1f)] public float maxWeight = 0.85f;
    public float smoothTime = 0.35f;

    Volume volume;
    Quaternion closedRot;
    float velocity;

    void Start()
    {
        volume = GetComponent<Volume>();
        volume.weight = 0f;
        closedRot = door.localRotation;
    }

    void Update()
    {
        float open = Mathf.SmoothStep(0f, 1f, Quaternion.Angle(closedRot, door.localRotation) / fullOpenAngle);
        volume.weight = Mathf.SmoothDamp(volume.weight, open * maxWeight, ref velocity, smoothTime);
    }
}
