using System.Collections;
using System.Collections.Generic;
using maxstAR;
using UnityEditor;
#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif
using UnityEngine;

public class AnimatedCustomImageTrackableBehaviour : AbstractImageTrackableBehaviour
{
    //[SerializeField]
    //protected GameObject childRoot;

    [SerializeField]
    protected ArObject arObject;

    public bool IsActive { get; private set; }
    private bool wasActive;

    public void Init()
    {
        arObject.Init();
    }

    public override void OnTrackSuccess(string id, string name, Matrix4x4 poseMatrix)
    {
        transform.position = MatrixUtils.PositionFromMatrix(poseMatrix);
        transform.rotation = MatrixUtils.QuaternionFromMatrix(poseMatrix);

        if (IsActive && wasActive)
            return;

        IsActive = true;

        if (!wasActive)
        {
            wasActive = true;
            arObject.Show();
        }
    }

    public override void OnTrackFail()
    {
        if (!IsActive && !wasActive)
            return;

        IsActive = false;

        if (wasActive)
        {
            wasActive = false;
            arObject.Hide();
        }
    }

}

#if UNITY_EDITOR
[CustomEditor(typeof(AnimatedCustomImageTrackableBehaviour))]
public class AnimatedCustomImageTrackableBehaviourEditor : Editor
{
    private AnimatedCustomImageTrackableBehaviour trackableBehaviour;
    private SerializedProperty /*childRootSP,*/ arObjectSP;

    public void OnEnable()
    {
        if (PrefabUtility.GetPrefabType(target) == PrefabType.Prefab)
        {
            return;
        }

        trackableBehaviour = (AnimatedCustomImageTrackableBehaviour)target;

        //childRootSP = serializedObject.FindProperty("childRoot");
        arObjectSP = serializedObject.FindProperty("arObject");
    }

    public override void OnInspectorGUI()
    {
        if (PrefabUtility.GetPrefabType(target) == PrefabType.Prefab)
        {
            return;
        }

        bool isDirty = false;



        EditorGUILayout.Separator();

        StorageType oldType = trackableBehaviour.StorageType;
        StorageType newType = (StorageType)EditorGUILayout.EnumPopup("Storage type", trackableBehaviour.StorageType);

        if (oldType != newType)
        {
            trackableBehaviour.StorageType = newType;
            isDirty = true;
        }

        UnityEngine.Object oldDataObject = trackableBehaviour.TrackerDataFileObject;

        if (trackableBehaviour.StorageType == StorageType.StreamingAssets)
        {
            EditorGUILayout.HelpBox("Just drag&drop a *.2dmap file with tracking data from your project view here", MessageType.Info);
            EditorGUILayout.Separator();

            UnityEngine.Object newDataObject = EditorGUILayout.ObjectField(trackableBehaviour.TrackerDataFileObject,
                typeof(UnityEngine.Object), true);

            if (oldDataObject != newDataObject)
            {
                string trackerDataFileName = AssetDatabase.GetAssetPath(newDataObject);
                if (!trackerDataFileName.EndsWith(".2dmap"))
                {
                    Debug.Log("trackerDataFileName: " + trackerDataFileName);
                    Debug.LogError("It's not proper tracker data file!!. File's extension should be .2dmap");
                }
                else
                {
                    trackableBehaviour.TrackerDataFileName =
                        trackerDataFileName.Replace("Assets/StreamingAssets/", "");
                    trackableBehaviour.TrackerDataFileObject = newDataObject;
                    isDirty = true;
                }
            }

            if (oldDataObject != null)
            {
                EditorGUILayout.Separator();

                EditorGUILayout.LabelField("Width : ", trackableBehaviour.TargetWidth.ToString());
                EditorGUILayout.LabelField("Height : ", trackableBehaviour.TargetHeight.ToString());
            }
        }

        //EditorGUILayout.PropertyField(childRootSP);
        EditorGUILayout.PropertyField(arObjectSP);
        serializedObject.ApplyModifiedProperties();

        if (GUI.changed && isDirty)
        {
            EditorUtility.SetDirty(trackableBehaviour);
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            //maxstAR.SceneManager.Instance.SceneUpdated();
        }
    }
}
#endif
