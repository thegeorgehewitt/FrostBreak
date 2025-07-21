using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static CollectStoneStrategy;
using static CollectStoneStrategy.AssignWoodRoleStrategy;

public class GoapVillage : GoapAgent
{

    [Header("Resources")]
    [SerializeField] private ResourcesForBuilding resourceForFarm;
    [SerializeField] private ResourcesForBuilding resourceForMine;
    [SerializeField] private ResourcesForBuilding resourceForHouse;
    [SerializeField] private ResourcesForBuilding resourceForHouseUpgrade;
    private int farmQuantity = 0;
    private int houseQuantity = 0;
    private int HouseCapacity => villageManager.GetHouseCapacity();

    public override void Initialise(VillageManager villageManager)
    {
        this.villageManager = villageManager;

        base.Initialise();
    }

    protected override BeliefFactory SetupBeliefs()
    {
        BeliefFactory factory = base.SetupBeliefs();

        factory.AddBelief("Nothing", () => false);

        factory.AddBelief("ReachedTargetPopulation", () => villageManager.CurrentPopulation >= 30);

        factory.AddBelief("AllVillagersHoused", () => villageManager.CurrentPopulation <= HouseCapacity);
        //factory.AddBelief("SufficientFoodForGrowth", () => villageManager.CheckSufficientFoodForGrowth());

        factory.AddBelief("SufficientFoodStored", () => villageManager.CheckSufficientResource(ResourceType.Food));
        factory.AddBelief("SufficientWoodStored", () => villageManager.CheckSufficientResource(ResourceType.Wood));
        factory.AddBelief("SufficientStoneStored", () => villageManager.CheckSufficientResource(ResourceType.Stone));
        
        factory.AddBelief("SufficientWoodForFarm", () => !villageManager.CheckResourceMissing(resourceForFarm).Contains(ResourceType.Wood));
        factory.AddBelief("SufficientStoneForFarm", () => !villageManager.CheckResourceMissing(resourceForFarm).Contains(ResourceType.Stone));
        factory.AddBelief("SufficientWoodForMine", () => !villageManager.CheckResourceMissing(resourceForMine).Contains(ResourceType.Wood));
        factory.AddBelief("SufficientStoneForMine", () => !villageManager.CheckResourceMissing(resourceForMine).Contains(ResourceType.Stone));
        factory.AddBelief("SufficientWoodForHouse", () => !villageManager.CheckResourceMissing(resourceForHouse).Contains(ResourceType.Wood));
        factory.AddBelief("SufficientStoneForHouse", () => !villageManager.CheckResourceMissing(resourceForHouse).Contains(ResourceType.Stone));
        factory.AddBelief("SufficientWoodForHouseUpgrade", () => !villageManager.CheckResourceMissing(resourceForHouseUpgrade).Contains(ResourceType.Wood));
        factory.AddBelief("SufficientStoneForHouseUpgrade", () => !villageManager.CheckResourceMissing(resourceForHouseUpgrade).Contains(ResourceType.Stone));
        factory.AddBelief("HouseAvailableToUpgrade", () => villageManager.HouseToUpgrade() != null);

        factory.AddBelief("FoodCollectible", () => villageManager.GetGrid().FindClosestResource(villageManager.GetCampfire(), ResourceType.Food, villageManager) != null);
        factory.AddBelief("WoodCollectible", () => villageManager.GetGrid().FindClosestResource(villageManager.GetCampfire(), ResourceType.Wood, villageManager) != null);
        factory.AddBelief("StoneCollectible", () => villageManager.GetGrid().FindClosestResource(villageManager.GetCampfire(), ResourceType.Stone, villageManager) != null);

        factory.AddBelief("VillagerAvailable", () => villageManager.AvailableVillagers.Count > 0);

        factory.AddBelief("SufficientFoodProduction", () => villageManager.CurrentPopulation <= farmQuantity * 4);

        return factory;
    }

