using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;

public class StateMachineTransitor : StateMachineBehaviour
{
    [SerializeField] private string stateName, prevStateName;
    [SerializeField] private int stateOccurTimes;
    [SerializeField] private string paramName;
    [SerializeField] private int paramValueToTransit;
    [SerializeField] private int paramLoopValue;

    private int stateNameHash, paramHash, prevStateNameHash;
    private int stateOccuredTimes;

    private void Awake()
    {
        Debug.Log("Awake");
        stateNameHash = Animator.StringToHash(stateName);
        paramHash = Animator.StringToHash(paramName);
        prevStateNameHash = Animator.StringToHash(prevStateName);
        stateOccuredTimes = 0;
    }

    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (stateInfo.shortNameHash == prevStateNameHash && animator.GetInteger(paramHash) != paramLoopValue)
        {
            animator.SetInteger(paramHash, paramLoopValue);
        }
    }

    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (stateInfo.shortNameHash == stateNameHash)
        {
            ++stateOccuredTimes;
            if (stateOccuredTimes >= stateOccurTimes)
            {
                animator.SetInteger(paramHash, paramValueToTransit);
                //return;
            }
        }
        else if (stateInfo.shortNameHash == prevStateNameHash)
        {
            stateOccuredTimes = 0;
        }
    }

}
