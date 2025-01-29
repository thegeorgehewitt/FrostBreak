using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// NOT IN USE
//store and update information about what is present on this piece of water (e.g. resource)
public class Water : HexCell
{
    [SerializeField] public float FishAbundance {  get; private set; }

    public void UpdateFishAbundance(float change)
    {
        FishAbundance += change;
    }
}
