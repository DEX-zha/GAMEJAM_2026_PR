using UnityEngine;

public class Door : AInteractable
{
    [SerializeField] private float openAngle = 95f;
    [SerializeField] private float speed = 220f;
    [SerializeField] private AudioClip[] openSounds;
    [SerializeField] private AudioClip closeSound;
    [SerializeField] private AudioClip refusedSound;

    private Quaternion _closedRotation;
    private float _angle;
    private float _targetAngle;

    protected override void Awake()
    {
        base.Awake();
        isGrabbable = false;
        _closedRotation = transform.localRotation;
    }

    public override void OnInteract(bool isGrabbed)
    {
        if (CompareTag("Locked"))
        {
            Play(refusedSound);
            return;
        }

        if (_targetAngle != 0f)
        {
            _targetAngle = 0f;
            return;
        }

        Vector3 center = _renderer.bounds.center;
        Vector3 leaf = center - transform.position;
        leaf.y = 0f;
        Vector3 normal = Vector3.Cross(Vector3.up, leaf);
        float side = Mathf.Sign(Vector3.Dot(Camera.main.transform.position - center, normal));
        _targetAngle = -side * openAngle;

        if (openSounds.Length > 0)
            Play(openSounds[Random.Range(0, openSounds.Length)]);
    }

    private void Update()
    {
        if (Mathf.Approximately(_angle, _targetAngle))
            return;

        _angle = Mathf.MoveTowards(_angle, _targetAngle, speed * Time.deltaTime);
        transform.localRotation = _closedRotation * Quaternion.Euler(0f, _angle, 0f);

        if (_targetAngle == 0f && _angle == 0f)
            Play(closeSound);
    }

    public void Close()
    {
        _angle = 0f;
        _targetAngle = 0f;
        transform.localRotation = _closedRotation;
    }

    private void Play(AudioClip clip)
    {
        SoundFXManager.instance.playSoundFXClip(clip, transform, 1f);
    }
}
