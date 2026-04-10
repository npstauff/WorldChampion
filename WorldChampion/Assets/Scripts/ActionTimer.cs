using System;
using System.Collections.Generic;
using UnityEngine;

class SubTimer
{
    public int timeInMilliseconds;
    public Action OnComplete;

    public float countdownTime;
    public bool IsComplete
    {
        get
        {
            return countdownTime <= 0;
        }
    }
    public SubTimer(int timeInMilliseconds, Action onComplete)
    {
        this.timeInMilliseconds = timeInMilliseconds;
        OnComplete = onComplete;
        countdownTime = timeInMilliseconds / 1000f; // Convert to seconds
    }

    public SubTimer(float time, Action onComplete)
    {
        this.timeInMilliseconds = Mathf.RoundToInt(time * 1000);
        OnComplete = onComplete;
        countdownTime = time; // Convert to seconds
    }

    public void Tick()
    {
        countdownTime -= Time.unscaledDeltaTime;
        if (countdownTime <= 0)
        {
            OnComplete?.Invoke();
        }
    }
}

public class ActionTimer : MonoBehaviour
{
    SubTimer timerAction;

    List<SubTimer> parallels = new List<SubTimer>();
    bool IsRunning
    {
        get
        {
            return timerAction != null;
        }
    }

    public void RunTimer(int timeInMilliseconds, Action onComplete)
    {
        timerAction = new SubTimer(timeInMilliseconds, onComplete);
    }

    public void RunTimer(float time, Action onComplete)
    {
        timerAction = new SubTimer(time, onComplete);
    }

    public int RunParallelTimer(int timeInMilliseconds, Action onComplete)
    {
        parallels.Add(new SubTimer(timeInMilliseconds, onComplete));
        return parallels.Count - 1;
    }

    public int RunParallelTimer(float time, Action onComplete)
    {
        parallels.Add(new SubTimer(time, onComplete));
        return parallels.Count - 1;
    }

    public int TimeInMillisecondsRemaining
    {
        get
        {
            if (!IsRunning)
            {
                return 0;
            }
            return Mathf.RoundToInt(timerAction.countdownTime * 1000f);
        }
    }

    public int TotalTimeInMilliseconds
    {
        get
        {
            if (!IsRunning)
            {
                return 0;
            }
            return timerAction.timeInMilliseconds;
        }
    }

    public void Cancel()
    {
        timerAction = null;
    }

    public void CancelParallel(int index)
    {
        if (index >= 0 && index < parallels.Count)
        {
            parallels.RemoveAt(index);
        }
    }

    private void Update()
    {
        if (IsRunning)
        {
            timerAction.Tick();
            if (timerAction.IsComplete)
            {
                timerAction = null;
            }
        }

        for (int i = parallels.Count - 1; i >= 0; i--)
        {
            SubTimer action = parallels[i];
            action.Tick();
            if (action.IsComplete)
            {
                parallels.RemoveAt(i);
            }
        }
    }
}
