using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rotator : MonoBehaviour
{
    [SerializeField] private Vector3 angleVelocity;
    [SerializeField] private Vector3 targetAngle;
    [SerializeField] private float delayBeforeRotate;
    [SerializeField] private float distThresh;

    private Transform cachedTr;
    private Coroutine rotateRoutine;
    private bool isRotating;

    private void Awake()
    {
        cachedTr = transform;
    }

    private void Start()
    {
        StartRotation();
    }

    private IEnumerator Rotation()
    {
        yield return new WaitForSeconds(delayBeforeRotate);
        bool shouldRotate = true;

        while (shouldRotate)
        {
            cachedTr.Rotate(angleVelocity * Time.deltaTime);

            Vector3 currAngle = new Vector3((targetAngle.x - cachedTr.localEulerAngles.x) % 360,
                                            (targetAngle.y - cachedTr.localEulerAngles.y) % 360,
                                            (targetAngle.z - cachedTr.localEulerAngles.z) % 360);

            if (currAngle.sqrMagnitude < distThresh)
            {
                shouldRotate = false;
            }

            yield return null;
        }

        isRotating = false;
    }

    public void StartRotation()
    {
        if (isRotating)
            return;

        rotateRoutine = StartCoroutine(Rotation());
        isRotating = true;
    }

    public void StopRotation()
    {
        if (rotateRoutine != null)
            StopCoroutine(rotateRoutine);

        isRotating = false;
    }

}
