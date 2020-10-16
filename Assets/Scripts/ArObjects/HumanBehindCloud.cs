using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class HumanBehindCloud : ArObject
{
    [SerializeField] private AnimatorControl control;
    [SerializeField] private TrackableAnimatorController trackableAnimator;

    [ContextMenu("Init")]
    public override void Init()
    {
        control.Init();
    }

    [ContextMenu("Show")]
    public override void Show()
    {
        gameObject.SetActive(true);
        control.Resume();
        trackableAnimator.Activate();
    }

    [ContextMenu("Hide")]
    public override void Hide()
    {
        control.Pause();
        gameObject.SetActive(false);
    }

}
