using UnityEngine;

public class ExtinguisherElement : AInteractable
{
    [SerializeField] private GameObject _windAreaObject;

    protected override void Awake()
    {
        base.Awake();
        if (_windAreaObject == null)
        {
            Debug.LogError("Wind Area Object is not assigned in the inspector.");
        }
    }

    public override void OnInteract(bool isGrabbed)
    {
        base.OnInteract(isGrabbed);
        if (!isGrabbed)
            return;

        if (_isInteracted && _windAreaObject != null)
        {
            _windAreaObject.SetActive(true);
        }
        else if (!_isInteracted && _windAreaObject != null)
        {
            _windAreaObject.SetActive(false);
        }
    }
}
