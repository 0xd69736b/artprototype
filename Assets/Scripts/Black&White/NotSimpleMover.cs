using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NotSimpleMover : MonoBehaviour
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

    private Transform cachedTr;
    private Coroutine moveRoutine;
    private bool isMoving;
    private float totalDistSqr;

    private void Awake()
    {
        cachedTr = transform;
    }

    private void Start()
    {
        //totalDistSqr = (endpoint.position - cachedTr.position).sqrMagnitude - distThresh;
        totalDistSqr = endpoint.position.x - cachedTr.position.x - distThresh;
        StartMovement();
    }

    private IEnumerator Movement()
    {
        yield return new WaitForSeconds(delayBeforeMove);
        bool shouldMove = true;

        while (shouldMove)
        {
            float distToEnd = endpoint.position.x - cachedTr.position.x;

            if (distToEnd < distThresh)
            {
                shouldMove = false;
                yield return null;
            }

            //Vector3 dir = (endpoint.position - cachedTr.position).normalized;
            Vector3 dir = Vector3.right;
            Vector3 dirShift = Vector3.up * moveShiftCurve.Evaluate(1 - distToEnd/ totalDistSqr);
            dir += dirShift;
            cachedTr.position += dir * velocity * Time.deltaTime;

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
}
