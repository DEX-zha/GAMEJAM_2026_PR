using System;
using System.Collections.Generic;
using UnityEngine;

internal static class EventBusClearer
{
    private static readonly List<Action> _clearActions = new();

    public static void RegisterClear(Action clearAction) => _clearActions.Add(clearAction);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ClearAll()
    {
        foreach (var clear in _clearActions)
            clear.Invoke();
    }
}

public static class EventBus<T> where T : struct
{
    private static readonly HashSet<IEventBinding<T>> _bindings = new();

    static EventBus()
    {
        EventBusClearer.RegisterClear(() => _bindings.Clear());
    }

    public static void Register(IEventBinding<T> binding) => _bindings.Add(binding);
    public static void Deregister(IEventBinding<T> binding) => _bindings.Remove(binding);

    public static void Raise(T @event)
    {
        foreach (var binding in new List<IEventBinding<T>>(_bindings))
            binding.OnEvent.Invoke(@event);
    }
}

public interface IEventBinding<T>
{
    Action<T> OnEvent { get; }
}

public class EventBinding<T> : IEventBinding<T> where T : struct
{
    public Action<T> OnEvent { get; }
    public EventBinding(Action<T> onEvent) => OnEvent = onEvent;
}
