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

    private void Awake()
    {
        cachedTr = transform;
        startPoint = cachedTr.position;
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
        Vector3 endPos = new Vector3(endpoint.position.x, cachedTr.position.y, cachedTr.position.z);

        while (shouldMove)
        {
            cachedTr.position = Vector3.MoveTowards(cachedTr.position, endPos, velocity * Time.deltaTime);

            if ((endpoint.position - cachedTr.position).sqrMagnitude < distThresh)
            {
                shouldMove = false;
            }

            yield return null;
        }

        isMoving = false;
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

    private void Activate()
    {
        StartMovement();
    }

    private void Deactivate()
    {
        StopMovement();
        cachedTr.position = startPoint;
    }



}
