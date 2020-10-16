using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ElfsPair : ArObject
{
    [SerializeField] private AnimatorControl[] controls;
    [SerializeField] private TrackableAnimatorController trackableAnimator;

    public override void Init()
    {
        InitControls();
    }

    public override void Show()
    {
        gameObject.SetActive(true);
        ResumeControls();
        trackableAnimator.Activate();
    }

    public override void Hide()
    {
        trackableAnimator.Deactivate();
        PauseControls();
        gameObject.SetActive(false);
    }

    private void ResumeControls()
    {
        for (int i = 0; i < controls.Length; ++i)
        {
            controls[i].Resume();
        }
    }

    private void PauseControls()
    {
        for (int i = 0; i < controls.Length; ++i)
        {
            controls[i].Pause();
        }
    }

    private void InitControls()
    {
        for (int i = 0; i < controls.Length; ++i)
        {
            controls[i].Init();
        }
    }


}
