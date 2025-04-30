using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static CollectStoneStrategy;
using static CollectStoneStrategy.AssignWoodRoleStrategy;

public class GoapVillage : GoapAgent
{
    private VillageManager village;

    [Header("Resources")]
    [SerializeField] private ResourcesForBuilding resourceForFarm;
    [SerializeField] private ResourcesForBuilding resourceForMine;
    [SerializeField] private ResourcesForBuilding resourceForHouse;
    [SerializeField] private ResourcesForBuilding resourceForHouseUpgrade;
    private int farmQuantity = 0;
    private int houseQuantity = 0;
    private int houseCapacity = 0;
    public int HouseCapacity => houseCapacity;

    public override void Initialise(VillageManager village)
    {
        this.village = village;

        base.Initialise();
    }

    protected override BeliefFactory SetupBeliefs()
    {
        BeliefFactory factory = base.SetupBeliefs();

        factory.AddBelief("ReachedTargetPopulation", () => village.CurrentPopulation >= 10);

        factory.AddBelief("AllVillagersHoused", () => village.CurrentPopulation <= houseCapacity);

        factory.AddBelief("SufficientFoodStored", () => village.CheckSufficientResource(ResourceType.Food));
        factory.AddBelief("SufficientWoodStored", () => village.CheckSufficientResource(ResourceType.Wood));
        factory.AddBelief("SufficientStoneStored", () => village.CheckSufficientResource(ResourceType.Stone));
        
        factory.AddBelief("SufficientWoodForFarm", () => !village.CheckResourceMissing(resourceForFarm).Contains(ResourceType.Wood));
        factory.AddBelief("SufficientStoneForFarm", () => !village.CheckResourceMissing(resourceForFarm).Contains(ResourceType.Stone));
        factory.AddBelief("SufficientWoodForMine", () => !village.CheckResourceMissing(resourceForMine).Contains(ResourceType.Wood));
        factory.AddBelief("SufficientStoneForMine", () => !village.CheckResourceMissing(resourceForMine).Contains(ResourceType.Stone));
        factory.AddBelief("SufficientWoodForHouse", () => !village.CheckResourceMissing(resourceForHouse).Contains(ResourceType.Wood));
        factory.AddBelief("SufficientStoneForHouse", () => !village.CheckResourceMissing(resourceForHouse).Contains(ResourceType.Stone));
        factory.AddBelief("SufficientWoodForHouseUpgrade", () => !village.CheckResourceMissing(resourceForHouseUpgrade).Contains(ResourceType.Wood));
        factory.AddBelief("SufficientStoneForHouseUpgrade", () => !village.CheckResourceMissing(resourceForHouseUpgrade).Contains(ResourceType.Stone));
        factory.AddBelief("HouseAvailableToUpgrade", () => village.HouseToUpgrade() != null);

        factory.AddBelief("FoodCollectible", () => village.GetGrid().FindClosestResource(village.GetCampfire(), ResourceType.Food, village) != null);
        factory.AddBelief("WoodCollectible", () => village.GetGrid().FindClosestResource(village.GetCampfire(), ResourceType.Wood, village) != null);
        factory.AddBelief("StoneCollectible", () => village.GetGrid().FindClosestResource(village.GetCampfire(), ResourceType.Stone, village) != null);

        factory.AddBelief("VillagerAvailable", () => village.AvailableVillagers.Count > 0);

        factory.AddBelief("SufficientFoodProduction", () => village.CurrentPopulation * 6 <= farmQuantity);

        return factory;
    }

