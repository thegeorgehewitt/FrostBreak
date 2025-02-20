using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class CellFeature : MonoBehaviour
{
    public abstract void ApplyFeature(HexCell cell);
}