    protected override void SetupActions()
    {
        base.SetupActions();

        actions.Add(new AgentAction.Builder("Hold")
            .WithStrategy(new IdleStrategy(1f))
            .AddEffect(beliefs["Nothing"])
            .Build());

        actions.Add(new AgentAction.Builder("AddAgent")
            .WithStrategy(new AddAgentStrategy(villageManager))
            .AddPrecondition(beliefs["SufficientFoodStored"])
            .AddPrecondition(beliefs["AllVillagersHoused"])
            .AddPrecondition(beliefs["SufficientFoodProduction"])
            .AddEffect(beliefs["ReachedTargetPopulation"])
            .Build());
        
        actions.Add(new AgentAction.Builder("AddHouse")
            .WithStrategy(new AddHouseStrategy(villageManager, resourceForHouse))
            .AddPrecondition(beliefs["SufficientWoodForHouse"])
            .AddPrecondition(beliefs["SufficientStoneForHouse"])
            .AddEffect(beliefs["AllVillagersHoused"])
            .Build());

        actions.Add(new AgentAction.Builder("UpgradeHouse")
            .WithStrategy(new UpgradeHouseStrategy(villageManager, resourceForHouseUpgrade))
            .WithCost(0.9f)
            .AddPrecondition(beliefs["HouseAvailableToUpgrade"])
            .AddPrecondition(beliefs["SufficientWoodForHouseUpgrade"])
            .AddPrecondition(beliefs["SufficientStoneForHouseUpgrade"])
            .AddEffect(beliefs["AllVillagersHoused"])
            .Build());

        actions.Add(new AgentAction.Builder("AddFarm")
            .WithStrategy(new AddFarmStrategy(villageManager, resourceForFarm))
            .AddPrecondition(beliefs["SufficientWoodForFarm"])
            .AddPrecondition(beliefs["SufficientStoneForFarm"])
            .AddEffect(beliefs["SufficientFoodProduction"])
            .Build());

        actions.Add(new AgentAction.Builder("AddMine")
            .WithStrategy(new AddMineStrategy(villageManager, resourceForMine))
            .AddPrecondition(beliefs["SufficientWoodForMine"])
            .AddPrecondition(beliefs["SufficientStoneForMine"])
            .AddEffect(beliefs["StoneCollectible"])
            .Build());

        actions.Add(new AgentAction.Builder("CollectWood")
            .WithStrategy(new AssignWoodRoleStrategy(villageManager))
            .AddPrecondition(beliefs["WoodCollectible"])
            .AddPrecondition(beliefs["VillagerAvailable"])
            .AddEffect(beliefs["SufficientWoodForFarm"])
            .AddEffect(beliefs["SufficientWoodForHouseUpgrade"])
            .AddEffect(beliefs["SufficientWoodForHouse"])
            .AddEffect(beliefs["SufficientWoodForMine"])
            .AddEffect(beliefs["SufficientWoodStored"])
            .Build());

        actions.Add(new AgentAction.Builder("CollectStone")
            .WithStrategy(new AssignStoneRoleStrategy(villageManager))
            .AddPrecondition(beliefs["StoneCollectible"])
            .AddPrecondition(beliefs["VillagerAvailable"])
            .AddEffect(beliefs["SufficientStoneForFarm"])
            .AddEffect(beliefs["SufficientStoneForHouseUpgrade"])
            .AddEffect(beliefs["SufficientStoneForHouse"])
            .AddEffect(beliefs["SufficientStoneForMine"])
            .AddEffect(beliefs["SufficientStoneStored"])
            .Build());

        actions.Add(new AgentAction.Builder("CollectFood")
            .WithStrategy(new AssignFoodRoleStrategy(villageManager))
            .AddPrecondition(beliefs["FoodCollectible"])
            .AddPrecondition(beliefs["VillagerAvailable"])
            .AddEffect(beliefs["SufficientFoodStored"])
            .AddEffect(beliefs["SufficientFoodStored"])
            .Build());
    }

    protected override void SetupGoals()
    {
        base.SetupGoals();

        goals.Add(new AgentGoal.Builder("Grow Population")
            .WithPriority(6f)
            .WithPrecondition(beliefs["AllVillagersHoused"])
            .WithPrecondition(beliefs["SufficientFoodProduction"])
            .WithPrecondition(beliefs["SufficientFoodStored"])
            .WithDesiredEffect(beliefs["ReachedTargetPopulation"])
            .Build());

        goals.Add(new AgentGoal.Builder("House Population")
            .WithPriority(4f)
            .WithDesiredEffect(beliefs["AllVillagersHoused"])
            .Build());

        goals.Add(new AgentGoal.Builder("Maintain Food Production")
            .WithPriority(3f)
            .WithDesiredEffect(beliefs["SufficientFoodProduction"])
            .Build());

        goals.Add(new AgentGoal.Builder("Maintain Food Supply")
            .WithPriority(5f)
            .WithPrecondition(beliefs["VillagerAvailable"])
            .WithDesiredEffect(beliefs["SufficientFoodStored"])
            .Build());

        goals.Add(new AgentGoal.Builder("Maintain Wood Supply")
            .WithPriority(1f)
            .WithPrecondition(beliefs["VillagerAvailable"])
            .WithDesiredEffect(beliefs["SufficientWoodStored"])
            .Build());

        goals.Add(new AgentGoal.Builder("Maintain Stone Supply")
            .WithPriority(1f)
            .WithPrecondition(beliefs["VillagerAvailable"])
            .WithDesiredEffect(beliefs["SufficientStoneStored"])
            .Build());

        goals.Add(new AgentGoal.Builder("Wait")
            .WithPriority(1f)
            .WithDesiredEffect(beliefs["Nothing"])
            .Build());
    }

    public override void UpdateLocationKnowledge()
    {
        farmQuantity = villageManager.FarmCount;
    }

    public override HexCell GetCellAtLocation()
    {
        return villageManager.GetCampfire();
    }
}
