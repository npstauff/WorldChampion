using System;
using System.Collections.Generic;
using UnityEngine;

public class SubTimer
{
    public bool freeFromActionTimerScale = false;
    public int timeInMilliseconds;
    public Action OnComplete;

    public float countdownTime;

    public string tag;
    public bool paused = false;

    public bool IsComplete
    {
        get
        {
            return countdownTime <= 0;
        }
    }
    public SubTimer(int timeInMilliseconds, Action onComplete, string tag = "")
    {
        this.timeInMilliseconds = timeInMilliseconds;
        OnComplete = onComplete;
        countdownTime = timeInMilliseconds / 1000f; // Convert to seconds
        this.tag = tag;
    }

    public SubTimer(float time, Action onComplete, string tag = "")
    {
        this.timeInMilliseconds = Mathf.RoundToInt(time * 1000);
        OnComplete = onComplete;
        countdownTime = time; // Convert to seconds
        this.tag = tag;
    }

    public SubTimer Free()
    {
        freeFromActionTimerScale = true;
        return this;
    }

    public void Tick()
    {
        if (!paused)
        {
            countdownTime -= freeFromActionTimerScale ? Time.unscaledDeltaTime : Time.deltaTime * ActionTimer.ActionTimerTimeScale;
if (countdownTime <= 0)
            {
                OnComplete?.Invoke();
            }
        }
    }
}

public class ActionTimer : MonoBehaviour
{
    public static float ActionTimerTimeScale = 1f;
    SubTimer timerAction;

    List<SubTimer> parallels = new List<SubTimer>();

    public SubTimer MainTimer
    {
        get
        {
            return timerAction;
        }
    }

    public List<SubTimer> ParallelTimers
    {
        get
        {
            return parallels;
        }
    }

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

    public int RunParallelTimer(int timeInMilliseconds, Action onComplete, string tag = "")
    {
        parallels.Add(new SubTimer(timeInMilliseconds, onComplete, tag));
        return parallels.Count - 1;
    }

    public int RunParallelTimer(float time, Action onComplete, string tag = "")
    {
        parallels.Add(new SubTimer(time, onComplete, tag));
        return parallels.Count - 1;
    }

    public int RunFreeTimer(float time, Action onComplete)
    {
        SubTimer timer = new SubTimer(time, onComplete).Free();
        parallels.Add(timer);
        return parallels.Count - 1;
    }

    public int RunFreeTimer(int time, Action onComplete)
    {
        SubTimer timer = new SubTimer(time, onComplete).Free();
        parallels.Add(timer);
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

    public void ToggleLocalTimersByTag(string tag, bool active)
    {
        foreach (SubTimer t in parallels)
        {
            if (t.tag == tag)
            {
                t.paused = !active;
            }
        }
    }

    public static void ToggleTimersByTag(string tag, bool active)
    {
        List<SubTimer> timers = new List<SubTimer>();
        foreach (ActionTimer timer in FindObjectsByType<ActionTimer>(FindObjectsSortMode.None))
        {
            timers.AddRange(timer.ParallelTimers);
        }
        foreach (SubTimer t in timers)
        {
            if (t.tag == tag)
            {
                t.paused = !active;
            }
        }
    }

    public void FreezeTimeForDuration(float length, Action onComplete)
    {
        FreezeTimeForDuration((int)length * 1000, onComplete);
    }

    public void FreezeTimeForDuration(int length, Action onComplete)
    {
        float currentTime = Time.timeScale;
        float actionTimerScale = ActionTimer.ActionTimerTimeScale;
        //Time.timeScale = 0;
        ActionTimer.ActionTimerTimeScale = 0f;
        foreach (Animator anim in FindObjectsByType<Animator>(FindObjectsSortMode.None))
        {
            anim.speed = 0;
        }
        RunFreeTimer(length, () =>
        {
            foreach (Animator anim in FindObjectsByType<Animator>(FindObjectsSortMode.None))
            {
                anim.speed = 1;
            }
            //Time.timeScale = currentTime;
            ActionTimer.ActionTimerTimeScale = actionTimerScale;
            onComplete.Invoke();
        });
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
            if (timerAction != null && timerAction.IsComplete)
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
