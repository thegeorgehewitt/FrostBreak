using UnityEngine;

public class CountdownTimer : Timer
{
    public CountdownTimer(float timerInterval) : base(timerInterval) { }

    public override bool IsFinished => CurrentTime <= 0;

    public override void Tick()
    {
        if (IsActive && CurrentTime > 0)
        {
            CurrentTime -= Time.deltaTime;
        }

        if (IsActive && CurrentTime <= 0)
        {
            Stop();
        }
    }
}