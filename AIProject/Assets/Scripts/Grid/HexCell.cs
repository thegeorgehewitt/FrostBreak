using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

// base hex cell class
public class HexCell : MonoBehaviour
{
    public HexCellProfile cellProfile;

    // variables relating to pathfinding
    [Header("Pathfinding")]
    [SerializeField] protected HexCoordinates coordinates;
    [SerializeField] public int g;
    [SerializeField] public float h;
    [SerializeField] public virtual float H => h;
    [SerializeField] public virtual float F => g + h;
    [SerializeField] private bool containsObstacle;

    // variables to track buidling present
    [Header("Buildings")]
    [SerializeField] private bool containsBuilding = false;
    [SerializeField] private bool isCampfire;

    // variables for resource and display of resource
    [Header("Resources")]
    [SerializeField] private int food;
    [SerializeField] private int wood;
    [SerializeField] private int stone;
    [SerializeField] public StorageDisplay store;
    [SerializeField] private Mesh foodMesh;
    [SerializeField] private Mesh noFoodMesh;

    #region setup

    public void Initialise()
    {
        if (isCampfire)
        {
            store = GetComponentInChildren<StorageDisplay>();
            return;
        }

        food = cellProfile.startingFood;
        wood = cellProfile.startingWood;
        stone = cellProfile.startingStone;
    }

    #endregion

    #region pathfinding

    // for allocating coordinates
    public void SetCoordinates(HexCoordinates _coordinates)
    {
        coordinates = _coordinates;
    }

    // fetching coordinates script
    public HexCoordinates GetCoordinates()
    {
        return coordinates;
    }

    // fetching cooardincates vector
    public Vector3 GetCoordinatesVec()
    {
        return coordinates.GetCoordinatesVec();
    }

    public void SetG(int g)
    {
        this.g = g;
    }

    public void SetH(int h)
    {
        this.h = h;
    }

    #endregion

    #region state

    public bool CheckNavigable()
    {
        return !containsBuilding && !containsObstacle;
    }

    public bool IsCampfire()
    {
        return isCampfire;
    }

    public void SetCampfire()
    {
        isCampfire = true;

        Initialise();
    }

    public virtual void AddObstacle()
    {
        containsObstacle = true;
    }

    public bool HasFood()
    {
        return food > 0;
    }

    // update food parameter and storage object visibility
    public void ChangeFood(int change)
    {
        if (food == 0 && change > 0)
        {
            food += change;
            UpdateMesh(foodMesh);
        }
        else if (food + change <= 0)
        {
            food = 0;
            UpdateMesh(noFoodMesh);
        }
        else
        {
            food += change;
        }
    }

    // change appearance
    public void UpdateMesh(Mesh mesh)
    {
        GetComponent<MeshFilter>().mesh = mesh;
    }

    public StorageDisplay GetStore()
    {
        return store;
    }

    #endregion
}
