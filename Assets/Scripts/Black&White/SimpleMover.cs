using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SimpleMover : MonoBehaviour
{
    [SerializeField]
    private float velocity;
    [SerializeField]
    private Transform endpoint;
    [SerializeField]
    private float delayBeforeMove;
    [SerializeField]
    private float distThresh;

    private Transform cachedTr;
    private Coroutine moveRoutine;
    private bool isMoving;
    private Vector3 startPoint;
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
        startPoint = cachedTr.position;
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

        Vector3 endPos = new Vector3(endpoint.localPosition.x, cachedTr.localPosition.y, cachedTr.localPosition.z);

        while (shouldMove)
        {
            if (paused)
                yield return null;

            cachedTr.localPosition = Vector3.MoveTowards(cachedTr.localPosition, endPos, velocity * Time.deltaTime);

            if ((endPos - cachedTr.localPosition).sqrMagnitude < distThresh)
            {
                shouldMove = false;
            }

            yield return null;
        }

        isMoving = false;
        onMoveFinished?.Invoke();
    }

    public void StartMovement()
    {
        if(isMoving)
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

    public void Activate()
    {
        activated = true;
        StartMovement();
    }

    public void Deactivate()
    {
        activated = false;
        StopMovement();
        cachedTr.position = startPoint;
    }

    public void Pause()
    {
        paused = true;
    }

    public void Resume()
    {
        paused = false;
        if (!activated)
            Activate();
    }

}
