using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// NOT IN USE
//store and update information about what is present on this piece of land (e.g. resource, navigability, fertility, building present)
public class Land : HexCell
{
    [SerializeField] private float fertility;
    [SerializeField] public float Fertility { get { return fertility; } private set { fertility = value; } }
    [SerializeField] public float StoneAbundance { get; private set; }
    [SerializeField] public float ForageableAbundance { get; private set; }
    [SerializeField] public bool IsWooded { get; private set; }
    [SerializeField] private MeshRenderer woodedMesh;
    [SerializeField] private MeshRenderer[] obstacleMeshes;

    [SerializeField] public override float H => h * (IsWooded? 3f : 1);
    [SerializeField] public override float F => g + H;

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
        IsWooded = _isWooded;
        if (woodedMesh)
        {
            woodedMesh.enabled = IsWooded;
            if (IsWooded) woodedMesh.transform.rotation = Quaternion.Euler(woodedMesh.transform.rotation.x, Random.Range(0f,360f), woodedMesh.transform.rotation.z);
        }
    }

    public bool GetIsWooded()
    {
        return IsWooded;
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
}
