using System.Collections.Generic;
using UnityEngine;

public struct ItemFoundEvent
{
    public GameObject item;
}

public struct ItemHiddenEvent
{
    public GameObject item;
}

public struct ItemUnstuckEvent
{
    public GameObject item;
}

public struct PendingNextEvent
{
}

public struct RoundStartEvent
{
}
