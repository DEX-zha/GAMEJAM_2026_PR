using UnityEngine;

public class WindableElement : MonoBehaviour
{
    [SerializeField] private float _windMultiplier = 1f;

    public float GetWindMultiplier()
    {
        return _windMultiplier;
    }
}
