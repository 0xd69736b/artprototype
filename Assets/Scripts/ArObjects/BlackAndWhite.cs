using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlackAndWhite : ArObject
{
    [SerializeField] private MoveOnCurve[] moveOnCurves;
    [SerializeField] private SimpleMover[] simpleMovers;

    private int movesFinished;
    private int totalMovers;

    [ContextMenu("Init")]
    public override void Init()
    {
        movesFinished = 0;
        totalMovers = moveOnCurves.Length + simpleMovers.Length;

        for (int i = 0; i < moveOnCurves.Length; ++i)
        {
            moveOnCurves[i].SetOnMoveFinishedCallback(OnMoveFinished);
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

    private void OnMoveFinished()
    {
        ++movesFinished;
        if (movesFinished >= totalMovers)
        {
            movesFinished = 0;

            for (int i = 0; i < moveOnCurves.Length; ++i)
            {
                moveOnCurves[i].Deactivate();
                moveOnCurves[i].Activate();
            }

            for (int i = 0; i < simpleMovers.Length; ++i)
            {
                simpleMovers[i].Deactivate();
                simpleMovers[i].Activate();
            }
        }
    }

    private void Activate()
    {
        movesFinished = 0;

        for (int i = 0; i < moveOnCurves.Length; ++i)
        {
            moveOnCurves[i].Activate();
        }

        for (int i = 0; i < simpleMovers.Length; ++i)
        {
            simpleMovers[i].Activate();
        }
    }

    private void Deactivate()
    {
        for (int i = 0; i < moveOnCurves.Length; ++i)
        {
            moveOnCurves[i].Deactivate();
        }

        for (int i = 0; i < simpleMovers.Length; ++i)
        {
            simpleMovers[i].Deactivate();
        }
    }

    private void InitControls()
    {
    }
}
