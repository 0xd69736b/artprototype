using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveOnCurve : MonoBehaviour
{
    [SerializeField]
    private float velocity;
    [SerializeField]
    private Transform endpoint;
    [SerializeField]
    private float delayBeforeMove;
    [SerializeField]
    private float distThresh;

    [SerializeField] private AnimationCurve moveShiftCurve;

    [SerializeField] private bool RotateTowardsDir;

    private Transform cachedTr;
    private Coroutine moveRoutine;
    private bool isMoving;
    private float totalDistSqr;
    private Vector3 startPos;
    private Quaternion startRot;
    private bool activated;
    private Vector3 localEndPos;

    private Action onMoveFinished;
    public void SetOnMoveFinishedCallback(Action callback)
    {
        onMoveFinished = callback;
    }

    private void Awake()
    {
        cachedTr = transform;
        startPos = cachedTr.localPosition;
        startRot = cachedTr.localRotation;
        localEndPos = cachedTr.parent.InverseTransformPoint(endpoint.position);
        totalDistSqr = (localEndPos - startPos).sqrMagnitude;
#if UNITY_EDITOR
        Debug.LogWarningFormat("LocalEndPos: {0}, totalDistSqr: {1}", localEndPos, totalDistSqr);
#endif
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
            Vector3 currentDist = localEndPos - cachedTr.localPosition;
            float distToEnd = currentDist.sqrMagnitude;

            if (distToEnd < distThresh)
            {
                shouldMove = false;
                yield return null;
            }

            float relatProgress = 1 - distToEnd / totalDistSqr;

            Vector3 dir = currentDist.normalized;
            Vector3 dirShift = Vector3.up * moveShiftCurve.Evaluate(relatProgress);
            dir += dirShift;
            if (RotateTowardsDir)
            {
                float zAngle = dir.x * 360;
                if (relatProgress >= 0.6f)
                {
                    zAngle = -180;
                }
                cachedTr.localRotation = Quaternion.Lerp(cachedTr.localRotation, Quaternion.Euler(0, 0, zAngle), Time.deltaTime);
            }

            cachedTr.localPosition += dir * velocity * Time.deltaTime;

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
        cachedTr.localPosition = startPos;
        cachedTr.localRotation = startRot;
    }

    public void Activate()
    {
        activated = true;
        StartMovement();
    }
}
