using System;
using UnityEngine;

public class ActionTimer : MonoBehaviour
{
    public int totalMilliseconds = 0;
    float countdownTime = 0;
    Action onComplete;
    bool isRunning = false;


    public void RunTimer(int timeInMilliseconds, Action onComplete)
    {
        totalMilliseconds = timeInMilliseconds;
        countdownTime = timeInMilliseconds / 1000f; // Convert to seconds
        this.onComplete = onComplete;
        isRunning = true;
    }

    public int TimeInMillisecondsRemaining
    {
        get
        {
            return Mathf.RoundToInt(countdownTime * 1000f);
        }
    }

    public void Cancel()
    {
        isRunning = false;
    }

    private void Update()
    {
        if (isRunning)
        {
            countdownTime -= Time.deltaTime;
            if (countdownTime <= 0)
            {
                totalMilliseconds = 0;
                countdownTime = 0;
                isRunning = false;
                onComplete?.Invoke();
            }
        }
    }
}
