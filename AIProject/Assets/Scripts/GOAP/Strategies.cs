using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public interface IActionStrategy
{
    bool CanPerform {  get; } // re-evaluates each frame
    bool Complete { get; } // then this re-evaluates each fram

    void Start()
    {

    }

    void Update()
    {

    }

    void Stop()
    {

    }
}

#region Villager Strategies

public class WanderStrategy : IActionStrategy
{
    readonly GoapVillager agent;

    public bool CanPerform => !Complete;
    public bool Complete => agent.aStarAgent.NavigationEmpty(); // check if path complete/invalid

    public WanderStrategy(GoapVillager agent)
    {
        this.agent = agent;
    }

    public void Start()
    {
        agent.aStarAgent.GoTo(agent.villageManager.GetGrid().GetRandomNavigable());
        agent.aStarAgent.OnNavigationComplete.AddListener(NavigationComplete);
    }

    public void NavigationComplete()
    {
        agent.UpdateLocationKnowledge();
    }
}

public class MoveStrategy : IActionStrategy
{
    public bool CanPerform => !Complete;
    public bool Complete => agent.aStarAgent.NavigationEmpty(); // check if path complete/invalid

    readonly GoapVillager agent;
    readonly HexCell target;

    public MoveStrategy(GoapVillager agent, HexCell target)
    {
        this.agent = agent;
        this.target = target;
    }

    public void Start()
    {
        agent.aStarAgent.GoTo(target);
        agent.aStarAgent.OnNavigationComplete.AddListener(NavigationComplete);
    }

    public void NavigationComplete()
    {
        agent.UpdateLocationKnowledge();
    }
}

public class IdleStrategy : IActionStrategy
{
    public bool CanPerform => true;
    public bool Complete { get; private set; }

    readonly CountdownTimer timer;
    //readonly GoapVillager agent;

    public IdleStrategy(float duration)
    {
        timer = new CountdownTimer(duration);
        timer.OnTimerStart += () => Complete = false;
        timer.OnTimerStop += () => Complete = true;

        //this.agent = agent;
    }

    public void Start()
    {
        //agent.animator.SetTrigger("StandUp");
        timer.Start();
    }
    public void Update() => timer.Tick();
    public void Stop()
    {
        timer.Stop();
        //agent.relaxed = true;
    }

}

/// <summary>
/// 
/// </summary>
public class EatStrategy : IActionStrategy
{
    public bool CanPerform => true;
    public bool Complete { get; private set; }

    readonly CountdownTimer timer;
    readonly GoapVillager agent;

    public EatStrategy(float duration, GoapVillager agent)
    {
        timer = new CountdownTimer(duration);
        timer.OnTimerStart += () => Complete = false;
        timer.OnTimerStop += Eat;

        this.agent = agent;
    }

    public void Start()
    {
        timer.Start();
    }
    public void Update() => timer.Tick();
    public void Stop() => timer.Stop();

    private void Eat()
    {
        agent.agentNeeds.ChangeHunger(2);
        agent.GetCellAtLocation().UpdateResource(ResourceType.Food, -1);
        Complete = true;
    }
}

/// <summary>
/// 
/// </summary>
public class WarmUpStrategy : IActionStrategy
{
    public bool CanPerform => true;
    public bool Complete { get; private set; }

    readonly CountdownTimer timer;

    public WarmUpStrategy(float duration, GoapVillager agent)
    {
        timer = new CountdownTimer(duration);
        timer.OnTimerStart += () => Complete = false;
        timer.OnTimerStop += () => Complete = true;
    }

    public void Start() => timer.Start();
    public void Update() => timer.Tick();
    public void Stop() => timer.Stop();
}

/// <summary>
/// 
/// </summary>
public class RestStrategy : IActionStrategy
{
    public bool CanPerform => true;
    public bool Complete { get; private set; }

    readonly CountdownTimer timer;
    readonly GoapVillager agent;

    public RestStrategy(float duration, GoapVillager agent)
    {
        timer = new CountdownTimer(duration);
        timer.OnTimerStart += () => Complete = false;
        timer.OnTimerStop += Rest;
        
        this.agent = agent;
    }