    protected override void SetupActions()
    {
        base.SetupActions();

        actions.Add(new AgentAction.Builder("AddAgent")
            .WithStrategy(new AddAgentStrategy(village))
            .AddPrecondition(beliefs["SufficientFoodStored"])
            .AddEffect(beliefs["ReachedTargetPopulation"])
            .Build());
        
        actions.Add(new AgentAction.Builder("AddHouse")
            .WithStrategy(new AddHouseStrategy(village, resourceForHouse))
            .AddPrecondition(beliefs["SufficientWoodForHouse"])
            .AddPrecondition(beliefs["SufficientStoneForHouse"])
            .AddEffect(beliefs["AllVillagersHoused"])
            .Build());

        actions.Add(new AgentAction.Builder("UpgradeHouse")
            .WithStrategy(new UpgradeHouseStrategy(village, resourceForHouseUpgrade))
            .AddPrecondition(beliefs["HouseAvailableToUpgrade"])
            .AddPrecondition(beliefs["SufficientWoodForHouseUpgrade"])
            .AddPrecondition(beliefs["SufficientStoneForHouseUpgrade"])
            .AddEffect(beliefs["AllVillagersHoused"])
            .Build());

        actions.Add(new AgentAction.Builder("AddFarm")
            .WithStrategy(new AddFarmStrategy(village, resourceForFarm))
            .AddPrecondition(beliefs["SufficientWoodForFarm"])
            .AddPrecondition(beliefs["SufficientStoneForFarm"])
            .AddEffect(beliefs["SufficientFoodProduction"])
            .Build());

        actions.Add(new AgentAction.Builder("AddMine")
            .WithStrategy(new AddMineStrategy(village, resourceForMine))
            .AddPrecondition(beliefs["SufficientWoodForMine"])
            .AddPrecondition(beliefs["SufficientStoneForMine"])
            .AddEffect(beliefs["StoneCollectible"])
            .Build());

        actions.Add(new AgentAction.Builder("CollectWood")
            .WithStrategy(new AssignWoodRoleStrategy(village))
            .AddPrecondition(beliefs["WoodCollectible"])
            .AddPrecondition(beliefs["VillagerAvailable"])
            .AddEffect(beliefs["SufficientWoodForFarm"])
            .AddEffect(beliefs["SufficientWoodForHouseUpgrade"])
            .AddEffect(beliefs["SufficientWoodForHouse"])
            .AddEffect(beliefs["SufficientWoodForMine"])
            .AddEffect(beliefs["SufficientWoodStored"])
            .Build());

        actions.Add(new AgentAction.Builder("CollectStone")
            .WithStrategy(new AssignStoneRoleStrategy(village))
            .AddPrecondition(beliefs["StoneCollectible"])
            .AddPrecondition(beliefs["VillagerAvailable"])
            .AddEffect(beliefs["SufficientStoneForFarm"])
            .AddEffect(beliefs["SufficientStoneForHouseUpgrade"])
            .AddEffect(beliefs["SufficientStoneForHouse"])
            .AddEffect(beliefs["SufficientStoneForMine"])
            .AddEffect(beliefs["SufficientStoneStored"])
            .Build());

        actions.Add(new AgentAction.Builder("CollectFood")
            .WithStrategy(new AssignFoodRoleStrategy(village))
            .AddPrecondition(beliefs["FoodCollectible"])
            .AddPrecondition(beliefs["VillagerAvailable"])
            .AddEffect(beliefs["SufficientFoodStored"])
            .Build());
    }

    protected override void SetupGoals()
    {
        base.SetupGoals();

        goals.Add(new AgentGoal.Builder("Grow Population")
            .WithPriority(2.5f)
            .WithDesiredEffect(beliefs["ReachedTargetPopulation"])
            .Build());

        goals.Add(new AgentGoal.Builder("House Population")
            .WithPriority(3)
            .WithDesiredEffect(beliefs["AllVillagersHoused"])
            .Build());

        goals.Add(new AgentGoal.Builder("Maintain Food Supply")
            .WithPriority(2)
            .WithDesiredEffect(beliefs["SufficientFoodStored"])
            .Build());

        goals.Add(new AgentGoal.Builder("Maintain Food Production")
            .WithPriority(2)
            .WithDesiredEffect(beliefs["SufficientFoodProduction"])
            .Build());

        goals.Add(new AgentGoal.Builder("Maintain Wood Supply")
            .WithPriority(1)
            .WithDesiredEffect(beliefs["SufficientWoodStored"])
            .Build());

        goals.Add(new AgentGoal.Builder("Maintain Stone Supply")
            .WithPriority(1)
            .WithDesiredEffect(beliefs["SufficientStoneStored"])
            .Build());
    }

}
