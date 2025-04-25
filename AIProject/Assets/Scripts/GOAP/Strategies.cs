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

public class WanderStrategy : IActionStrategy
{
    readonly GoapAgent agent;

    public bool CanPerform => !Complete;
    public bool Complete => agent.aStarAgent.NavigationEmpty(); // check if path complete/invalid

    public WanderStrategy(GoapAgent agent)
    {
        this.agent = agent;
    }

    public void Start()
    {
        agent.aStarAgent.GoTo(agent.villageManager.GetGrid().GetRandomNavigable());
        agent.animator.SetTrigger("StandUp");
    }

}

public class MoveStrategy : IActionStrategy
{
    public bool CanPerform => !Complete;
    public bool Complete => agent.aStarAgent.NavigationEmpty(); // check if path complete/invalid

    readonly GoapAgent agent;
    readonly HexCell target;

    public MoveStrategy(GoapAgent agent, HexCell target)
    {
        this.agent = agent;
        this.target = target;
    }

    public void Start()
    {
        agent.aStarAgent.GoTo(target);
        agent.animator.SetTrigger("StandUp");
    }

}

public class IdleStrategy : IActionStrategy
{
    public bool CanPerform => true;
    public bool Complete { get; private set; }

    readonly CountdownTimer timer;
    readonly GoapAgent agent;

    public IdleStrategy(float duration, GoapAgent agent)
    {
        timer = new CountdownTimer(duration);
        timer.OnTimerStart += () => Complete = false;
        timer.OnTimerStop += () => Complete = true;

        this.agent = agent;
    }

    public void Start()
    {
        agent.animator.SetTrigger("StandUp");
        timer.Start();
    }
    public void Update() => timer.Tick();
    public void Stop()
    {
        timer.Stop();
        agent.relaxed = true;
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
    readonly GoapAgent agent;

    public EatStrategy(float duration, GoapAgent agent)
    {
        timer = new CountdownTimer(duration);
        timer.OnTimerStart += () => Complete = false;
        timer.OnTimerStop += Eat;

        this.agent = agent;
    }

    public void Start()
    {
        agent.animator.SetTrigger("StandUp");
        agent.animator.SetTrigger("SitDown");
        timer.Start();
    }
    public void Update() => timer.Tick();
    public void Stop() => timer.Stop();

    private void Eat()
    {
        agent.agentNeeds.ChangeHunger(5);
        agent.GetCellAtLocation(agent.transform.position).UpdateResource(ResourceType.Food, -1);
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

    public WarmUpStrategy(float duration, GoapAgent agent)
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
    readonly GoapAgent agent;

    public RestStrategy(float duration, GoapAgent agent)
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
        agent.agentNeeds.ChangeRest(2);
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
    
    readonly GoapAgent agent;
    readonly CountdownTimer timer;

    public CollectFoodStrategy(float duration, GoapAgent agent)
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

        agent.GetCellAtLocation(agent.transform.position).UpdateResource(ResourceType.Food, -1);
        agent.villageManager.ChangeResource(ResourceType.Food, 1);
        agent.villageManager.GetGrid().GetCampfireCell(agent.villageManager).UpdateResource(ResourceType.Food, 1);
    }
}
/// <summary>
/// 
/// </summary>
public class CollectWoodStrategy : IActionStrategy
{
    public bool CanPerform => true;
    public bool Complete { get; private set; }
    
    readonly GoapAgent agent;
    readonly CountdownTimer timer;

    public CollectWoodStrategy(float duration, GoapAgent agent)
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

        agent.GetCellAtLocation(agent.transform.position).UpdateResource(ResourceType.Wood, -1);
        agent.villageManager.ChangeResource(ResourceType.Wood, 1);
        agent.villageManager.GetGrid().GetCampfireCell(agent.villageManager).UpdateResource(ResourceType.Wood, 1);
    }
}
/// <summary>
/// 
/// </summary>
public class CollectStoneStrategy : IActionStrategy
{
    public bool CanPerform => true;
    public bool Complete { get; private set; }
    
    readonly GoapAgent agent;
    readonly CountdownTimer timer;

    public CollectStoneStrategy(float duration, GoapAgent agent)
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

        agent.GetCellAtLocation(agent.transform.position).UpdateResource(ResourceType.Stone, -1);
        agent.villageManager.ChangeResource(ResourceType.Stone, 1);
        agent.villageManager.GetGrid().GetCampfireCell(agent.villageManager).UpdateResource(ResourceType.Stone, 1);
    }

    
    public class GoToStrategy : IActionStrategy
    {
        public bool CanPerform => agent.aStarAgent.GetSpline() != null;
        public bool Complete => agent.GetCellAtLocation() == target;

        readonly GoapAgent agent;
        readonly HexCell target;

        public GoToStrategy(GoapAgent agent, HexCell target)
        {
            this.agent = agent;
            this.target = target;
        }

        public void Start()
        {
            agent.aStarAgent.GoTo(target);
        }
    }

    public class GoToResourceStrategy : IActionStrategy
    {
        public bool CanPerform => !Complete;
        public bool Complete => agent.aStarAgent.NavigationEmpty();

        readonly GoapAgent agent;
        readonly ResourceType resourceGoal;
        private HexCell target;

        public GoToResourceStrategy(GoapAgent agent, ResourceType resourceGoal)
        {
            this.agent = agent;
            this.resourceGoal = resourceGoal;
        }

        public void Start()
        {
            target = agent.villageManager.GetGrid().FindClosestResource(agent.GetCellAtLocation(), resourceGoal, agent.villageManager);
            agent.aStarAgent.GoTo(target);
        }
    }

    public class StandUpStrategy : IActionStrategy
    {
        public bool CanPerform => !Complete;
        public bool Complete {  get; private set; }

        readonly GoapAgent agent;
        readonly CountdownTimer timer;

        public StandUpStrategy(float duration, GoapAgent agent)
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

        readonly GoapAgent agent;
        readonly CountdownTimer timer;

        public LieDownStrategy(float duration, GoapAgent agent)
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

        readonly GoapAgent agent;
        readonly CountdownTimer timer;

        public SitDownStrategy(float duration, GoapAgent agent)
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
}