using System;
using UnityEngine;

public abstract class Timer : IDisposable
{
    public float CurrentTime { get; protected set; }
    public bool IsActive { get; protected set; }

    protected float startingTime;

    public float Progress => Mathf.Clamp01(CurrentTime / startingTime);

    public Action OnTimerStart = delegate { };
    public Action OnTimerStop = delegate { };

    protected Timer(float duration)
    {
        startingTime = duration;
    }

    public void Start()
    {
        CurrentTime = startingTime;

        if (!IsActive)
        {
            IsActive = true;
            TimerManager.RegisterTimer(this);
            OnTimerStart.Invoke();
        }
    }

    public void Stop()
    {
        if(IsActive)
        {
            IsActive = false;
            TimerManager.DeregisterTimer(this);
            OnTimerStop.Invoke();
        }
    }

    public abstract void Tick();
    public abstract bool IsFinished { get; }

    public void Resume() => IsActive = true;
    public void Pasue() => IsActive = false;

    public virtual void Reset() => CurrentTime = startingTime;

    public virtual void Reset(float newDuration)
    {
        startingTime = newDuration;
        Reset();
    }

    bool disposed;

    ~Timer()
    {
        Dispose(false);
    }

    // ensure deregistration form timer manager
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (disposed) return;

        if (disposing)
        {
            TimerManager.DeregisterTimer(this);
        }

        disposed = true;
    }
}