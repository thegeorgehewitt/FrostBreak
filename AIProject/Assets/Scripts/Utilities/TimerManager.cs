using System.Collections.Generic;

public static class TimerManager
{
    static readonly List<Timer> timers = new List<Timer>();
    static readonly List<Timer> sweep = new List<Timer>();

    public static void RegisterTimer(Timer timer) => timers.Add(timer);
    public static void DeregisterTimer(Timer timer) => timers.Remove(timer);

    public static void UpdateTimers()
    {
        if (timers.Count == 0) return;

        sweep.Clear();
        sweep.AddRange(timers);
        
        foreach (Timer timer in sweep)
        {
            timer.Tick();
        }
    }

    public static void Clear()
    {
        sweep.Clear();
        sweep.AddRange(timers);

        foreach(Timer timer in sweep)
        {
            timer.Dispose();
        }

        timers.Clear();
        sweep.Clear();
    }
}
