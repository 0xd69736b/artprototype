using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ElfsPair2 : ArObject
{
    [SerializeField] private AnimatorControl[] controls;

    public override void Init()
    {
        InitControls();
    }

    public override void Show()
    {
        gameObject.SetActive(true);
        ResumeControls();
    }

    public override void Hide()
    {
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
