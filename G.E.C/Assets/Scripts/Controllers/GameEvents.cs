using System;
using UnityEngine;

public static class GameEvents
{
    public static Action OnPerfectHit;

    public static void PerfectHit()
    {
        OnPerfectHit?.Invoke();
    }
}
