using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Scriptable Objects/Resource Handling Profile")]
public class ResourceProductionProfile : ScriptableObject
{
    public ResourceType resourceType;
    public float baseProductionTime;
    public float BaseProductionTime => Mathf.Max(baseProductionTime, 0.1f);
    public int productionQuantity;
    public bool requiresAgent;
    public bool removeOnDepletion;
}

public enum ResourceType
{
    Wood,
    Stone,
    Crop,
    Forageable
}
