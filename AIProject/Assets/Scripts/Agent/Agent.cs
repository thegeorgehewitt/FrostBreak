using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;


//store and update player condition and states (e.g. hunger, rest, warmth)
public class Agent : MonoBehaviour
{
    [Header("Roles and Task")]
    [SerializeField] private List<Roles> roles;
    [SerializeField] private ResourceType focusedResource;
    public string currentTask = "Initialising";

    [Header("Needs")]
    [SerializeField] private float hungerDegradeRate = 0.2f;
    [SerializeField] private float hunger;
    [SerializeField] private float maxHunger = 50;
    [SerializeField] private float tempDegradeRate = 0.5f;
    [SerializeField] private float temp;
    [SerializeField] private float maxTemp = 40;
    [SerializeField] private float restDegradeRate = 0.2f;
    [SerializeField] private float rest;
    [SerializeField] private float maxRest = 50;
    private Coroutine warmUpCoroutine = null;
    private bool isWarming;
    private Coroutine restUpCoroutine = null;
    private bool isResting;
    private Coroutine needDecayCoroutine = null;
    private bool isDegrading = false;
    [SerializeField] private NeedBar needsBar;

    [Header("Pathfinding")]
    [SerializeField] private Mesh pathMesh;
    [SerializeField] private BezierSpline spline;
    private FollowPath followPath;
    [SerializeField] private List<HexCell> finalPath;
    [SerializeField] private HexCell start;
    [SerializeField] private HexCell end;
    [SerializeField] private LayerMask groundLayer;
    private HexCell target;


    [SerializeField] public VillageManager villageManager;

    public Animator animator;

    private BehaviourTreeAgent tree;

    #region setup

    public void Initialise(VillageManager villageManager, BezierSpline spline)
    {
        this.villageManager = villageManager;
        this.spline = spline;

        hunger = Random.Range(10, maxHunger);
        temp = Random.Range(20, maxTemp);
        temp = Random.Range(20, maxRest);
        if (needsBar) needsBar.SetHunger(hunger);
        if (needsBar) needsBar.SetTemp(temp);
        if (needsBar) needsBar.SetRest(rest);

        roles = new List<Roles>{ Roles.CollectFood };
    }

    private void Awake()
    {
        followPath = GetComponent<FollowPath>();
        animator = GetComponent<Animator>();

        //hunger = maxHunger;

        if (needDecayCoroutine == null)
        {
            needDecayCoroutine = StartCoroutine("DegradeNeeds");
        }

        if (needsBar) needsBar.SetMaxValues(maxTemp, maxTemp, maxRest);
    }

    #endregion

    private void Update()
    {
        if (!isDegrading) // add other conditions
        {
            if (needDecayCoroutine != null) { StopCoroutine(needDecayCoroutine); }
            needDecayCoroutine = StartCoroutine("DegradeNeeds");
        }
    }

    #region behaviour tree

