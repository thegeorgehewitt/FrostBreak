using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

// agent will follow along a spline when one is assigned
public class FollowPath : MonoBehaviour
{
    private BezierSpline spline;
    [SerializeField] private float duration;
    private float elapsedTime;
    private float progress;

    // if spline is assigned, move along
    void Update()
    {
        if (spline == null) { return; }

        elapsedTime += Time.deltaTime;
        progress = Mathf.Clamp01(elapsedTime / (duration * spline.GetLength()));

        transform.position = spline.GetPoint(progress);
        transform.LookAt(transform.position + spline.GetDirection(progress));

        if (progress == 1) { Reset(); }
    }

    // when complete/stopped, remove spline and reset time
    public void Reset()
    {
        elapsedTime = 0;
        spline = null;
    }

    public void SetSpline(BezierSpline spline)
    {
        this.spline = spline;
    }
}