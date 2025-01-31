using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Scriptable Objects/Grid Profile")]
public class HexCellProfile : ScriptableObject
{
    [Header("Basic Cell")]
    public CellType cellType;
    public bool walkable;
    public bool obstructed;

    [Header("Wooded Cell")]
    public bool wooded;
    public int woodQuantity;
    public int forageQuantity;

    [Header("Minable Cell")]
    public bool mineable;
    public int stoneQuantity;

    [Header("Spreadable Cell")]
    public bool spreads;
    public int requiredToSpread;
    
}

public enum CellType
{
    Land,
    Farm,
    Forest,
    Hill,
    Coast,
    River,
    Ocean,
    Campfire
}
