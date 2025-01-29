using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// struct to handle hex cell coordinates
[System.Serializable]
public struct HexCoordinates
{
    [SerializeField]
    private int x, z; // inline allows reading from editor script using FindPropertyRelative

    public int X { get { return x; } }
    public int Z { get { return z; } }

    public int Y
    {
        get { return -X - Z; }
    }

    public HexCoordinates (int x, int z)
    {
        this.x = x;
        this.z = z;
    }

    // provide coordinates with offset calculation reversed
    public static HexCoordinates FromOffsetCoordinates (int x, int z)
    {
        return new HexCoordinates (x - z/2, z); // undo effect of offset on coordinates
    }

    // return coordinates in vecotr form
    public Vector3 GetCoordinatesVec()
    {
        return new Vector3 (X, Y, Z);
    }

    // GUI Purposes
    public override string ToString()
    {
        return "(" + X.ToString() + "," + Y.ToString() + "," + Z.ToString() + ")";
    }
    public string ToStringOnSeperateLines()
    {
        return X.ToString() + "\n" + Y.ToString() + "\n" + Z.ToString();
    }
}
