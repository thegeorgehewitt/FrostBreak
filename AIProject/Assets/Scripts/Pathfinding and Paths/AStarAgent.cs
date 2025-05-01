
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class AStarAgent : MonoBehaviour
{
    [Header("Pathfinding")]
    [SerializeField] private BezierSpline spline;
    private FollowPath followPath;
    [SerializeField] private List<HexCell> finalPath;
    [SerializeField] private HexCell start;
    [SerializeField] private HexCell end;
    [SerializeField] private LayerMask groundLayer;

    public UnityEvent OnNavigationComplete;


    #region Set Up

    private void Awake()
    {
        followPath = GetComponent<FollowPath>();
    }

    public void Initialise(BezierSpline spline)
    {
        this.spline = spline;
    }

    #endregion

    #region pathfinding and location

    // return cell at agent's location
    public HexCell GetCellAtLocation()
    {
        Vector3 startPos = this.transform.position + (Vector3.up * 0.5f);
        Vector3 endPos = this.transform.position - Vector3.up;
        // added allowence to start position as was too close to detect
        if (Physics.Linecast(this.transform.position + (Vector3.up * 0.5f), this.transform.position - Vector3.up, out RaycastHit hitInfo, groundLayer))
        {
            hitInfo.collider.gameObject.TryGetComponent<HexCell>(out HexCell cell);
            return cell;
        }

        return null;
    }

    // find path, change meshes of cells, move agent along
    public bool GoTo(HexCell end)
    {
        #region Check Preconditions
        if (spline == null) { return false; } // if no spline ref , cancel
        if (followPath == null) { return false; } // if no follow path component, cancel
        #endregion

        #region Check Start/End Valid
        start = GetCellAtLocation();
        if (start == null) { return false; } // if cannot find cell at agent location, cancel
        if (end == null) { return false; } // if there is no valid end, cancel
        if (start == end) { return false; } // if already at end, complete
        #endregion

        #region Get Path and Check Valid
        finalPath = AStar.FindPath(start, end);
        if (finalPath == null) { return false; } // path couldn't be calculated, cancel
        #endregion

        #region Create Spline
        spline.Reset();

        spline.SetControlPoint(0, this.transform.position);
        spline.SetControlPoint(1, this.transform.position);
        spline.SetControlPoint(2, finalPath[1].transform.position);
        spline.SetControlPoint(3, finalPath[1].transform.position);
        for (int i = 2; i < finalPath.Count; i++)
        {
            spline.AddCurve(finalPath[i].transform.position);
        }
        #endregion

        PrepareSpline();
        //target = end;

        followPath.SetSpline(spline);

        return true;
    }

    public void PrepareSpline()
    {
        // reset value and assign this spline
        followPath.ClearSpline();
        //target = null;
    }

    //public HexCell GetTarget()
    //{
    //    return target;
    //}

    public bool NavigationEmpty()
    {
        return followPath.NavigationEmpty();
    }

    public void ResetPathfinding()
    {
        followPath.ClearSpline();
        finalPath = null;
    }


    #endregion

    public BezierSpline GetSpline()
    {
        return spline;
    }
}