    public void Start()
    {
        timer.Start();
    }
    public void Update() => timer.Tick();
    public void Stop() => timer.Stop();

    private void Rest()
    {
        agent.agentNeeds.ChangeRest(agent.GetCellAtLocation().RestRating * 3);
        Complete = true;
    }
}

/// <summary>
/// 
/// </summary>
public class CollectFoodStrategy : IActionStrategy
{
    public bool CanPerform => true;
    public bool Complete { get; private set; }
    
    readonly GoapVillager agent;
    readonly CountdownTimer timer;

    public CollectFoodStrategy(float duration, GoapVillager agent)
    {
        timer = new CountdownTimer(duration);
        timer.OnTimerStart += () => Complete = false;
        timer.OnTimerStop += CollectFood;
        
        this.agent = agent;
    }

    public void Start() => timer.Start();
    public void Update() => timer.Tick();
    public void Stop() => timer.Stop();

    private void CollectFood()
    {
        Complete = true;

        agent.GetCellAtLocation().UpdateResource(ResourceType.Food, -1);
        if (agent.GetCellAtLocation() is Land land && land.IsFarmland)
        {
            agent.villageManager.ChangeResource(ResourceType.Food, 2);
            agent.villageManager.GetGrid().GetCampfireCell(agent.villageManager).UpdateResource(ResourceType.Food, 2);
        }
        else
        {
            agent.villageManager.ChangeResource(ResourceType.Food, 1);
            agent.villageManager.GetGrid().GetCampfireCell(agent.villageManager).UpdateResource(ResourceType.Food, 1);
        }

        agent.OnRoleComplete?.Invoke();
        agent.roles.Remove(Roles.CollectFood);
    }
}
/// <summary>
/// 
/// </summary>
public class CollectWoodStrategy : IActionStrategy
{
    public bool CanPerform => true;
    public bool Complete { get; private set; }
    
    readonly GoapVillager agent;
    readonly CountdownTimer timer;

    public CollectWoodStrategy(float duration, GoapVillager agent)
    {
        timer = new CountdownTimer(duration);
        timer.OnTimerStart += () => Complete = false;
        timer.OnTimerStop += CollectWood;
        
        this.agent = agent;
    }

    public void Start() => timer.Start();
    public void Update() => timer.Tick();
    public void Stop() => timer.Stop();
    private void CollectWood()
    {
        Complete = true;

        agent.GetCellAtLocation().UpdateResource(ResourceType.Wood, -1);
        agent.villageManager.ChangeResource(ResourceType.Wood, 1);
        agent.villageManager.GetGrid().GetCampfireCell(agent.villageManager).UpdateResource(ResourceType.Wood, 1);

        agent.OnRoleComplete?.Invoke();
        agent.roles.Remove(Roles.CollectWood);
    }
}
/// <summary>
/// 
/// </summary>
public class CollectStoneStrategy : IActionStrategy
{
    public bool CanPerform => true;
    public bool Complete { get; private set; }
    
    readonly GoapVillager agent;
    readonly CountdownTimer timer;

    public CollectStoneStrategy(float duration, GoapVillager agent)
    {
        timer = new CountdownTimer(duration);
        timer.OnTimerStart += () => Complete = false;
        timer.OnTimerStop += CollectStone;
        
        this.agent = agent;
    }

    public void Start() => timer.Start();
    public void Update() => timer.Tick();
    public void Stop() => timer.Stop();
    private void CollectStone()
    {
        Complete = true;

        agent.GetCellAtLocation().UpdateResource(ResourceType.Stone, -1);
        agent.villageManager.ChangeResource(ResourceType.Stone, 1);
        agent.villageManager.GetGrid().GetCampfireCell(agent.villageManager).UpdateResource(ResourceType.Stone, 1);

        agent.OnRoleComplete?.Invoke();
        agent.roles.Remove(Roles.CollectStone);
    }

    public class GoToStrategy : IActionStrategy
    {
        public bool CanPerform => agent.aStarAgent.GetSpline() != null;
        public bool Complete => agent.GetCellAtLocation() == target;

        readonly GoapVillager agent;
        readonly HexCell target;

