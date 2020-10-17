using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlackAndWhite : ArObject
{
    [SerializeField] private AnimatorControl[] controls;
    [SerializeField] private MoveOnDistance[] moveOnDistances;
    [SerializeField] private SimpleMover[] simpleMovers;
    [SerializeField] private ANimatorActivator[] aNimatorActivators;

    private int movesFinished;
    private int totalMovers;

    [ContextMenu("Init")]
    public override void Init()
    {
        movesFinished = 0;
        totalMovers = moveOnDistances.Length + simpleMovers.Length;

        for (int i = 0; i < moveOnDistances.Length; ++i)
        {
            moveOnDistances[i].SetOnMoveFinishedCallback(OnMoveFinished);
        }

        for (int i = 0; i < simpleMovers.Length; ++i)
        {
            simpleMovers[i].SetOnMoveFinishedCallback(OnMoveFinished);
        }

        InitControls();
    }

    [ContextMenu("Show")]
    public override void Show()
    {
        gameObject.SetActive(true);
        ResumeControls();

        for (int i = 0; i < moveOnDistances.Length; ++i)
        {
            moveOnDistances[i].Resume();
        }

        for (int i = 0; i < simpleMovers.Length; ++i)
        {
            simpleMovers[i].Resume();
        }

        for (int i = 0; i < aNimatorActivators.Length; ++i)
        {
            aNimatorActivators[i].DoActivation();
        }
    }

    [ContextMenu("Hide")]
    public override void Hide()
    {
        PauseControls();
        for (int i = 0; i < moveOnDistances.Length; ++i)
        {
            moveOnDistances[i].Pause();
        }

        for (int i = 0; i < simpleMovers.Length; ++i)
        {
            simpleMovers[i].Pause();
        }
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


    private void OnMoveFinished()
    {
        ++movesFinished;
        if (movesFinished >= totalMovers)
        {
            movesFinished = 0;

            for (int i = 0; i < moveOnDistances.Length; ++i)
            {
                moveOnDistances[i].Deactivate();
                moveOnDistances[i].Activate();
            }

            for (int i = 0; i < simpleMovers.Length; ++i)
            {
                simpleMovers[i].Deactivate();
                simpleMovers[i].Activate();
            }

            for (int i = 0; i < aNimatorActivators.Length; ++i)
            {
                aNimatorActivators[i].DoDeactivation();
                aNimatorActivators[i].DoActivation();
            }

            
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
