using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HidingPanelManager : MonoBehaviour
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

    private EventBinding<ItemHiddenEvent> _hiddenBinding;
    private EventBinding<ItemUnstuckEvent> _unstuckBinding;

    private void Awake()
    {
        _hiddenBinding = new EventBinding<ItemHiddenEvent>(e => SetFruitPlaced(e.item.name, true));
        _unstuckBinding = new EventBinding<ItemUnstuckEvent>(e => SetFruitPlaced(e.item.name, false));
    }

    private void OnEnable()
    {
        EventBus<ItemHiddenEvent>.Register(_hiddenBinding);
        EventBus<ItemUnstuckEvent>.Register(_unstuckBinding);
        ResetAllFruits();
    }

    private void OnDisable()
    {
        EventBus<ItemHiddenEvent>.Deregister(_hiddenBinding);
        EventBus<ItemUnstuckEvent>.Deregister(_unstuckBinding);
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

        quantityText.text = $"{placedCount} / {fruitSlots.Length} PLACES";
        remainingBadgeText.text = (fruitSlots.Length - placedCount).ToString();
    }
}
