using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEditor;
using UnityEngine;

// agent will follow along a spline when one is assigned
public class FollowPath : MonoBehaviour
{
    private BezierSpline spline;
    [SerializeField] private float tileDuration;
    private float elapsedTime = 0;
    private float progress;
    private float speed;
    Animator animator;

    private void Start()
    {
        animator = GetComponent<Animator>();
    }

    // if spline is assigned, move along
    void Update()
    {
        if (spline == null)
        {
            animator.SetFloat("Speed", 0);
            return;
        }

        elapsedTime += Time.deltaTime;
        progress = Mathf.Clamp01(elapsedTime / (tileDuration * spline.GetLength() / 3) /* since the duration should be longer for longer paths */);

        Vector3 startingPos = transform.position;
        transform.position = spline.GetPoint(progress);
        transform.LookAt(transform.position + spline.GetDirection(progress));

        // for animation purposes
        speed = (startingPos - transform.position).magnitude / Time.deltaTime;
        animator.SetFloat("Speed", speed);

        if (progress == 1) { ClearSpline(); }
    }

    // when complete/stopped, remove spline and reset time
    public void ClearSpline()
    {
        elapsedTime = 0;
        spline = null;
    }

    public void SetSpline(BezierSpline spline)
    {
        this.spline = spline;
    }

    public bool NavigationEmpty()
    {
        return spline == null && elapsedTime == 0f;
    }
}