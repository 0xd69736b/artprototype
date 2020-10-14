using System.Collections;
using System.Collections.Generic;
using maxstAR;
using UnityEngine;

public class AnimatedCustomImageTrackerController : ARBehaviour
{
    [SerializeField] protected TrackerManager.TrackingOption trackingOptinOption;
    [SerializeField] protected CameraBackgroundBehaviour cameraBackgroundBehaviour;
    [SerializeField] protected AnimatedCustomImageTrackableBehaviour[] imageTrackables;
    [SerializeField] protected CameraBackgroundBehaviour cameraBackground;
    [SerializeField] protected Transform mainCam;

    protected Dictionary<string, AnimatedCustomImageTrackableBehaviour> imageTrackablesMap = new Dictionary<string, AnimatedCustomImageTrackableBehaviour>();
    private Dictionary<string, AnimatedCustomImageTrackableBehaviour> activeTrackables = new Dictionary<string, AnimatedCustomImageTrackableBehaviour>();

    private void Start()
    {
        Initialize();
    }

    
    private void Initialize()
    {
        AndroidRuntimePermissions.Permission[] result = AndroidRuntimePermissions.RequestPermissions("android.permission.WRITE_EXTERNAL_STORAGE", "android.permission.CAMERA");
        if (result[0] == AndroidRuntimePermissions.Permission.Granted && result[1] == AndroidRuntimePermissions.Permission.Granted)
            Debug.Log("We have all the permissions!");
        else
            Debug.Log("Some permission(s) are not granted...");

        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 60;

        imageTrackablesMap.Clear();

        for (int i = 0; i < imageTrackables.Length; ++i)
        {
            imageTrackables[i].Init();
            imageTrackablesMap.Add(imageTrackables[i].TrackableName, imageTrackables[i]);
            AddTrackerData(imageTrackables[i]);
            Debug.LogFormat("Trackable add: " + imageTrackables[i].TrackableName);
        }

        TrackerManager.GetInstance().SetTrackingOption(trackingOptinOption);
        TrackerManager.GetInstance().StartTracker(TrackerManager.TRACKER_TYPE_IMAGE);


        StartCamera();

        // For see through smart glass setting
        if (ConfigurationScriptableObject.GetInstance().WearableType == WearableCalibration.WearableType.OpticalSeeThrough)
        {
            WearableManager.GetInstance().GetDeviceController().SetStereoMode(true);
            cameraBackground.gameObject.SetActive(false);
            WearableManager.GetInstance().GetCalibration().CreateWearableEye(mainCam);

            // BT-300 screen is splited in half size, but R-7 screen is doubled.
            if (WearableManager.GetInstance().GetDeviceController().IsSideBySideType() == true)
            {
                // Do something here. For example resize gui to fit ratio
            }
        }

        DisableAllTrackables();
    }

    protected void AddTrackerData(AbstractImageTrackableBehaviour trackable)
    {
        if (trackable.TrackerDataFileName.Length == 0)
        {
            return;
        }

        if (trackable.StorageType == StorageType.AbsolutePath)
        {
            TrackerManager.GetInstance().AddTrackerData(trackable.TrackerDataFileName);
            TrackerManager.GetInstance().LoadTrackerData();
        }
        else if (trackable.StorageType == StorageType.StreamingAssets)
        {
            if (Application.platform == RuntimePlatform.Android)
            {
                StartCoroutine(MaxstARUtil.ExtractAssets(trackable.TrackerDataFileName, (filePah) =>
                {
                    TrackerManager.GetInstance().AddTrackerData(filePah, false);
                    TrackerManager.GetInstance().LoadTrackerData();
                }));
            }
            else
            {
                TrackerManager.GetInstance().AddTrackerData(Application.streamingAssetsPath + "/" + trackable.TrackerDataFileName);
                TrackerManager.GetInstance().LoadTrackerData();
            }
        }
    }

    protected void DisableAllTrackables()
    {
        foreach (var trackable in imageTrackablesMap)
        {
            trackable.Value.OnTrackFail();
        }
    }

    protected void Update()
    {
        //DisableAllTrackables();

        TrackingState state = TrackerManager.GetInstance().UpdateTrackingState();

        if (state == null)
        {
            return;
        }

        cameraBackgroundBehaviour.UpdateCameraBackgroundImage(state);

        TrackingResult trackingResult = state.GetTrackingResult();

        CheckTrackables(trackingResult);

        //for (int i = 0; i < trackingResult.GetCount(); i++)
        //{
        //    Trackable trackable = trackingResult.GetTrackable(i);
        //    imageTrackablesMap[trackable.GetName()].OnTrackSuccess(
        //        trackable.GetId(), trackable.GetName(), trackable.GetPose());
        //}
    }


    private void CheckTrackables(TrackingResult trackingResult)
    {
        int trackedItems = trackingResult.GetCount();
        Trackable tracked = null;

        foreach (var trackable in imageTrackablesMap)
        {
            bool isTracked = false;
            int trackableIndex = -1;

            for (int i = 0; i < trackedItems; ++i)
            {
                tracked = trackingResult.GetTrackable(i);

                if(tracked.GetName().Equals(trackable.Key))
                {
                    isTracked = true;
                    break;
                }
            }

            if (!isTracked)
            {
                trackable.Value.OnTrackFail();
            }
            else
            {
                trackable.Value.OnTrackSuccess(tracked.GetId(), tracked.GetName(), tracked.GetPose());
            }
        }
    }


    public void SetNormalMode()
    {
        TrackerManager.GetInstance().SetTrackingOption(TrackerManager.TrackingOption.NORMAL_TRACKING);
    }

    public void SetExtendedMode()
    {
        TrackerManager.GetInstance().SetTrackingOption(TrackerManager.TrackingOption.EXTEND_TRACKING);
    }

    public void SetMultiMode()
    {
        TrackerManager.GetInstance().SetTrackingOption(TrackerManager.TrackingOption.MULTI_TRACKING);
    }

    protected void OnApplicationPause(bool pause)
    {
        if (pause)
        {
            TrackerManager.GetInstance().StopTracker();
            StopCamera();
        }
        else
        {
            StartCamera();
            TrackerManager.GetInstance().StartTracker(TrackerManager.TRACKER_TYPE_IMAGE);
        }
    }

    protected void OnDestroy()
    {
        imageTrackablesMap.Clear();
        TrackerManager.GetInstance().SetTrackingOption(TrackerManager.TrackingOption.NORMAL_TRACKING);
        TrackerManager.GetInstance().StopTracker();
        TrackerManager.GetInstance().DestroyTracker();
        StopCamera();
    }
}
