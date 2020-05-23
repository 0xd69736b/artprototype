using System.Collections;
using System.Collections.Generic;
using maxstAR;
using UnityEngine;

public class BaseCustomImageTrackableBehaviour : AbstractImageTrackableBehaviour
{
    [SerializeField]
    protected GameObject childRoot;

    public override void OnTrackSuccess(string id, string name, Matrix4x4 poseMatrix)
    {
        childRoot.SetActive(true);

        transform.position = MatrixUtils.PositionFromMatrix(poseMatrix);
        transform.rotation = MatrixUtils.QuaternionFromMatrix(poseMatrix);
    }

    public override void OnTrackFail()
    {
        childRoot.SetActive(false);
    }
}
