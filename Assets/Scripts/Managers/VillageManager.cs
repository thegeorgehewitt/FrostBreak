using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.TextCore.Text;

// class to store data relating to village and knowledge of villagers

public class VillageManager : MonoBehaviour
{
    // population and characters
    private List<Agent> agents;
    private int currentPopulation;
    [SerializeField] private int maxPopulation = 10;
    [SerializeField] private Agent agentPrefab;
    [SerializeField] private BezierSpline splinePrefab;

    // resources
    [SerializeField] private int food;
    [SerializeField] private int foodForGrowth;
    private int wood;
    private int stone;

    // UI
    [SerializeField] private Canvas canvas;

    // world
    private HexGrid grid;

    #region setup

    // set up village manager and UI
    public void Initialise()
    {
        grid = FindObjectOfType<HexGrid>();

        agents = FindObjectsOfType<Agent>().ToList(); // get any existing agents in scene
        currentPopulation = agents.Count();

        canvas.GetComponent<UpdateUI>().Initialise(food, wood, stone, currentPopulation, GameManager.instance.GetDay());
        grid.GetCampfireCell().GetStore().Initialise();
        grid.GetCampfireCell().GetStore().UpdateObjects(food);

        NewAgent();
        NewAgent();
    }

    #endregion

    #region create/destroy agent

    // create new agent
    public void NewAgent()
    {
        Agent newAgent = Instantiate<Agent>(agentPrefab, grid.GetRandomNavigable().transform.position, Quaternion.identity, null);
        BezierSpline newSpline = Instantiate<BezierSpline>(splinePrefab, grid.transform);
        newAgent.Initialise(this, newSpline);

        agents.Add(newAgent);
        currentPopulation = agents.Count();
        newAgent.name = "Agent" + agents.Count;
        newSpline.name = newAgent.name + "Spline";
        canvas.GetComponent<UpdateUI>().UpdatePopulation(currentPopulation);
    }

    public void AgentDeath(Agent agent)
    {
        agents.Remove(agent);
        currentPopulation = agents.Count();
        canvas.GetComponent<UpdateUI>().UpdatePopulation(currentPopulation);
    }

    #endregion

    #region data access

    public HexGrid GetGrid()
    {
        return grid;
    }

    // return quantity of food
    public bool GetFoodAvailable()
    {
        return food > 0;
    }

    // decrement food
    public void RemoveFood()
    {
        food = Mathf.Clamp(--food, 0, 100);
        canvas.GetComponent<UpdateUI>().UpdateFood(food);
        grid.GetCampfireCell().store.UpdateObjects(food);
    }

    // increment food
    public void AddFood(int num)
    {
        food = Mathf.Clamp(food + num, 0, 100);
        canvas.GetComponent<UpdateUI>().UpdateFood(food);
        grid.GetCampfireCell().store.UpdateObjects(food); // update store objects
    }

    public bool CheckSufficientFood()
    {
        return food > currentPopulation * 5 && food > 15;
    }

    #endregion

    #region progress time

    public void NewDay()
    {
        if (food >= foodForGrowth && currentPopulation < maxPopulation)
        {
            NewAgent();
        }
    }

    #endregion
}
