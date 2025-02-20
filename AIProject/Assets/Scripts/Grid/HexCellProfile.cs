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

    [SerializeField] public List<CellFeature> features = new List<CellFeature>();

    //[Header("Wooded Cell")]
    //public bool wooded;
    //public int startingWood;

    //[Header("Minable Cell")]
    //public bool mineable;
    //public int startingStone;

    //[Header("Spreadable Cell")]
    //public bool spreads;
    //public int requiredToSpread;

    //[Header("Food Cell")]
    //public bool growsFood;
    //public int growTimeBase;
    //public int foodProduction;
    //public int startingFood;
    //public FoodType foodType;

}

public enum CellType
{
    Land,
    Farmland,
    Forest,
    Hill,
    Coast,
    River,
    Ocean,
    Campfire
}

public enum FoodType
{
    Forage,
    Crop
}
