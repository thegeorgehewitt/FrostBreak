using UnityEngine;

[CreateAssetMenu(fileName = "Data", menuName = "ScriptableObjects/BuildingRequirement", order = 1)]
public class ResourcesForBuilding : ScriptableObject
{
    public int requriedWood;
    public int requriedStone;
}
