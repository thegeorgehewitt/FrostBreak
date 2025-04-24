using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HexGrid : MonoBehaviour
{
    // define size of grid
    private readonly int height = 30;
    private readonly int width = 20;

    [Header("HexCell")]
    [SerializeField] private HexCell cellPrefab;
    [SerializeField] private Land landPrefab;
    [SerializeField] private TMP_Text cellLabelPrefab;
    [SerializeField] private Mesh defaultMesh;
    [SerializeField] private GameObject storePrefab;

    [Header("Environment")]
    [SerializeField] private int numberOfVillages = 1;
    [SerializeField] private float hillAbundance = 20;
    [SerializeField] private float woodsAbundance = 40;
    [SerializeField] private float foodAbundance = 10;
    [SerializeField] private float landFertility = 60;

    List<Vector3> campfirePositions = new List<Vector3>();
    private Dictionary<VillageManager, HexCell> campCells = new();
    [SerializeField] private GameObject villageManagerPrefab;
    //[SerializeField] private GameObject villageInfoContainer;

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

        #region Create Blank Grid
        gridCanvas = GetComponentInChildren<Canvas>();

        for (int z = 0; z < height; z++)
        {
            for (int x = 0; x < width; x++)
            {
                CreateCell(x-width/2, z-height/2);
            }
        }
#endregion

        for (int i = 0; i < numberOfVillages; i++)
        {
            VillageManager newVillage = Instantiate(villageManagerPrefab).GetComponent<VillageManager>();

            for (int j = 0; j < 5; j++)
            {
                HexCell selectedCell = cellDictionary.Values.ElementAt(Random.Range(0, cellDictionary.Count));

                if (campCells.Values.Contains(selectedCell)) continue;

                campCells.Add(newVillage, selectedCell);
                break;
            }
        }

        foreach (Land land in cellDictionary.Values)
        {
            if (campCells.Values.ToList().Contains(land))
            {
                Instantiate<GameObject>(storePrefab, land.transform);
                land.SetCampfire();
                land.Initialise();
                land.SetFertility(0f);
            }
            else
            { 
                if (Random.Range(0, 100) < (Mathf.Clamp01(hillAbundance) * 30))
                {
                    land.AddObstacle();
                    land.SetFertility(0f);
                }
                else if (Random.Range(0, 100) < (Mathf.Clamp01(woodsAbundance) * 80))
                {
                    land.SetUpResources(new Dictionary<ResourceType, int> { { ResourceType.Wood, 5 }, { ResourceType.Food, 0 } });
                    land.UpdateIsWooded(true);
                    land.SetFertility(Random.Range(0, Mathf.Clamp01(landFertility) * 50) / 100f);
                    if (land.Fertility > 0.1)
                    {
                        land.UpdateResource(ResourceType.Food, 1);
                    }
                }
                land.StoneAbundance = 0.5f;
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
        Land land = Instantiate<Land>(landPrefab);
        land.transform.SetParent(transform, false);
        land.transform.localPosition = position;
        land.SetCoordinates(HexCoordinates.FromOffsetCoordinates(x, z));
        land.gameObject.name = ("Cell " + land.GetCoordinatesVec());

        // create UI for grid coordinates
        TMP_Text label = Instantiate<TMP_Text>(cellLabelPrefab);
        label.name = ("Label " + land.GetCoordinatesVec());
        label.rectTransform.SetParent(gridCanvas.transform, false);
        label.rectTransform.anchoredPosition = new Vector2(position.x, position.z);
        label.text = land.GetCoordinates().ToStringOnSeperateLines();

        // record in dictionary
        cellDictionary.Add(land.GetCoordinatesVec(), land);
    }

    #endregion

    public void UpdateResource()
    {
        foreach (Land land in cellDictionary.Values)
        {
            if (Random.Range(0, 100)/100 < Mathf.Clamp01(land.Fertility) && land.CheckNavigable())
            {
                land.UpdateResource(ResourceType.Food, Random.Range(0, 3));
            }
        }
    }

    public void ProgressTime()
    {
        foreach (Land land in cellDictionary.Values)
        {
            land.ProgressTime();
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
                neighbours.Add(cellDictionary[neighbourPosition]);
            }
        }

        return neighbours;
    }

    public HexCell GetCampfireCell(VillageManager village)
    {
        return campCells[village];
    }

    // return closest cell with food value above 0
    public HexCell FindClosestResource(HexCell start, ResourceType type, VillageManager village)
    { 
        if (start == null) { return null; }

        List<HexCell> resourceCells = new List<HexCell>();

        for (int i = 0; i < cellDictionary.Count; i++)
        {
            if (cellDictionary.ElementAt(i).Value.HasResource(type) && (cellDictionary.ElementAt(i).Value.GetManager() == village || cellDictionary.ElementAt(i).Value.GetManager() == null))
            {
                resourceCells.Add(cellDictionary.ElementAt(i).Value);
            }
        }

        if (resourceCells.Count == 0) { return null; }

        float closestDist = Vector3.Distance(resourceCells[0].transform.position, start.transform.position);
        HexCell closestResource = resourceCells[0];
        for (int i = 1; i < resourceCells.Count; i++)
        {
            if (Vector3.Distance(resourceCells[i].transform.position, start.transform.position) < closestDist)
            {
                closestDist = Vector3.Distance(resourceCells[i].transform.position, start.transform.position);
                closestResource = resourceCells[i];
            }
        }

        return closestResource;
    }

    // return a random cell which is navigable
    public HexCell GetRandomNavigable()
    {
        HexCell navigablCell;
        while(true)
        {
            navigablCell = cellDictionary.ElementAt(Random.Range(0, cellDictionary.Count - 1)).Value;
            if (navigablCell != null && navigablCell.CheckNavigable()) { return navigablCell; }
        }
    }

    public void PlaceFarm(VillageManager village)
    {
        List<Land> potentialCells = new List<Land>();
        List<float> cellValues = new List<float>();

        foreach (HexCell cell in cellDictionary.Values)
        {
            if (cell.CheckNavigable() && cell.BuildBlocked() && cell is Land)
            {
                potentialCells.Add(cell as Land);
                cellValues.Add(0);

                List<HexCell> neighbours = GetNeighbours(cell);

                foreach (HexCell neighbour in neighbours)
                {
                    if (neighbour is Land && !(neighbour as Land).IsFarmland && !(neighbour as Land).BuildBlocked())
                    {
                        cellValues[potentialCells.IndexOf(cell as Land)]++;
                        if (!(neighbour as Land).GetIsWooded())
                        {
                            cellValues[potentialCells.IndexOf(cell as Land)]++;
                        }
                    }
                }

                if (cellValues[potentialCells.IndexOf(cell as Land)] == 0)
                {
                    cellValues.RemoveAt(cellValues.Count - 1);
                    potentialCells.RemoveAt(potentialCells.Count - 1);
                    continue;
                }

                float distance = AStar.GetEstimatedPathcost(cell, campCells[village]);

                if (distance < 3)
                {
                    cellValues.RemoveAt(cellValues.Count - 1);
                    potentialCells.RemoveAt(potentialCells.Count - 1);
                    continue;
                }

                if (distance < 30)
                {
                    cellValues[potentialCells.IndexOf(cell as Land)] += ((30 - distance)/4);
                }
            }
        }

        if (potentialCells.Count > 0)
        {
            for (int i = (int)Mathf.Ceil(cellValues.Max()); i > 0; i--)
            {
                if (cellValues.Contains(i))
                {
                    int cellIndex = cellValues.IndexOf(i);

                    potentialCells[cellIndex].PlaceFarm();
                    potentialCells[cellIndex].SetManager(village);

                    foreach (Vector3Int direction in neighbourDirections)
                    {
                        // create new position with direction offset vector
                        Vector3 neighbourPosition = potentialCells[cellIndex].GetCoordinatesVec() + direction;
                        // check dictionary for hex cell with this coordinate
                        if (cellDictionary.ContainsKey(neighbourPosition) && cellDictionary[neighbourPosition].CheckNavigable() && cellDictionary[neighbourPosition] is Land && !(cellDictionary[neighbourPosition] as Land).BuildBlocked())
                        {
                            cellDictionary[neighbourPosition].SetUpResources(new Dictionary<ResourceType, int>() { { ResourceType.Food, 0 } });
                            (cellDictionary[neighbourPosition] as Land).PlaceFarmLand();
                            potentialCells[cellIndex].SetManager(village);
                        }
                    }

                    break;
                }
            }
        }
    }

    public void PlaceMine(VillageManager village)
    {
        List<Land> potentialCells = new List<Land>();
        List<float> cellValues = new List<float>();
        float stoneQuantity = 0;

        foreach (HexCell cell in cellDictionary.Values)
        {
            if (!cell.BuildBlocked() && cell is Land && !(cell as Land).IsFarmland)
            {
                potentialCells.Add(cell as Land);
                cellValues.Add(0);

                cellValues[potentialCells.IndexOf(cell as Land)] += (cell as Land).StoneAbundance;

                List<HexCell> neighbours = GetNeighbours(cell);

                foreach (HexCell neighbour in neighbours)
                {
                    if (neighbour is Land && (neighbour as Land).StoneAbundance > 0)
                    {
                        cellValues[potentialCells.IndexOf(cell as Land)] += (neighbour as Land).StoneAbundance;
                        if (!(neighbour as Land).GetIsWooded())
                        {
                            cellValues[potentialCells.IndexOf(cell as Land)]++;
                        }
                    }
                }

                if (cellValues[potentialCells.IndexOf(cell as Land)] == 0)
                {
                    cellValues.RemoveAt(cellValues.Count - 1);
                    potentialCells.RemoveAt(potentialCells.Count - 1);
                    continue;
                }

                float distance = AStar.GetEstimatedPathcost(cell, campCells[village]);

                if (distance < 3)
                {
                    cellValues.RemoveAt(cellValues.Count - 1);
                    potentialCells.RemoveAt(potentialCells.Count - 1);
                    continue;
                }

                if (distance < 30)
                {
                    cellValues[potentialCells.IndexOf(cell as Land)] += ((30 - distance) / 4);
                }
            }
        }

        if (potentialCells.Count > 0)
        {
            for (int i = (int)Mathf.Ceil(cellValues.Max()); i > 0; i--)
            {
                if (cellValues.Contains(i))
                {
                    int cellIndex = cellValues.IndexOf(i);

                    stoneQuantity += potentialCells[cellIndex].StoneAbundance * 5;

                    foreach (Vector3Int direction in neighbourDirections)
                    {
                        // create new position with direction offset vector
                        Vector3 neighbourPosition = potentialCells[cellIndex].GetCoordinatesVec() + direction;
                        // check dictionary for hex cell with this coordinate
                        if (cellDictionary.ContainsKey(neighbourPosition) && cellDictionary[neighbourPosition] is Land)
                        {
                            stoneQuantity += (cellDictionary[neighbourPosition] as Land).StoneAbundance * 5;
                            (cellDictionary[neighbourPosition] as Land).StoneAbundance = 0f;
                        }
                    }

                    potentialCells[cellIndex].PlaceMine((int)stoneQuantity);
                    potentialCells[cellIndex].SetManager(village);

                    break;
                }
            }
        }
    }

    public Land PlaceHouse(VillageManager village)
    {
        List<Land> potentialCells = new List<Land>();
        List<float> cellValues = new List<float>();

        foreach (HexCell cell in cellDictionary.Values)
        {
            if (!cell.BuildBlocked() && cell is Land)
            {
                potentialCells.Add(cell as Land);
                cellValues.Add(0);

                if (!(cell as Land).GetIsWooded())
                {
                    cellValues[potentialCells.IndexOf(cell as Land)] += 5;
                }

                float distance = AStar.GetEstimatedPathcost(cell, campCells[village]);

                if (distance < 3)
                {
                    cellValues.RemoveAt(cellValues.Count - 1);
                    potentialCells.RemoveAt(potentialCells.Count - 1);
                    continue;
                }

                if (distance < 30)
                {
                    cellValues[potentialCells.IndexOf(cell as Land)] += ((30 - distance) / 4);
                }
            }
        }

        if (potentialCells.Count > 0)
        {
            for (int i = (int)Mathf.Ceil(cellValues.Max()); i > 0; i--)
            {
                if (cellValues.Contains(i))
                {
                    int cellIndex = cellValues.IndexOf(i);

                    potentialCells[cellIndex].PlaceHouse();

                    potentialCells[cellIndex].SetManager(village);

                    return potentialCells[cellIndex];
                }
            }
        }

        return null;
    }

    public void UpgradeHouse(Land house)
    {
        house.UpgradeHouse();
    }

    #endregion
}