        public GoToStrategy(GoapVillager agent, HexCell target)
        {
            this.agent = agent;
            this.target = target;
        }

        public void Start()
        {
            agent.aStarAgent.GoTo(target);
            agent.aStarAgent.OnNavigationComplete.AddListener(NavigationComplete);
        }

        public void NavigationComplete()
        {
            agent.UpdateLocationKnowledge();
        }
    }

    public class GoToResourceStrategy : IActionStrategy
    {
        public bool CanPerform => !Complete;
        public bool Complete => agent.aStarAgent.NavigationEmpty();

        readonly GoapVillager agent;
        readonly ResourceType resourceGoal;
        private HexCell target;

        public GoToResourceStrategy(GoapVillager agent, ResourceType resourceGoal)
        {
            this.agent = agent;
            this.resourceGoal = resourceGoal;
        }

        public void Start()
        {
            target = agent.villageManager.GetGrid().FindClosestResource(agent.GetCellAtLocation(), resourceGoal, agent.villageManager);
            agent.aStarAgent.GoTo(target);
            agent.aStarAgent.OnNavigationComplete.AddListener(NavigationComplete);
        }

        public void NavigationComplete()
        {
            agent.UpdateLocationKnowledge();
        }
    }

    public class StandUpStrategy : IActionStrategy
    {
        public bool CanPerform => !Complete;
        public bool Complete {  get; private set; }

        readonly GoapVillager agent;
        readonly CountdownTimer timer;

        public StandUpStrategy(float duration, GoapVillager agent)
        {
            this.agent = agent;

            timer = new CountdownTimer(duration);
            timer.OnTimerStart += () => Complete = false;
            timer.OnTimerStop += AnimationEnded;
        }

        public void Start()
        {
            timer.Start();
            agent.animator.ResetTrigger("SitDown");
            agent.animator.ResetTrigger("LayDown");
            agent.animator.SetTrigger("StandUp");
        }
        public void Update() => timer.Tick();
        public void Stop() => timer.Stop();

        private void AnimationEnded()
        {
            Complete = true;
            agent.animState = AnimationState.Standing;
        }
    }

    public class LieDownStrategy : IActionStrategy
    {
        public bool CanPerform => !Complete;
        public bool Complete {  get; private set; }

        readonly GoapVillager agent;
        readonly CountdownTimer timer;

        public LieDownStrategy(float duration, GoapVillager agent)
        {
            this.agent = agent;

            timer = new CountdownTimer(duration);
            timer.OnTimerStart += () => Complete = false;
            timer.OnTimerStop += AnimationEnded;
        }

        public void Start()
        {
            timer.Start();
            agent.animator.ResetTrigger("StandUp");
            agent.animator.SetTrigger("LayDown");
        }
        public void Update() => timer.Tick();
        public void Stop() => timer.Stop();

        private void AnimationEnded()
        {
            Complete = true;
            agent.animState = AnimationState.Lying;
        }
    }

    public class SitDownStrategy : IActionStrategy
    {
        public bool CanPerform => !Complete;
        public bool Complete {  get; private set; }

        readonly GoapVillager agent;
        readonly CountdownTimer timer;

        public SitDownStrategy(float duration, GoapVillager agent)
        {
            this.agent = agent;

            timer = new CountdownTimer(duration);
            timer.OnTimerStart += () => Complete = false;
            timer.OnTimerStop += AnimationEnded;
        }

        public void Start()
        {
            timer.Start();
            agent.animator.ResetTrigger("StandUp");
            agent.animator.SetTrigger("SitDown");
        }
        public void Update() => timer.Tick();
        public void Stop() => timer.Stop();

        private void AnimationEnded()
        {
            Complete = true;
            agent.animState = AnimationState.Sitting;
        }
    }

    #endregion


#region Village Strategies

    public class AddAgentStrategy : IActionStrategy
    {
        readonly VillageManager village;

        public bool CanPerform => !Complete;
        public bool Complete { get; private set; }

        public AddAgentStrategy(VillageManager village)
        {
            this.village = village;
        }

        public void Start()
        {
            village.NewGoapVillager();
            Complete = true;
        }
    }

