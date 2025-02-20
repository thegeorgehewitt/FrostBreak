using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;


//store and update player condition and states (e.g. hunger, rest, warmth)
public class Agent : MonoBehaviour
{
    [Header("Needs")]
    [SerializeField] private float hungerDegradeRate = 0.2f;
    [SerializeField] private float hunger;
    [SerializeField] private float maxHunger = 50;
    private Coroutine needDecayCoroutine = null;
    private bool isDegrading = false;
    [SerializeField] private float tempDegradeRate = 0.5f;
    [SerializeField] private float temp;
    [SerializeField] private float maxTemp = 40;
    private Coroutine warmUpCoroutine = null;
    private bool isWarming;
    [SerializeField] private NeedBar needBar;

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

    private BehaviourTree tree;

    #region setup

    public void Initialise(VillageManager villageManager, BezierSpline spline)
    {
        this.villageManager = villageManager;
        this.spline = spline;

        hunger = Random.Range(10, maxHunger);
        temp = Random.Range(20, maxTemp);
        if (needBar) needBar.SetHunger(hunger);
        if (needBar) needBar.SetTemp(temp);
    }

    private void Awake()
    {
        followPath = GetComponent<FollowPath>();

        //hunger = maxHunger;

        if (needDecayCoroutine == null)
        {
            needDecayCoroutine = StartCoroutine("DegradeNeeds");
        }

        if (needBar) needBar.SetMaxValues(maxTemp, maxTemp);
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
            tree = new BehaviourTree(
                new SelectorNode( // root node
                    new List<Node> {
                        new SequenceNode( // handle freezing
                            new List<Node>()
                            {
                                new CheckFreezingNode(),
                                new GoToCampNode(),
                                new WaitUntilWarmNode()
                            }),
                        new SequenceNode( // handle starvation
                            new List<Node>()
                            {
                                new CheckStarvingNode(),
                                new SelectorNode(
                                        new List<Node>()
                                        {
                                            new SequenceNode(
                                                new List<Node>
                                                {
                                                    new CheckFoodAvailableNode(),
                                                    new GoToCampNode(),
                                                    new CheckFoodAvailableNode(),
                                                    new EatNode()
                                                }),
                                            new SequenceNode(
                                                new List<Node>
                                                {
                                                    new CheckFoodCollectableNode(),
                                                    new GoToFoodNode(),
                                                    new CheckFoodPresentNode(),
                                                    new CollectFoodNode(),
                                                    new EatNode()
                                                })
                                        }),
                            }),
                        new SequenceNode( // handle cold
                            new List<Node>()
                            {
                                new CheckColdNode(),
                                new GoToCampNode(),
                                new WaitUntilWarmNode()
                            }),
                        new SequenceNode( // handle hungry
                            new List<Node>()
                            {
                                new CheckHungryNode(),
                                new SelectorNode(
                                        new List<Node>()
                                        {
                                            new SequenceNode(
                                                new List<Node>
                                                {
                                                    new CheckFoodAvailableNode(),
                                                    new GoToCampNode(),
                                                    new CheckFoodAvailableNode(),
                                                    new EatNode()
                                                }),
                                            new SequenceNode(
                                                new List<Node>
                                                {
                                                    new CheckFoodCollectableNode(),
                                                    new GoToFoodNode(),
                                                    new CheckFoodPresentNode(),
                                                    new CollectFoodNode(),
                                                    new EatNode()
                                                })
                                        }),
                            }),
                        new SequenceNode( // forage
                            new List<Node>()
                            {
                                new InverterNode(
                                    new CheckSufficientFoodNode()),
                                new CheckFoodCollectableNode(),
                                new GoToFoodNode(),
                                new CheckFoodPresentNode(),
                                new CollectFoodNode()
                            }),
                        new WanderNode()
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

        hunger = Mathf.Clamp(hunger - hungerDegradeRate, 0, 100);
        if (GetCellAtLocation() != GameManager.instance.GetGrid().GetCampfireCell()) temp = Mathf.Clamp(temp - tempDegradeRate, 0, 100);
        if(needBar) needBar.SetHunger(hunger);
        if (needBar) needBar.SetTemp(temp);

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

    // increase hunger value
    public void Eat()
    {
        hunger = Mathf.Clamp(hunger + 5f, 0, 100);
        if (needBar) needBar.SetHunger(hunger);
        //Debug.Log(gameObject.name + " ate");
    }

    public bool WarmedUp()
    {
        if (temp < 40 && !GetStarving() /*&& GetCellAtLocation().IsCampfire()*/)
        {
            if (!isWarming)
            {
                if (warmUpCoroutine != null) { StopCoroutine(warmUpCoroutine); }
                warmUpCoroutine = StartCoroutine("WaitForWarmth");
            }
            return false;
        }
        //Debug.Log(gameObject.name + " Is warmed");
        return true;
    }

    // increase warmth over time
    IEnumerator WaitForWarmth()
    {
        isWarming = true;
        yield return new WaitForSeconds(1.0f);
        temp = Mathf.Clamp(temp + 1, 0, 100);
        if (needBar) needBar.SetTemp(temp);
        //Debug.Log(gameObject.name + " Increased warmth");
        isWarming = false;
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
    public bool GoTo(HexCell end)
    {
        if (spline == null) { return false; } // if no spline ref , cancel
        if (followPath == null) { return false; } // if no follow path component, cancel

        start = GetCellAtLocation();
        if (start == null) { return false; } // if cannot find cell at agent location, cancel
        if (end == null) { return false; } // if there is no valid end, cancel
        if (start == end) { return true; } // if already at end, complete

        // get path using AStar
        finalPath = AStar.FindPath(start, end);
        if (finalPath == null) { return false; } // path couldn't be calculated, cancel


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

        return true;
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