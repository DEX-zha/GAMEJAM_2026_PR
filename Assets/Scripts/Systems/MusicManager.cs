using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class MusicManager : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private AudioClip menuMusic;
    [SerializeField] private AudioClip swapMusic;
    [SerializeField] private AudioClip hidingMusic;
    [SerializeField] private AudioClip huntingMusic;
    [SerializeField] private AudioClip scoreMusic;
    [SerializeField] private float fadeSpeed = 0.6f;

    private AudioSource _source;
    private float _volume;

    private void Awake()
    {
        _source = GetComponent<AudioSource>();
        _volume = _source.volume;
        _source.loop = true;
    }

    private void Update()
    {
        AudioClip wanted = ClipFor(gameManager.CurrentState);

        if (_source.clip != wanted)
        {
            _source.volume = Mathf.MoveTowards(_source.volume, 0f, fadeSpeed * Time.unscaledDeltaTime);
            if (_source.isPlaying && _source.volume > 0f)
                return;

            _source.clip = wanted;
            if (wanted != null)
                _source.Play();
        }

        _source.volume = Mathf.MoveTowards(_source.volume, _volume, fadeSpeed * Time.unscaledDeltaTime);
    }

    private AudioClip ClipFor(IState state)
    {
        return state switch
        {
            ControllerSwapState => swapMusic,
            HidingState => hidingMusic,
            HuntingState => huntingMusic,
            ScoreState => scoreMusic,
            _ => menuMusic
        };
    }
}
