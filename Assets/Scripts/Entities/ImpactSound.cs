using UnityEngine;

public class ImpactSound : MonoBehaviour
{
    [SerializeField] private AudioClip[] clips;
    [SerializeField] private float minSpeed = 2.5f;
    [SerializeField] private float cooldown = 1f;

    private float _nextTime;

    private void OnCollisionEnter(Collision collision)
    {
        float speed = collision.relativeVelocity.magnitude;
        if (clips.Length == 0 || speed < minSpeed || Time.time < _nextTime || collision.collider.GetComponent<ImpactSound>() != null)
            return;

        _nextTime = Time.time + cooldown;
        SoundFXManager.instance.playSoundFXClip(clips[Random.Range(0, clips.Length)], transform, Mathf.Clamp01(speed / 8f));
    }
}
