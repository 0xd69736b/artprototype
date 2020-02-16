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
        for (int i = 0; i < animators.Length; ++i)
        {
            animators[i].SetInteger(stateHash, activateState);
        }
    }

    public void Deactivate()
    {
        for (int i = 0; i < animators.Length; ++i)
        {
            animators[i].SetInteger(stateHash, deactivateState);
        }
    }


}
