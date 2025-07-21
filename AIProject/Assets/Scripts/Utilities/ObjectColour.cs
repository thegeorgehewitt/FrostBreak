using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectColour : MonoBehaviour
{
    [SerializeField] private MeshFilter filter;
    [SerializeField] private Mesh greenMesh;
    [SerializeField] private Mesh yellowMesh;
    [SerializeField] private Mesh blueMesh;
    [SerializeField] private Mesh redMesh;

    public void Intialise(VillageColour colour)
    {
        switch (colour)
        {
            case VillageColour.Red:
                filter.mesh = redMesh; break;
            case VillageColour.Green:
                filter.mesh = greenMesh; break;
            case VillageColour.Yellow:
                filter.mesh = yellowMesh; break;
            case VillageColour.Blue:
                filter.mesh = blueMesh; break;
            default: break;
        }
    }
}

public enum VillageColour
{ 
    Blue,
    Red,
    Green,
    Yellow
}
