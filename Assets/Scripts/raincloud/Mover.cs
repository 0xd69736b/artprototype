using System.Collections;
using System.Collections.Generic;
using UnityEngine;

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


    private void Awake()
    {
        cachedTr = transform;
        paused = false;
    }

    private void Start()
    {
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
        cachedTr.Translate(velocity * delta);
        if(cachedTr.position.y < end.position.y)
        {
            PrepareForMove();
        }
    }

    private void PrepareForMove()
    {
        float speedValue = Random.Range(speedRange.x, speedRange.y);
        velocity = Vector3.down * speedValue;
        float startX = Random.Range(lBorder.position.x, rBorder.position.x);
        float scale = Random.Range(scaleRange.x, scaleRange.y);
        cachedTr.position = new Vector3(startX, start.position.y, start.position.z);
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
}
