using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveOnDistance : MonoBehaviour
{
    [SerializeField]
    private float velocity;
    [SerializeField]
    private float distance;
    [SerializeField]
    private Vector3 dir;
    [SerializeField]
    private float delayBeforeMove;
    [SerializeField]
    private float distThresh;

    private Transform cachedTr;
    private Coroutine moveRoutine;
    private bool isMoving;
    private float totalDistSqr;
    private Vector3 endpoint;
    private Vector3 startpoint;
    private bool paused;
    private bool activated;


    private Action onMoveFinished;
    public void SetOnMoveFinishedCallback(Action callback)
    {
        onMoveFinished = callback;
    }


    private void Awake()
    {
        cachedTr = transform;
        startpoint = cachedTr.localPosition;
        endpoint = cachedTr.localPosition + dir * (distance - distThresh);
        paused = false;
        activated = false;
    }

    //private void OnEnable()
    //{
    //    Activate();
    //}

    //private void OnDisable()
    //{
    //    Deactivate();
    //}

    private IEnumerator Movement()
    {
        yield return new WaitForSeconds(delayBeforeMove);
        bool shouldMove = true;

        while (shouldMove)
        {
            if (paused)
                yield return null;

            float distToEnd = (endpoint - cachedTr.localPosition).sqrMagnitude;

            if (distToEnd < distThresh)
            {
                shouldMove = false;
                yield return null;
            }

            cachedTr.localPosition = Vector3.MoveTowards(cachedTr.localPosition, endpoint, velocity * Time.deltaTime);

            yield return null;
        }

        isMoving = false;

        onMoveFinished?.Invoke();
    }

    public void StartMovement()
    {
        if (isMoving)
            return;

        moveRoutine = StartCoroutine(Movement());
        isMoving = true;
    }

    public void StopMovement()
    {
        if (moveRoutine != null)
            StopCoroutine(moveRoutine);

        isMoving = false;
    }


    public void Deactivate()
    {
        activated = false;
        StopMovement();
        cachedTr.localPosition = startpoint;
    }

    public void Activate()
    {
        if (distance < float.Epsilon)
        {
            activated = false;
            onMoveFinished?.Invoke();
            return;
        }

        activated = true;
        StartMovement();
    }

    public void Pause()
    {
        paused = true;
    }

    public void Resume()
    {
        paused = false;
        if(!activated)
            Activate();
    }

}
