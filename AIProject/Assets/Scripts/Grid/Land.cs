using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using UnityEngine;

//store and update information about what is present on this piece of land (e.g. resource, navigability, fertility, building present)
public class Land : HexCell
{
    [SerializeField] private float fertility;
    [SerializeField] public float Fertility { get { return fertility; } private set { fertility = value; } }
    [SerializeField] public float StoneAbundance { get; private set; }
    [SerializeField] public float ForageableAbundance { get; private set; }
    [SerializeField] public bool IsFarmland { get; private set; }

    [Header("References")]
    [SerializeField] private MeshRenderer woodedMesh;
    [SerializeField] private MeshRenderer[] obstacleMeshes;
    [SerializeField] private GameObject farmAddOn;
    [SerializeField] private MeshRenderer farmLandMesh;
    [SerializeField] private MeshRenderer farmBuildingMesh;
    [SerializeField] private GameObject mineAddOn;
    [SerializeField] private MeshRenderer[] mineSpentMeshes;
    [SerializeField] private MeshRenderer[] houseMeshes;

    public override float H => h * ((GetIsWooded() || IsFarmland)? 3f : 1);
    public override float F => g + H;

    public void SetFertility(float newFertility)
    {
        Fertility = newFertility;
    }

    public void SetStoneAbundance(float newAbundance)
    {
        StoneAbundance = newAbundance;
    }

    public void ForageableAbundanceSet(float newAbundance)
    {
        ForageableAbundance = newAbundance;
    }

    public void UpdateIsWooded(bool _isWooded)
    {
        if (woodedMesh)
        {
            if (_isWooded)
            {
                woodedMesh.transform.rotation = Quaternion.Euler(woodedMesh.transform.rotation.x, Random.Range(0f, 360f), woodedMesh.transform.rotation.z);
            }

            woodedMesh.enabled = _isWooded;
        }

        if (_isWooded)
        {
            resources = new Dictionary<ResourceType, int> { { ResourceType.Food, 0 }, { ResourceType.Wood, 5 } };
        }
        else
        {
            fertility = 0f;
            resources = new Dictionary<ResourceType, int> { };
        }

        UpdateMesh(noResourceMesh);
    }

    public override bool BuildBlocked()
    {
        return (base.BuildBlocked() || IsFarmland);
    }

    public bool GetIsWooded()
    {
        return resources.Keys.Contains(ResourceType.Wood);
    }

    public override void AddObstacle()
    {
        base.AddObstacle();
        if (obstacleMeshes.Length > 0 )
        {
            MeshRenderer activeMesh = obstacleMeshes[Random.Range(0, obstacleMeshes.Length)];
            activeMesh.enabled = true;
            activeMesh.transform.rotation = Quaternion.Euler(activeMesh.transform.rotation.x, Random.Range(0f, 360f), activeMesh.transform.rotation.z);
        }
    }

    public void PlaceFarm()
    {
        UpdateIsWooded(false);
        farmAddOn.SetActive(true);
        farmBuildingMesh.gameObject.SetActive(true);
        containsBuilding = true;
        containsObstacle = true;
        SetUpResources(new Dictionary<ResourceType, int>() { });
        Fertility = 0f;
    }

    public void PlaceFarmLand()
    {
        if (!CheckNavigable()) return;
        UpdateIsWooded(false);
        IsFarmland = true;
        farmAddOn.SetActive(true);
        farmLandMesh.enabled = true;
        fertility = 1f;
    }

    public void PlaceMine(int stoneQuantity)
    {
        UpdateIsWooded(false);
        mineAddOn.SetActive(true);
        containsBuilding = true;
        SetUpResources(new Dictionary<ResourceType, int> { { ResourceType.Stone, stoneQuantity } });
        Fertility = 0f;
        StoneAbundance = 0f;
    }

    public void MineSpent()
    {
        foreach(MeshRenderer mesh in mineSpentMeshes)
            mesh.enabled = true;
    }

    public void PlaceHouse()
    {
        UpdateIsWooded(false);
        containsBuilding = true;

        isTrackingAgents = true;

        restRating = 3;
        restCapacity = 3;
        heatRating = 2;
        Fertility = 0;
        SetUpResources(new Dictionary<ResourceType, int>());

        houseMeshes[0].enabled = true;
    }

    public void UpgradeHouse()
    {
        restRating = 5;
        restCapacity = 6;
        heatRating = 4;

        houseMeshes[0].enabled = false;
        houseMeshes[1].enabled = true;
    }

    public bool IsHouseUpgraded()
    {
        return houseMeshes[1].enabled;
    }

    public override void UpdateResource(ResourceType resourceType, int change)
    {
        base.UpdateResource(resourceType, change);

        if (IsFarmland)
        {
            farmLandMesh.enabled = resources.GetValueOrDefault(resourceType) > 0;
        }
    }
}
