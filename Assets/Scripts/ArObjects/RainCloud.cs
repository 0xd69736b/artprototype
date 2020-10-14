using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RainCloud : ArObject
{
    [SerializeField] private Mover[] movers;
    [SerializeField] private AnimatorControl control;

    public override void Init()
    {
        control.Init();
    }

    public override void Show()
    {
        gameObject.SetActive(true);
        ResumeMovers();
        control.Resume();
    }

    public override void Hide()
    {
        control.Pause();
        PauseMovers();
        gameObject.SetActive(false);
    }


    private void ResumeMovers()
    {
        for (int i = 0; i < movers.Length; ++i)
        {
            movers[i].Resume();
        }
    }

    private void PauseMovers()
    {
        for (int i = 0; i < movers.Length; ++i)
        {
            movers[i].Pause();
        }
    }
}
