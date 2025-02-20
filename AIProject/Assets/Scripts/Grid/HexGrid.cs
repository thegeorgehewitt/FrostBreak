using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.AI.Navigation;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class HexGrid : MonoBehaviour
{
    ResourceProductionProfile resourceProfile;

    // define size of grid
    private int height = 20;
    private int width = 20;

    [Header("HexCell")]
    [SerializeField] private HexCell cellPrefab;
    [SerializeField] private Land landPrefab;
    [SerializeField] private TMP_Text cellLabelPrefab;
    [SerializeField] private Mesh defaultMesh;
    [SerializeField] private GameObject storePrefab;

    [Header("Environment")]
    [SerializeField] private float hillAbundance = 20;
    [SerializeField] private float woodsAbundance = 40;
    [SerializeField] private float foodAbundance = 10;
    [SerializeField] private float landFertility = 60;
    [SerializeField] private float stoneFertility = 60;
    
    private HexCell campCell;

    // canvas for drawing coordinates
    private Canvas gridCanvas;

    // define vectors to add to exisitng coordinated to produce neighbour coordinates
    private readonly Vector3Int[] neighbourDirections = new Vector3Int[]
    {
        new Vector3Int(1, -1, 0),  // Neighbour in the +x direction
        new Vector3Int(1, 0, -1),  // Neighbour in the +y direction
        new Vector3Int(0, 1, -1),  // Neighbour in the +z direction
        new Vector3Int(-1, 1, 0),  // Neighbour in the -x direction
        new Vector3Int(-1, 0, 1),  // Neighbour in the -z direction
        new Vector3Int(0, -1, 1)  // Neighbour in the -y direction
    };

    // dictionary to store coordinates and related hex cell
    private Dictionary<Vector3, HexCell> cellDictionary = new Dictionary<Vector3, HexCell>();

    #region setup

    // create the grid
    public void Initialise()
    {
        gridCanvas = GetComponentInChildren<Canvas>();

        for (int z = 0; z < height; z++)
        {
            for (int x = 0; x < width; x++)
            {
                CreateCell(x-width/2, z-height/2);
            }

        }
    }

    // create cell at grid coordinate
    private void CreateCell(int x, int z)
    {
        // define positin with offset for hexgrid
        Vector3 position;
        position.x = ( x 
            + z * 0.5f /* offset location by half of z - stagger */ 
            - z/2 ) /* integer z is divided - every other cell is moved back */
            * (HexMetrics.innerRadius * 2f);
        position.y = 0;
        position.z = z * (HexMetrics.outerRadius * 1.5f);

        // create land hex cell game object and position correctly
        HexCell cell = Instantiate<HexCell>(cellPrefab);
        cell.transform.SetParent(transform, false);
        cell.transform.localPosition = position;
        cell.SetCoordinates(HexCoordinates.FromOffsetCoordinates(x, z));
        cell.gameObject.name = ("Cell " + cell.GetCoordinatesVec());

        // create UI for grid coordinates
        TMP_Text label = Instantiate<TMP_Text>(cellLabelPrefab);
        label.name = ("Label " + cell.GetCoordinatesVec());
        label.rectTransform.SetParent(gridCanvas.transform, false);
        label.rectTransform.anchoredPosition = new Vector2(position.x, position.z);
        label.text = cell.GetCoordinates().ToStringOnSeperateLines();

        // record in dictionary
        cellDictionary.Add(cell.GetCoordinatesVec(), cell);

        // set cell states (campfire, obstacle, wooded, food)
        if (cell.GetCoordinatesVec() == new Vector3(0,0,0))
        {
            campCell = cell;
            cell.AddFeature(new CampfireFeature { });
            cell.Initialise();
        }
        else
        {
            if (Random.Range(0, 100) < (Mathf.Clamp01(hillAbundance) * 30))
            {
                cell.AddFeature(new ResourceProductionFeature(resourceProfile, (int)Random.Range(0, Mathf.Clamp01(stoneFertility) * 50)) { });
                cell.AddObstacle();
            }
            else if (Random.Range(0, 100) < (Mathf.Clamp01(woodsAbundance) * 80))
            {
                land.UpdateIsWooded(true);
                land.SetFertility(Random.Range(0, Mathf.Clamp01(landFertility) * 50) / 100f);
            }
            else if (Random.Range(0, 100) < (Mathf.Clamp01(foodAbundance) * 50))
            {
                cell.ChangeFood(1);
                land.SetFertility(Random.Range(0, Mathf.Clamp01(landFertility) * 50) /100f);
            }
            else
            {
                land.SetFertility(Random.Range(0, Mathf.Clamp01(landFertility) * 50)/100f);

            }
        }
    }

    #endregion

    public void UpdateResource()
    {
        foreach (Land cell in cellDictionary.Values)
        {
            if (Random.Range(0, 100) < Mathf.Clamp01(cell.Fertility)*100 && cell.CheckNavigable())
            {
                cell.ChangeFood(Random.Range(0, 3));
            }
        }
    }

    #region pathfinding/location

    // function for pathfinding
    public List<HexCell> GetNeighbours(HexCell cell)
    {
        // create variable to store neighbours
        List<HexCell> neighbours = new List<HexCell>();
        // loops per direction
        foreach (Vector3Int direction in neighbourDirections)
        {
            // create new position with direction offset vector
            Vector3 neighbourPosition = cell.GetCoordinatesVec() + direction;
            // check dictionary for hex cell with this coordinate
            if (cellDictionary.ContainsKey(neighbourPosition) && cellDictionary[neighbourPosition].CheckNavigable())
            {
                //Debug.Log("Cell at " + neighbourPosition + " is navigable");
                neighbours.Add(cellDictionary[neighbourPosition]);
            }
            else if(cellDictionary.ContainsKey(neighbourPosition))
            {
                //Debug.Log("Cell at " + neighbourPosition + " is not navigable");
            }
            else
            {
                //Debug.Log("No cell found at " + neighbourPosition);
            }
        }

        return neighbours;
    }

    public HexCell GetCampfireCell()
    {
        return campCell;
    }

    // return closest cell with food value above 0
    public HexCell FindClosestFood(HexCell start)
    { 
        if (start == null) { return null; }

        List<HexCell> foodCells = new List<HexCell>();

        for (int i = 0; i < cellDictionary.Count; i++)
        {
            if (cellDictionary.ElementAt(i).Value.HasFood())
            {
                foodCells.Add(cellDictionary.ElementAt(i).Value);
            }
        }

        if (foodCells.Count == 0) { return null; }

        float closestDist = Vector3.Distance(foodCells[0].transform.position, start.transform.position);
        HexCell closestFood = foodCells[0];
        for (int i = 1; i < foodCells.Count; i++)
        {
            if (Vector3.Distance(foodCells[i].transform.position, start.transform.position) < closestDist)
            {
                closestDist = Vector3.Distance(foodCells[i].transform.position, start.transform.position);
                closestFood = foodCells[i];
            }
        }

        return closestFood;
    }

    // return a random cell which is navigable
    public HexCell GetRandomNavigable()
    {
        HexCell navigablCell;
        while(true)
        {
            navigablCell = cellDictionary.ElementAt(Random.Range(0, cellDictionary.Count - 1)).Value;
            if (navigablCell != null) { return navigablCell; }
        }
    }

    #endregion
}
