using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class HumanBehindCloud : ArObject
{
    [SerializeField] private AnimatorControl control;
    [SerializeField] private TrackableAnimatorController trackableAnimator;

    public override void Init()
    {
        control.Init();
    }

    public override void Show()
    {
        gameObject.SetActive(true);
        control.Resume();
    }

    public override void Hide()
    {
        control.Pause();
        gameObject.SetActive(false);
    }
}
