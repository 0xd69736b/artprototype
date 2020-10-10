using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ANimatorActivator : MonoBehaviour
{
    [SerializeField] private Animator anim;
    [SerializeField] private string stateSwitcherName;
    [SerializeField] private int actState, deactState;
    [SerializeField] private float delayBeforeActivation;

    private int switcherHash;
    private Coroutine actionWithDelayRoutine;


    private void Awake()
    {
        switcherHash = Animator.StringToHash(stateSwitcherName);
    }

    private void OnEnable()
    {
        actionWithDelayRoutine = StartCoroutine(DoActionWithDelay(delayBeforeActivation, Activate));
    }

    private void OnDisable()
    {
        if(actionWithDelayRoutine != null)
            StopCoroutine(actionWithDelayRoutine);
        Deactivate();
    }

    private IEnumerator DoActionWithDelay(float delay, Action action)
    {
        yield return new WaitForSeconds(delay);

        action.Invoke();
    }

    private void Activate()
    {
        anim.SetInteger(switcherHash, actState);
    }

    private void Deactivate()
    {
        anim.SetInteger(switcherHash, deactState);
    }
}
