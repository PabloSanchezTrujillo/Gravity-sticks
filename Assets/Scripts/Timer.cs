using System;
using UnityEngine;
using UnityEngine.Serialization;

[Serializable]
public struct Timer
{
    public double duration;
    public bool repeats;

    private double _nextTriggerTime;

    /// <summary>
    /// Indicates whether the timer has expired and is ready to trigger.
    /// </summary>
    public bool HasExpired
    {
        get
        {
            if (Time.timeAsDouble < _nextTriggerTime)
            {
                return false;
            }

            if (repeats)
                Restart();
                
            return true;
        }
    }

    /// <summary>
    /// Starts or restarts the timer.
    /// </summary>
    public void Restart() => _nextTriggerTime = Time.timeAsDouble + duration;
}