    public class AddHouseStrategy : IActionStrategy
    {
        readonly VillageManager village;
        readonly ResourcesForBuilding resources;

        public bool CanPerform => !Complete;
        public bool Complete { get; private set; }

        public AddHouseStrategy(VillageManager village, ResourcesForBuilding resources)
        {
            this.village = village;
            this.resources = resources;
        }

        public void Start()
        {
            village.NewHouse();
            village.RemoveUsedResource(resources);
            Complete = true;
        }
    }

    public class UpgradeHouseStrategy : IActionStrategy
    {
        readonly VillageManager village;
        readonly ResourcesForBuilding resources;

        public bool CanPerform => !Complete;
        public bool Complete { get; private set; }

        public UpgradeHouseStrategy(VillageManager village, ResourcesForBuilding resources)
        {
            this.village = village;
            this.resources = resources;
        }

        public void Start()
        {
            if(village.UpgradeHouse())
            {
                village.RemoveUsedResource(resources);
            }
            Complete = true;
        }
    }
    
    public class AddFarmStrategy : IActionStrategy
    {
        readonly VillageManager village;
        readonly ResourcesForBuilding resources;

        public bool CanPerform => !Complete;
        public bool Complete { get; private set; }

        public AddFarmStrategy(VillageManager village, ResourcesForBuilding resources)
        {
            this.village = village;
            this.resources = resources;
        }

        public void Start()
        {
            village.NewFarm();
            village.RemoveUsedResource(resources);
            Complete = true;
        }
    }
    
    public class AddMineStrategy : IActionStrategy
    {
        readonly VillageManager village;
        readonly ResourcesForBuilding resources;

        public bool CanPerform => !Complete;
        public bool Complete { get; private set; }

        public AddMineStrategy(VillageManager village, ResourcesForBuilding resources)
        {
            this.village = village;
            this.resources = resources;
        }

        public void Start()
        {
            village.NewMine();
            village.RemoveUsedResource(resources);
            Complete = true;
        }
    }

    public class AssignWoodRoleStrategy : IActionStrategy
    {
        readonly VillageManager village;
        private GoapVillager selectedVillager;

        public bool CanPerform => !Complete;
        public bool Complete { get; private set; }

        public AssignWoodRoleStrategy(VillageManager village)
        {
            this.village = village;
        }

        public void Start()
        {
            selectedVillager = village.AvailableVillagers.First();
            selectedVillager.roles.Add(Roles.CollectWood);

            TaskComplete();

            //selectedVillager.OnRoleComplete.AddListener(TaskComplete);
        }

        public void TaskComplete()
        {
            Complete = true;
            selectedVillager.OnRoleComplete.RemoveListener(TaskComplete);
        }
    }

    public class AssignFoodRoleStrategy : IActionStrategy
    {
        readonly VillageManager village;
        private GoapVillager selectedVillager;

        public bool CanPerform => !Complete;
        public bool Complete { get; private set; }

        public AssignFoodRoleStrategy(VillageManager village)
        {
            this.village = village;
        }

        public void Start()
        {
            selectedVillager = village.AvailableVillagers.First();
            selectedVillager.roles.Add(Roles.CollectFood);

            TaskComplete();

            //selectedVillager.OnRoleComplete.AddListener(TaskComplete);
        }

        public void TaskComplete()
        {
            Complete = true;
            selectedVillager.OnRoleComplete.RemoveListener(TaskComplete);
        }
    }

    public class AssignStoneRoleStrategy : IActionStrategy
    {
        readonly VillageManager village;
        private GoapVillager selectedVillager;

        public bool CanPerform => !Complete;
        public bool Complete { get; private set; }

        public AssignStoneRoleStrategy(VillageManager village)
        {
            this.village = village;
        }

        public void Start()
        {
            selectedVillager = village.AvailableVillagers.First();
            selectedVillager.roles.Add(Roles.CollectStone);

            TaskComplete();

            //selectedVillager.OnRoleComplete.AddListener(TaskComplete);
        }

        public void TaskComplete()
        {
            Complete = true;
            selectedVillager.OnRoleComplete.RemoveListener(TaskComplete);
        }
    }
    #endregion
}