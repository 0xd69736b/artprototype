using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrackableAnimatorController : MonoBehaviour
{
    [SerializeField]
    private Animator[] animators;
    [SerializeField]
    private string stateParamName;
    [SerializeField]
    private int activateState, deactivateState;

    private int stateHash;

    private void Awake()
    {
        stateHash = Animator.StringToHash(stateParamName);
    }

    public void Activate()
    {
        SetAnimatorsIntParam(stateHash, activateState);
    }

    public void Deactivate()
    {
        SetAnimatorsIntParam(stateHash, deactivateState);
    }

    public void Activate(int stateValue)
    {
        SetAnimatorsIntParam(stateHash, stateValue);
    }

    private void SetAnimatorsIntParam(int paramHash, int value)
    {
        for (int i = 0; i < animators.Length; ++i)
        {
            animators[i].SetInteger(paramHash, value);
        }
    }


}
