using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class AnimationNotifier : MonoBehaviour
{
    public UnityEvent OnAnimationEventHit;
    public void NotifyOnAnimationEvent()
    {
        OnAnimationEventHit?.Invoke();
    }
}
