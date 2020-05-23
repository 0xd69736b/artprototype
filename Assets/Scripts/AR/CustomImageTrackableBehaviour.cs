using maxstAR;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CustomImageTrackableBehaviour : AbstractImageTrackableBehaviour
{
    [SerializeField]
    private GameObject childRoot;
    [SerializeField]
    private TrackableAnimatorController trackableAnimator;


    public override void OnTrackSuccess(string id, string name, Matrix4x4 poseMatrix)
    {
        childRoot.SetActive(true);

        trackableAnimator.Activate();

        transform.position = MatrixUtils.PositionFromMatrix(poseMatrix);
        transform.rotation = MatrixUtils.QuaternionFromMatrix(poseMatrix);
    }

    public override void OnTrackFail()
    {
        trackableAnimator.Deactivate();
        childRoot.SetActive(false);
    }

}
