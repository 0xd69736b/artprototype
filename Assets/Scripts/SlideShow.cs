using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlideShow : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;

    [SerializeField] private Sprite[] spritesToShow;

    public float showDuration { get; private set; }

    private int currentIndex = 0;
    private Coroutine timerRoutine = null;
    private string durationFieldName = "showDuration";
    private float innerTimer = 0;

    void OnEnable()
    {
        TimerTick();
        //StartSlideshow();
    }

    void OnDisable()
    {
        PlayerPrefs.SetFloat(durationFieldName, showDuration);
        //StopSlideshow();
    }

    void Awake()
    {
        showDuration = PlayerPrefs.GetFloat(durationFieldName, 1);
        currentIndex = 0;
        ChangeSprite();
    }

    void OnDestroy()
    {
        
    }

    //void Update()
    //{
    //    Timer(ShowNext);
    //}

    public void SetDuration(float duration)
    {
        showDuration = duration;
    }

    private void StartSlideshow()
    {
        timerRoutine = StartCoroutine(Timer(ShowNext));
    }

    private void StopSlideshow()
    {
        if(timerRoutine != null)
            StopCoroutine(timerRoutine);
    }

    private void TimerTick()
    {
        innerTimer += Time.deltaTime;
        if (innerTimer >= showDuration)
        {
            innerTimer = 0;
            ShowNext();
        }
    }

    private IEnumerator Timer(Action callback)
    {
        while (innerTimer < showDuration)
        {
            innerTimer += Time.deltaTime;
            yield return null;
        }

        innerTimer = 0;
        callback?.Invoke();
    }

    private void ShowNext()
    {
        //++currentIndex;
        currentIndex = ++currentIndex % spritesToShow.Length;
        ChangeSprite();
    }

    private void ChangeSprite()
    {
        spriteRenderer.sprite = spritesToShow[currentIndex];
    }


}
