using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SlideshowUpdater : MonoBehaviour
{
    [SerializeField] private Slider slideshowSlider;
    [SerializeField] private SlideShow slideShow;
    [SerializeField] private Text slideshowShowTime;

    private void Awake()
    {
        slideshowSlider.onValueChanged.AddListener(OnValueChanged);
    }

    private void Start()
    {
        slideshowSlider.value = slideShow.showDuration;
        slideshowShowTime.text = string.Format("Show time: {0}", slideShow.showDuration.ToString("F2"));
    }

    private void OnValueChanged(float value)
    {
        slideShow.SetDuration(value);
        slideshowShowTime.text = string.Format("Show time: {0}", value.ToString("F2"));
    }


}
