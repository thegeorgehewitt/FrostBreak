using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;
using System;

public class BezierSpline : MonoBehaviour
{
    // record all points
    [SerializeField] private Vector3[] points;
    // record mode for each section (centre point and two controls)
    [SerializeField] ControlPointMode[] modes;

    #region spline setup/control

    // add new central point and conrtol points
    public void AddCurve(Vector3 nextPoint)
    {
        Array.Resize(ref points, points.Length + 3);

        Vector3 controlDirection = ((nextPoint - points[points.Length - 4]).normalized / 2 + (nextPoint));

        points[points.Length - 3] = points[points.Length - 4] + (nextPoint - points[points.Length - 4]).normalized;
        points[points.Length - 2] = nextPoint;
        points[points.Length - 1] = nextPoint;


        Array.Resize(ref modes, modes.Length + 1);
        modes[modes.Length - 1] = modes[modes.Length - 2];

        EnforceMode(points.Length - 3);
    }
    
    // set spline points outside script
    public void SetControlPoint(int index, Vector3 point)
    {
        //// updates control points to follow centre point (WORKS IN EDITOR BUT IMPACTS GENERATED SPLINE)
        //if (index % 3 == 0) // is a curve point (not control)
        //{
        //    if (index > 0) // is not the first
        //    {
        //        points[index - 1] += point - points[index]; // previous point is moved by change in moved point
        //    }
        //    if (index + 1 < points.Length) // is not last point (there's no second control)
        //    {
        //        points[index + 1] += point - points[index]; // previous point is moved by change in moved point
        //    }
        //}

        points[index] = point;
        EnforceMode(index);
    }

    // move a point if it's mirrored point moves
    private void EnforceMode(int index)
    {
        int modeIndex = (index + 1) / 3;
        ControlPointMode mode = modes[modeIndex];
        if (/*mode == ControlPointMode.Free ||*/ modeIndex == 0 || modeIndex == modes.Length - 1)
        {
            return;
        }

        int middleIndex = modeIndex * 3; // equals curve point
        int fixedIndex;
        int enforcedIndex;

        if (index <= middleIndex) // therefor first control
        {
            fixedIndex = middleIndex - 1;
            enforcedIndex = middleIndex + 1;
        }
        else // therefor second control point
        {
            fixedIndex = middleIndex + 1;
            enforcedIndex = middleIndex - 1;
        }

        Vector3 middle = points[middleIndex];
        Vector3 enforcedLocation = middle - points[fixedIndex];

        points[enforcedIndex] = middle + enforcedLocation;
    }

    public void Reset()
    {
        points = new Vector3[]
        {
            new Vector3 (1.0f, 0.0f, 0.0f),
            new Vector3 (2.0f, 0.0f, 0.0f),
            new Vector3 (3.0f, 0.0f, 0.0f),
            new Vector3 (4.0f, 0.0f, 0.0f)
        };

        modes = new ControlPointMode[] { ControlPointMode.Controlled, ControlPointMode.Controlled };
    }

    #endregion

    #region access data for point

    public Vector3 GetPoint(float t)
    {
        int i;
        if (t >= 1f)
        {
            t = 1f;
            i = points.Length - 4;
        }
        else
        {
            t = Mathf.Clamp01(t) * CurveCount;
            i = (int)t;
            t -= i;
            i *= 3;
        }
        return transform.TransformPoint(Bezier.GetPoint(points[i], points[i + 1], points[i + 2], points[i + 3], t));
    }

    // underutilised right now - used as normalised
    public Vector3 GetVelocity(float t)
    {
        int i;
        if (t >= 1f)
        {
            t = 1f;
            i = points.Length - 4;
        }
        else
        {
            t = Mathf.Clamp01(t) * CurveCount;
            i = (int)t;
            t -= i;
            i *= 3;
        }
        return transform.TransformPoint(Bezier.GetFirstDerivative(points[i], points[i + 1], points[i + 2], points[i + 3], t)) - transform.position;
    }

    public Vector3 GetDirection(float t)
    {
        return GetVelocity(t).normalized;
    }

    #endregion

    #region access data for spline

    public Vector3 GetControlPoint(int index)
    {
        return points[index];
    }

    public int ControlPointCount
    {
        get { return points.Length; }
    }
    
    public int CurveCount
    {
        get { return (points.Length - 1) / 3; } // indicates how many splines (sets of 3 points) there are
    }

    public ControlPointMode GetControlPointMode(int index)
    {
        return modes[(index + 1) / 3]; // get the mode array index index relating to the curve point (points and their control points share an index in the modes array) and return the value at idnex
    }

    // for changing control point mode (if a point is impacted by it's opposite)
    public void SetControlPointMode(int index, ControlPointMode mode)
    {
        modes[(index + 1) / 3] = mode;
        EnforceMode(index);
    }

    // getting number of points
    public int GetLength()
    {
        return points.Length;
    }

    #endregion
}
