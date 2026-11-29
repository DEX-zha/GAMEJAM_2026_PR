using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HuntingPanelManager : MonoBehaviour
{
    [Serializable]
    public class FruitSlot
    {
        public string fruitName;
        public Image backgroundImage;
        public Image iconImage;
        public GameObject checkmark;
        [HideInInspector] public bool isPlaced;
    }

    [SerializeField] private TMP_Text timerText;
    [SerializeField] private RectTransform timerBarFill;

    [SerializeField] private TMP_Text quantityText;
    [SerializeField] private TMP_Text remainingBadgeText;
    [SerializeField] private Sprite pendingSprite;
    [SerializeField] private Sprite placedSprite;
    [SerializeField] private FruitSlot[] fruitSlots;

    private EventBinding<ItemFoundEvent> _foundBinding;

    private void Awake()
    {
        _foundBinding = new EventBinding<ItemFoundEvent>(e => SetFruitPlaced(e.item.name, true));
    }

    private void OnEnable()
    {
        EventBus<ItemFoundEvent>.Register(_foundBinding);
        ResetAllFruits();
    }

    private void OnDisable()
    {
        EventBus<ItemFoundEvent>.Deregister(_foundBinding);
    }

    public void SetTimer(float timeRemaining, float totalDuration)
    {
        timeRemaining = Mathf.Max(0f, timeRemaining);

        int totalSeconds = Mathf.CeilToInt(timeRemaining);
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;
        timerText.text = $"{minutes:00}:{seconds:00}";

        float ratio = totalDuration > 0f ? Mathf.Clamp01(timeRemaining / totalDuration) : 0f;
        timerBarFill.anchorMax = new Vector2(ratio, 1f);
    }

    public void SetFruitPlaced(string fruitName, bool isPlaced)
    {
        FruitSlot slot = FindSlot(fruitName);
        if (slot == null) return;

        slot.isPlaced = isPlaced;
        UpdateSlotVisual(slot);
        UpdateCounterTexts();
    }

    public void ToggleFruit(string fruitName)
    {
        FruitSlot slot = FindSlot(fruitName);
        if (slot == null) return;

        slot.isPlaced = !slot.isPlaced;
        UpdateSlotVisual(slot);
        UpdateCounterTexts();
    }

    public void ResetAllFruits()
    {
        foreach (FruitSlot slot in fruitSlots)
        {
            slot.isPlaced = false;
            UpdateSlotVisual(slot);
        }

        UpdateCounterTexts();
    }

    private FruitSlot FindSlot(string fruitName)
    {
        foreach (FruitSlot slot in fruitSlots)
        {
            if (slot.fruitName == fruitName || slot.fruitName + "(Clone)" == fruitName )
                return slot;
        }

        return null;
    }

    private void UpdateSlotVisual(FruitSlot slot)
    {
        slot.backgroundImage.sprite = slot.isPlaced ? placedSprite : pendingSprite;

        Color color = slot.iconImage.color;
        color.a = slot.isPlaced ? 0.72f : 1f;
        slot.iconImage.color = color;

        slot.checkmark.SetActive(slot.isPlaced);
    }

    private void UpdateCounterTexts()
    {
        int placedCount = 0;
        foreach (FruitSlot slot in fruitSlots)
        {
            if (slot.isPlaced) placedCount++;
        }

        quantityText.text = $"{placedCount} / {fruitSlots.Length} TROUVES";
        remainingBadgeText.text = (fruitSlots.Length - placedCount).ToString();
    }
}
