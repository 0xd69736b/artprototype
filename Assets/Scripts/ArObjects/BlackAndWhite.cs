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
        Activate();
    }

    [ContextMenu("Hide")]
    public override void Hide()
    {
        Deactivate();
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

    private void Activate()
    {
        movesFinished = 0;

        for (int i = 0; i < moveOnDistances.Length; ++i)
        {
            moveOnDistances[i].Activate();
        }

        for (int i = 0; i < simpleMovers.Length; ++i)
        {
            simpleMovers[i].Activate();
        }

        for (int i = 0; i < aNimatorActivators.Length; ++i)
        {
            aNimatorActivators[i].DoActivation();
        }
    }

    private void Deactivate()
    {
        for (int i = 0; i < moveOnDistances.Length; ++i)
        {
            moveOnDistances[i].Deactivate();
        }

        for (int i = 0; i < simpleMovers.Length; ++i)
        {
            simpleMovers[i].Deactivate();
        }

        for (int i = 0; i < aNimatorActivators.Length; ++i)
        {
            aNimatorActivators[i].DoDeactivation();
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
