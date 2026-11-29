using UnityEngine;

public class FoundItemEffect : MonoBehaviour
{
    [SerializeField] private GameObject effect;
    [SerializeField] private float lifetime = 3f;
    [SerializeField] private AudioClip sound;

    private EventBinding<ItemFoundEvent> _binding;

    private void OnEnable()
    {
        _binding = new EventBinding<ItemFoundEvent>(OnItemFound);
        EventBus<ItemFoundEvent>.Register(_binding);
    }

    private void OnDisable()
    {
        EventBus<ItemFoundEvent>.Deregister(_binding);
    }

    private void OnItemFound(ItemFoundEvent e)
    {
        Destroy(Instantiate(effect, e.item.transform.position, Quaternion.identity), lifetime);
        SoundFXManager.instance.playSoundFXClip(sound, e.item.transform, 1f);
    }
}
