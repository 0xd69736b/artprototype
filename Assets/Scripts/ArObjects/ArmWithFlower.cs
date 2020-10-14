using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArmWithFlower : ArObject
{
    [SerializeField] private AnimatorControl control;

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
