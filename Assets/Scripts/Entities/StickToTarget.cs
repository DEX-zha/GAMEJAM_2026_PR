using UnityEngine;

public class StickToTarget : MonoBehaviour
{
    private Transform _target;
    private Collider _ownCollider;
    private Collider _targetCollider;
    private Vector3 _localPosOffset;
    private Quaternion _localRotOffset;
    private bool _wasTargetColliderEnabled;

    public bool IsStuck => enabled && _target != null;

    public void Stick(Transform target, Collider ownCollider, Collider targetCollider)
    {
        _target = target;
        _ownCollider = ownCollider;
        _targetCollider = targetCollider;

        if (_target == null)
            return;

        Quaternion inverseRot = Quaternion.Inverse(_target.rotation);
        _localPosOffset = inverseRot * (transform.position - _target.position);
        _localRotOffset = inverseRot * transform.rotation;

        if (_ownCollider != null && _targetCollider != null)
        {
            _wasTargetColliderEnabled = _targetCollider.enabled;
            if (_wasTargetColliderEnabled)
                Physics.IgnoreCollision(_ownCollider, _targetCollider);
        }

        enabled = true;
    }

    public void Unstick()
    {
        bool wasStuck = IsStuck;

        if (_ownCollider != null && _targetCollider != null)
            Physics.IgnoreCollision(_ownCollider, _targetCollider, false);

        _target = null;
        _ownCollider = null;
        _targetCollider = null;
        enabled = false;

        if (wasStuck)
            EventBus<ItemUnstuckEvent>.Raise(new ItemUnstuckEvent { item = gameObject });
    }

    private void Update() => SyncToTarget();

    private void LateUpdate() => SyncToTarget();

    private void SyncToTarget()
    {
        if (_target == null)
            return;

        transform.position = _target.position + _target.rotation * _localPosOffset;
        transform.rotation = _target.rotation * _localRotOffset;

        if (_ownCollider != null && _targetCollider != null)
        {
            bool targetEnabled = _targetCollider.enabled;
            _ownCollider.enabled = targetEnabled;
            if (targetEnabled && !_wasTargetColliderEnabled)
                Physics.IgnoreCollision(_ownCollider, _targetCollider);
            _wasTargetColliderEnabled = targetEnabled;
        }
    }
}
