using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class ResourceProductionFeature : CellFeature
{
    ResourceProductionProfile resourceProfile;

    int timeCount;
    int sourceQuantity;

    public ResourceProductionFeature(ResourceProductionProfile resourceProfile, int sourceQuantity)
    {
        this.resourceProfile = resourceProfile;
        this.sourceQuantity = sourceQuantity;
    }

    public override void ApplyFeature(HexCell cell)
    {
        throw new System.NotImplementedException();
    }

    private void OnProgress()
    {
        timeCount++;

        if (timeCount >= resourceProfile.BaseProductionTime && !resourceProfile.requiresAgent /* ||AgentPresent() */)
        {
            sourceQuantity += resourceProfile.productionQuantity;
        }
    }

    private void ResrouceCollected()
    {
        sourceQuantity--;

        if (sourceQuantity <= 0 && resourceProfile.removeOnDepletion)
        {
            //remove feature and associated features
        }
    }
}
