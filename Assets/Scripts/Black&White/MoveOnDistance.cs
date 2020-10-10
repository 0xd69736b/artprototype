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

    private void Awake()
    {
        cachedTr = transform;
        startpoint = cachedTr.position;
        endpoint = cachedTr.position + dir * (distance - distThresh);
    }

    private void OnEnable()
    {
        Activate();
    }

    private void OnDisable()
    {
        Deactivate();
    }

    private IEnumerator Movement()
    {
        yield return new WaitForSeconds(delayBeforeMove);
        bool shouldMove = true;

        while (shouldMove)
        {
            float distToEnd = (endpoint - cachedTr.position).sqrMagnitude;

            if (distToEnd < distThresh)
            {
                shouldMove = false;
                yield return null;
            }

            cachedTr.position = Vector3.MoveTowards(cachedTr.position, endpoint, velocity * Time.deltaTime);

            yield return null;
        }

        isMoving = false;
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


    private void Deactivate()
    {
        StopMovement();
        cachedTr.position = startpoint;
    }

    private void Activate()
    {
        if (distance < float.Epsilon)
            return;
        StartMovement();
    }

}
