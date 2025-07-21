using System.Collections.Generic;

public class AgentGoal
{
    public string Name { get; }
    public float Priority { get; private set; }
    public HashSet<AgentBelief> Preconditions { get; } = new();
    public HashSet<AgentBelief> DesiredEffects { get; } = new();
    public HashSet<AgentBelief> RequiredEffects { get; } = new();

    AgentGoal(string name)
    {
        Name = name;
    }

    public class Builder
    {
        readonly AgentGoal goal;

        public Builder(string name)
        {
            goal = new AgentGoal(name);
        }

        public Builder WithPrecondition(AgentBelief precondition)
        {
            goal.Preconditions.Add(precondition);
            return this;
        }

        public Builder WithPriority(float priority)
        {
            goal.Priority = priority;
            return this;
        }

        public Builder WithRequiredEffect(AgentBelief effect)
        {
            goal.RequiredEffects.Add(effect);
            return this;
        }

        public Builder WithDesiredEffect(AgentBelief effect)
        {
            goal.DesiredEffects.Add(effect);
            return this;
        }

        public AgentGoal Build()
        {
            return goal;
        }
    }
}
