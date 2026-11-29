using UnityEngine;

public class FoundItemEffect : MonoBehaviour
{
    [SerializeField] private GameObject effect;
    [SerializeField] private float lifetime = 3f;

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
    }
}
