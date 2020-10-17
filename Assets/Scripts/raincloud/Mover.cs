using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.AccessControl;
using UnityEngine;
using Random = UnityEngine.Random;

public class Mover : MonoBehaviour
{
    [SerializeField]
    private Vector2 speedRange;
    [SerializeField]
    private Vector2 scaleRange;
    [SerializeField]
    private Transform start, end;
    [SerializeField]
    private Transform lBorder, rBorder;

    private Transform cachedTr;
    private Vector3 velocity;
    private bool paused;

    private Bounds dropBounds;
    private float lowBound;


    private void Awake()
    {
        cachedTr = transform;
        paused = false;
    }

    private void Start()
    {
        SetupBounds();
        PrepareForMove();
    }

    private void Update()
    {
        if(paused)
            return;

        Move(Time.deltaTime);
    }

    private void Move(float delta)
    {
        cachedTr.localPosition += velocity * delta;
        if(cachedTr.localPosition.y < lowBound)
        {
            PrepareForMove();
        }
    }

    private void PrepareForMove()
    {
        float speedValue = Random.Range(speedRange.x, speedRange.y);
        velocity = Vector3.down * speedValue;
        float startX = Random.Range(dropBounds.min.x, dropBounds.max.x);
        float scale = Random.Range(scaleRange.x, scaleRange.y);
        cachedTr.localPosition = new Vector3(startX, 0, 0);
        cachedTr.localScale = Vector3.one * scale;
    }

    public void Pause()
    {
        paused = true;
    }

    public void Resume()
    {
        paused = false;
    }

    private void SetupBounds()
    {
        dropBounds.Encapsulate(start.localPosition);
        dropBounds.Encapsulate(end.localPosition);
        dropBounds.Encapsulate(lBorder.localPosition);
        dropBounds.Encapsulate(rBorder.localPosition);
        lowBound = -dropBounds.size.y;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(dropBounds.center, dropBounds.size);
    }
}