    private void UpdateTree()
    {
        if (tree == null)
        {
            // define tree
            tree = new BehaviourTreeAgent(
                new SelectorNodeAgent( // root node
                    new List<NodeAgent> {
                        new SequenceNodeAgent( // handle exhaustion
                            new List<NodeAgent>()
                            {
                                new CheckExhaustedNode(),
                                new LayDownNode(),
                                new WaitForRestedNode(),
                                new StandUpNode()
                            }),
                        new SequenceNodeAgent( // handle freezing
                            new List<NodeAgent>()
                            {
                                new CheckFreezingNode(),
                                new GoToCampNode(),
                                new WaitUntilWarmNode()
                            }),
                        new SequenceNodeAgent( // handle starvation
                            new List<NodeAgent>()
                            {
                                new CheckStarvingNode(),
                                new SetResourceFoodNode(),
                                new SelectorNodeAgent(
                                        new List<NodeAgent>()
                                        {
                                            new SequenceNodeAgent(
                                                new List<NodeAgent>
                                                {
                                                    new CheckResourceAvailableNode(),
                                                    new GoToCampNode(),
                                                    new CheckResourceAvailableNode(),
                                                    new EatNode()
                                                }),
                                            new SequenceNodeAgent(
                                                new List<NodeAgent>
                                                {
                                                    new CheckResourceCollectableNode(),
                                                    new GoToResoruceNode(),
                                                    new CheckResourcePresentNode(),
                                                    new CollectResourceNode(),
                                                    new EatNode()
                                                })
                                        })
                            }),
                        new SequenceNodeAgent( // handle cold
                            new List<NodeAgent>()
                            {
                                new CheckColdNode(),
                                new GoToCampNode(),
                                new WaitUntilWarmNode()
                            }),
                        new SequenceNodeAgent( // handle hungry
                            new List<NodeAgent>()
                            {
                                new CheckHungryNode(),
                                new SetResourceFoodNode(),
                                new SelectorNodeAgent(
                                        new List<NodeAgent>()
                                        {
                                            new SequenceNodeAgent(
                                                new List<NodeAgent>
                                                {
                                                    new CheckResourceAvailableNode(),
                                                    new GoToCampNode(),
                                                    new CheckResourceAvailableNode(),
                                                    new EatNode()
                                                }),
                                            new SequenceNodeAgent(
                                                new List<NodeAgent>
                                                {
                                                    new CheckResourceCollectableNode(),
                                                    new GoToResoruceNode(),
                                                    new CheckResourcePresentNode(),
                                                    new CollectResourceNode(),
                                                    new EatNode()
                                                })
                                        })
                            }),
                        new SequenceNodeAgent( // handle tired
                            new List<NodeAgent>()
                            {
                                new CheckTiredNode(),
                                new GoToRestPlace(),
                                new LayDownNode(),
                                new WaitForRestedNode(),
                                new StandUpNode()
                            }),
                        new SelectorNodeAgent( //fulfill role
                            new List<NodeAgent>()
                            {
                                new SequenceNodeAgent( // collect food
                                    new List<NodeAgent>()
                                    {
                                        new CheckCollectFoodRoleNode(),
                                        new SequenceNodeAgent(
                                            new List<NodeAgent>()
                                            {
                                                new SetResourceFoodNode(),
                                                new InverterNodeAgent(
                                                    new CheckSufficientResourcedNode()),
                                                new CheckResourceCollectableNode(),
                                                new GoToResoruceNode(),
                                                new CheckResourcePresentNode(),
                                                new CollectResourceNode()
                                            })
                                    }),
                                new SequenceNodeAgent( // collect wood
                                    new List<NodeAgent>()
                                    {
                                        new CheckCollectWoodRoleNode(),
                                        new SequenceNodeAgent(
                                            new List<NodeAgent>()
                                            {
                                                new SetResourceWoodNode(),
                                                new InverterNodeAgent(
                                                    new CheckSufficientResourcedNode()),
                                                new CheckResourceCollectableNode(),
                                                new GoToResoruceNode(),
                                                new CheckResourcePresentNode(),
                                                new CollectResourceNode()
                                            })
                                    }),
                                new SequenceNodeAgent( // collect stone
                                    new List<NodeAgent>()
                                    {
                                        new CheckCollectStoneRoleNode(),
                                        new SequenceNodeAgent(
                                            new List<NodeAgent>()
                                            {
                                                new SetResourceStoneNode(),
                                                new InverterNodeAgent(
                                                    new CheckSufficientResourcedNode()),
                                                new CheckResourceCollectableNode(),
                                                new GoToResoruceNode(),
                                                new CheckResourcePresentNode(),
                                                new CollectResourceNode()
                                            })
                                    })
                            }),
                        new WanderNode() // default behavior
                    })
                );
        }

        tree.Begin(this);
    }

    #endregion

    #region needs handling

    // decrease needs after time
    IEnumerator DegradeNeeds()
    {
        isDegrading = true;

        yield return new WaitForSeconds(1.0f);

        UpdateTree(); //TEMP

        ChangeHunger(-hungerDegradeRate);
        if (!GetCellAtLocation().CanHeat()) ChangeTemp(-tempDegradeRate);
        if (!isResting) ChangeRest(-restDegradeRate);
        if (needsBar) needsBar.SetHunger(hunger);
        if (needsBar) needsBar.SetTemp(temp);
        if (needsBar) needsBar.SetRest(rest);

        if (hunger <= 0 || temp <= 0)
        {
            Debug.Log(gameObject.name + " died.");
            villageManager.AgentDeath(this);
            Destroy(spline.gameObject);
            Destroy(gameObject);
        }

        isDegrading = false;
    }

    public float GetHunger() { return hunger; }
    public bool GetStarving() { if (hunger < 10) return true; return false; }
    public bool GetHungry() { if (hunger < 25) return true; return false; }

    public float GetTemp() { return temp; }
    public bool GetFreezing() { if (temp < 10) return true; return false; }
    public bool GetCold() { if (temp < 25) return true; return false; }

    public float GetRest() { return rest; }
    public bool GetExhausted() { if (rest < 1) return true; return false; }
    public bool GetTired() { if (rest < 20) return true; return false; }

