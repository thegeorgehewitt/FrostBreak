using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

public class CampfireFeature : CellFeature
{
    Object prefab = AssetDatabase.LoadAssetAtPath("Assets/Prefabs/CampfireCellDisplay.prefab", typeof(GameObject));
    private StorageDisplay store;

    public override void ApplyFeature(HexCell cell)
    {
        Instantiate(prefab, this.transform);

        store = GetComponentInChildren<StorageDisplay>();
    }

    public StorageDisplay GetStore()
    {
        return store;
    }
}
