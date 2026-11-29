using System.Collections.Generic;
using UnityEngine;

public class RoundReset : MonoBehaviour
{
    private struct Snapshot
    {
        public Rigidbody body;
        public Transform parent;
        public Vector3 position;
        public Quaternion rotation;
        public bool kinematic;
        public bool active;
    }

    private readonly List<Snapshot> _snapshots = new List<Snapshot>();
    private EventBinding<RoundStartEvent> _binding;

    private void Awake()
    {
        foreach (Rigidbody body in FindObjectsByType<Rigidbody>(FindObjectsInactive.Include))
        {
            if (body.CompareTag("Player"))
                continue;

            _snapshots.Add(new Snapshot
            {
                body = body,
                parent = body.transform.parent,
                position = body.transform.position,
                rotation = body.transform.rotation,
                kinematic = body.isKinematic,
                active = body.gameObject.activeSelf
            });
        }

        _binding = new EventBinding<RoundStartEvent>(_ => ResetRound());
    }

    private void OnEnable()
    {
        EventBus<RoundStartEvent>.Register(_binding);
    }

    private void OnDisable()
    {
        EventBus<RoundStartEvent>.Deregister(_binding);
    }

    private void ResetRound()
    {
        foreach (Snapshot snapshot in _snapshots)
        {
            if (snapshot.body == null)
                continue;

            if (snapshot.body.TryGetComponent(out StickToTarget sticky))
                sticky.Unstick();

            Transform t = snapshot.body.transform;
            t.SetParent(snapshot.parent);
            t.SetPositionAndRotation(snapshot.position, snapshot.rotation);
            snapshot.body.gameObject.SetActive(snapshot.active);

            if (!snapshot.body.isKinematic)
            {
                snapshot.body.linearVelocity = Vector3.zero;
                snapshot.body.angularVelocity = Vector3.zero;
            }
            snapshot.body.isKinematic = snapshot.kinematic;
        }

        foreach (Door door in FindObjectsByType<Door>())
            door.Close();

        foreach (ZeroGravityRoom room in FindObjectsByType<ZeroGravityRoom>())
            room.WakeAll();

        Physics.SyncTransforms();
    }
}
