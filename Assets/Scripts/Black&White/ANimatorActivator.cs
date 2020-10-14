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
    private bool activated;

    private void Awake()
    {
        switcherHash = Animator.StringToHash(stateSwitcherName);
        activated = false;
    }

    //private void OnEnable()
    //{
    //    DoActivation();
    //}

    //private void OnDisable()
    //{
    //    DoDeactivation();
    //}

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

    public void DoActivation()
    {
        if(activated)
            return;

        activated = true;
        actionWithDelayRoutine = StartCoroutine(DoActionWithDelay(delayBeforeActivation, Activate));
    }

    public void DoDeactivation()
    {
        activated = false;
        if (actionWithDelayRoutine != null)
            StopCoroutine(actionWithDelayRoutine);
        Deactivate();
    }
}