    // increase hunger value
    public void Eat()
    {
        ChangeHunger(5);
        if (needsBar) needsBar.SetHunger(hunger);
    }

    public bool WarmUp()
    {
        if (temp < 40 && !GetStarving() && GetCellAtLocation().CanHeat())
        {
            if (!isWarming)
            {
                if (warmUpCoroutine != null) { StopCoroutine(warmUpCoroutine); }
                warmUpCoroutine = StartCoroutine("WaitForWarmth");
            }
            return false;
        }
        return true;
    }

    // increase warmth over time
    IEnumerator WaitForWarmth()
    {
        isWarming = true;
        yield return new WaitForSeconds(1.0f);
        if (needsBar) needsBar.SetTemp(temp);
        isWarming = false;
    }

    public bool RestUp()
    {
        if (rest < 30 && !GetStarving() && !GetFreezing())
        {
            if (!isResting)
            {
                if (restUpCoroutine != null) { StopCoroutine(restUpCoroutine); }
                restUpCoroutine = StartCoroutine("WaitForRest");
            }
            return false;
        }
        return true;
    }

    // increase warmth over time
    IEnumerator WaitForRest()
    {
        isResting = true;
        yield return new WaitForSeconds(1.0f);
        if (!GetCellAtLocation().CanRest()) ChangeRest(1.0f);
        if (needsBar) needsBar.SetRest(rest);
        isResting = false;
    }

    public void ChangeTemp(float change)
    {
        temp = Mathf.Clamp(temp + change, 0, maxTemp);
        if (needsBar) needsBar.SetTemp(temp);
    }

    public void ChangeHunger(float change)
    {
        hunger = Mathf.Clamp(hunger + change, 0, maxHunger);
        if (needsBar) needsBar.SetHunger(hunger);
    }

    public void ChangeRest(float change)
    {
        rest = Mathf.Clamp(rest + change, 0, maxRest);
        if (needsBar) needsBar.SetRest(rest);
    }

    #endregion

    #region Roles and Tasks

    public List<Roles> GetRoles()
    {
        return roles;
    }

    public void SetRoles(List<Roles> _roles)
    {
        roles = _roles;
    }

    public void SetResource(ResourceType _resource)
    {
        focusedResource = _resource;
    }

    public ResourceType GetFocusedResource()
    {
        return focusedResource;
    }

    #endregion

    #region pathfinding and location
    // return cell at agent's location
    public HexCell GetCellAtLocation()
    {

        // added allowence to start position as was too close to detect
        if (Physics.Linecast(this.transform.position + (Vector3.up * 0.5f), this.transform.position - Vector3.up , out RaycastHit hitInfo, groundLayer))
        {
            hitInfo.collider.gameObject.TryGetComponent<HexCell>(out HexCell cell);
            return cell;
        }

        return null;
    }

    // find path, change meshes of cells, move agent along
    public NodeAgent.State GoTo(HexCell end)
    {
        if (spline == null) { return NodeAgent.State.Failure; } // if no spline ref , cancel
        if (followPath == null) { return NodeAgent.State.Failure; } // if no follow path component, cancel

        start = GetCellAtLocation();
        if (start == null) { return NodeAgent.State.Failure; } // if cannot find cell at agent location, cancel
        if (end == null) { return NodeAgent.State.Failure; } // if there is no valid end, cancel
        if (start == end) { return NodeAgent.State.Success; } // if already at end, complete

        // get path using AStar
        finalPath = AStar.FindPath(start, end);
        if (finalPath == null) { return NodeAgent.State.Failure; } // path couldn't be calculated, cancel


        // create spline from path
        spline.Reset();

        spline.SetControlPoint(0, this.transform.position);
        spline.SetControlPoint(1, this.transform.position);
        spline.SetControlPoint(2, finalPath[1].transform.position);
        spline.SetControlPoint(3, finalPath[1].transform.position);
        for (int i = 2; i < finalPath.Count; i++)
        {
            spline.AddCurve(finalPath[i].transform.position);
        }

        ResetPath();
        target = end;

        followPath.SetSpline(spline);

        return NodeAgent.State.Running;
    }

    public NodeAgent.State GoToClosestResource()
    {
        HexCell closestResource = villageManager.GetGrid().FindClosestResource(GetCellAtLocation(), GetFocusedResource());

        return GoTo(closestResource);
    }

    public void ResetPath()
    {
        // reset value and assign this spline
        followPath.Reset();
        target = null;
    }

    public HexCell GetTarget()
    {
        return target;
    }

    #endregion
}