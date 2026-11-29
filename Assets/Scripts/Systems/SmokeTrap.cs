using UnityEngine;
using UnityEngine.Rendering;

public class SmokeTrap : MonoBehaviour
{
    [SerializeField] private ParticleSystem smoke;
    [SerializeField] private Volume blur;
    [SerializeField] private float duration = 9f;
    [SerializeField] private float cooldown = 20f;
    [SerializeField] private float fadeSpeed = 1.5f;
    [SerializeField] private float slowFactor = 0.45f;
    [SerializeField] private AudioSource sound;

    private float _endTime = -1f;
    private float _readyTime;
    private bool _playerInside;
    private PlayerController _player;

    private void Awake()
    {
        smoke.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        blur.weight = 0f;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        _playerInside = true;
        _player = other.GetComponent<PlayerController>();
        if (Time.time < _readyTime)
            return;

        smoke.Play(true);
        if (sound != null)
            sound.Play();
        _endTime = Time.time + duration;
        _readyTime = _endTime + cooldown;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            _playerInside = false;
    }

    private void Update()
    {
        bool active = Time.time < _endTime;
        if (!active && smoke.isEmitting)
            smoke.Stop(true);

        float target = active && _playerInside ? 1f : 0f;
        float before = blur.weight;
        blur.weight = Mathf.MoveTowards(blur.weight, target, fadeSpeed * Time.deltaTime);

        if (_player != null && (_playerInside || before > 0f))
            _player.SpeedMultiplier = Mathf.Lerp(1f, slowFactor, blur.weight);
    }
}
