using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimatorControl : MonoBehaviour
{
    [SerializeField] private Animator animator;

    private float normalSpeed;

    public Animator Animator
    {
        get { return animator; }
    }

    public void Init()
    {
        normalSpeed = animator.speed;
    }

    public void Resume()
    {
        animator.speed = normalSpeed;
    }

    public void Pause()
    {
        normalSpeed = animator.speed;
        animator.speed = 0;
    }

    
}
