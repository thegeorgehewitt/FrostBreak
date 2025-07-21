using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HexGrid : MonoBehaviour
{
    // define size of grid
    private readonly int height = 30;
    private readonly int width = 30;

    [Header("HexCell")]
    [SerializeField] private HexCell cellPrefab;
    [SerializeField] private Land landPrefab;
    [SerializeField] private GameObject cloudPrefab;
    [SerializeField] private TMP_Text cellLabelPrefab;
    [SerializeField] private Mesh defaultMesh;
    [SerializeField] private GameObject storePrefab;

    [Header("Environment")]
    [SerializeField] private int numberOfVillages = 1;
    [SerializeField] private float hillAbundance = 20;
    [SerializeField] private float woodsAbundance = 40;
    [SerializeField] private float landFertility = 0.6f;

    private Dictionary<VillageManager, HexCell> campCells = new();
    [SerializeField] private GameObject villageManagerPrefab;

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

        int xOffset = width / 2;
        int zOffset = height / 2;

        for (int z = 0; z < 60; z++)
        {
            for (int x = 0; x < 60; x++)
            {
                if (x < (30 + width/2) && x > (30 - width/2) && z < (30 + height / 2) && z > (30 - height / 2)) CreateCell(x - xOffset, z - zOffset);
                else CreateCloudCell(x - xOffset, z - zOffset);
            }
        }

        //for (int z = height; z < 200; z++)
        //{
        //    for(int x = width; x < 200; x++)
        //    {
        //        CreateCloudCell(x - xOffset, z - zOffset);
        //    }
        //}
        #endregion

        HashSet<HexCell> usedCampCells = new HashSet<HexCell>();

        for (int i = 0; i < numberOfVillages; i++)
        {
            VillageManager newVillage = Instantiate(villageManagerPrefab).GetComponent<VillageManager>();

            // multiple attempts to find unique
            for (int j = 0; j < 10; j++)
            {
                HexCell selectedCell = cellDictionary.Values.ElementAt(Random.Range(0, cellDictionary.Count));

                if (usedCampCells.Contains(selectedCell)) continue;

                campCells.Add(newVillage, selectedCell);
                usedCampCells.Add(selectedCell);
                break;
            }
        }

        foreach (HexCell cell in cellDictionary.Values)
        {
            if (cell is not Land land) continue;

            if (usedCampCells.Contains(land))
            {
                Instantiate(storePrefab, land.transform);
                land.SetCampfire();
                land.Initialise();
                land.SetFertility(0f);
            }
            else
            {
                int hillChance = Mathf.RoundToInt(Mathf.Clamp01(hillAbundance) * 30);
                int woodsChance = Mathf.RoundToInt(Mathf.Clamp01(woodsAbundance) * 80);

                int roll = Random.Range(0, 100);

                if (roll < hillChance)
                {
                    land.AddObstacle();
                    land.SetFertility(0f);
                }
                else if (roll < woodsChance)
                {
                    land.SetUpResources(new Dictionary<ResourceType, int> {
                    { ResourceType.Wood, 5 }, { ResourceType.Food, 0 }
                    });

                    land.UpdateIsWooded(true);

                    float fertility = Random.Range(0, 0.3f /*Mathf.Clamp01(landFertility) * 0.5f*/ );
                    land.SetFertility(fertility);

                    if (fertility > 0.15f)
                    {
                        land.UpdateResource(ResourceType.Food, 1);
                    }
                }
                else
                {
                    land.SetFertility(0f);
                }

                land.SetStoneAbundance(Random.Range(0f, 1f));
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

    private void CreateCloudCell(int x, int z)
    {
        // define positin with offset for hexgrid
        Vector3 position;
        position.x = (x
            + z * 0.5f /* offset location by half of z - stagger */
            - z / 2) /* integer z is divided - every other cell is moved back */
            * (HexMetrics.innerRadius * 2f);
        position.y = Random.Range(0.0f, 0.5f);
        position.z = z * (HexMetrics.outerRadius * 1.5f);

        GameObject cloud = Instantiate<GameObject>(cloudPrefab);
        cloud.transform.localPosition = position;
        cloud.transform.parent = gridCanvas.transform;
    }

    #endregion

    public void UpdateResource()
    {
        foreach (Land land in cellDictionary.Values.Cast<Land>())
        {
            if (Random.Range(0, 100)/100 < Mathf.Clamp01(land.Fertility) && (land.GetIsWooded() || land.IsFarmland))
            {
                land.UpdateResource(ResourceType.Food, Random.Range(1, 2));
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

    // return closest cell with given resource value above 0
    public HexCell FindClosestResource(HexCell start, ResourceType type, VillageManager village)
    {
        if (start == null) return null;

        HexCell closestResource = null;
        float smallestDist = float.MaxValue;
        Vector3 startPos = start.transform.position;

        foreach (var entry in cellDictionary)
        {
            HexCell cell = entry.Value;

            if (campCells.Values.Contains(cell)) continue;

            float sqrDist = (cell.transform.position - startPos).sqrMagnitude;
            if (sqrDist > smallestDist) continue;

            if (cell.HasResource(type) && (cell.GetManager() == null || cell.GetManager() == village))
            {
                if (closestResource == null || !(closestResource as Land).IsFarmland || (cell as Land).IsFarmland )
                {
                    smallestDist = sqrDist;
                    closestResource = cell;
                }
            }
        }

        return closestResource;
    }
    //{
    //    if (start == null) return null;

    //    Queue<HexCell> queue = new Queue<HexCell>();
    //    HashSet<HexCell> visited = new HashSet<HexCell>();

    //    queue.Enqueue(start);
    //    visited.Add(start);

    //    while (queue.Count > 0)
    //    {
    //        HexCell current = queue.Dequeue();

    //        // Skip camp cells
    //        if (!campCells.Values.Contains(current))
    //        {
    //            // Resource check
    //            if (current.HasResource(type) && (current.GetManager() == null || current.GetManager() == village))
    //            {
    //                return current; // This is the closest match
    //            }
    //        }

    //        // Enqueue neighbors
    //        List<HexCell> neighbours = GetNeighbours(current);
    //        foreach (HexCell neighbor in neighbours)
    //        {
    //            if (neighbor != null && !visited.Contains(neighbor))
    //            {
    //                visited.Add(neighbor);
    //                queue.Enqueue(neighbor);
    //            }
    //        }
    //    }

    //    return null; // No resource found
    //}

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
        List<HexCell> neighbours = new List<HexCell>();
        List<(Land cell, float value)> scoredCells = new();

        foreach (HexCell cell in cellDictionary.Values)
        {
            if (cell is Land land && land.CheckNavigable() && !land.BuildBlocked())
            {
                float value = 0;

                neighbours = GetNeighbours(cell);

                foreach (HexCell neighbour in neighbours)
                {
                    if (neighbour is Land neighbourLand && !neighbourLand.IsFarmland && !neighbourLand.BuildBlocked())
                    {
                        value++;
                        if (!(neighbourLand).GetIsWooded())
                        {
                            value++;
                        }
                    }
                }

                if (value == 0) continue;

                float distance = AStar.GetEstimatedPathcost(cell, campCells[village]);

                if (distance < 3) continue;

                if (distance < 30)
                {
                    value += ((30 - distance)/4);
                }

                scoredCells.Add((land, value));
            }
        }

        if (scoredCells.Count > 0)
        {
            var best = scoredCells.OrderByDescending(s => s.value).First();
            best.cell.PlaceFarm();
            best.cell.SetManager(village);

            foreach(Vector3Int direction in neighbourDirections)
            {
                // create new position with direction offset vector
                Vector3 neighbourPosition = best.cell.GetCoordinatesVec() + direction;
                // check dictionary for hex cell with this coordinate
                if (cellDictionary.TryGetValue(neighbourPosition, out HexCell neighbourCell) && neighbourCell.CheckNavigable() && neighbourCell is Land landNeighbour && !landNeighbour.BuildBlocked())
                {
                    neighbourCell.UpdateResource(ResourceType.Food, 1);
                    landNeighbour.PlaceFarmLand();
                    landNeighbour.SetManager(village);
                }
            }
        }
    }

    public void PlaceMine(VillageManager village)
    {
        List<(Land cell, float value)> scoredCells = new();

        foreach (var cell in cellDictionary.Values)
        {
            if (cell.BuildBlocked() || !(cell is Land landCell) || landCell.IsFarmland)
                continue;

            float value = landCell.StoneAbundance;

            foreach (HexCell neighbour in GetNeighbours(cell))
            {
                if (neighbour is Land neighbourLand && neighbourLand.StoneAbundance > 0)
                {
                    value += neighbourLand.StoneAbundance;
                    if (!neighbourLand.GetIsWooded())
                    {
                        value += 1f;
                    }
                }
            }

            if (value == 0f) continue;

            float distance = AStar.GetEstimatedPathcost(cell, campCells[village]);

            if (distance < 3f) continue;

            if (distance < 30f)
            {
                value += (30f - distance) / 4f;
            }

            scoredCells.Add((landCell, value));
        }

        if (scoredCells.Count > 0)
        {
            var best = scoredCells.OrderByDescending(c => c.value).First();

            float stoneQuantity = best.cell.StoneAbundance * 5f;

            foreach (Vector3Int direction in neighbourDirections)
            {
                Vector3 neighbourPosition = best.cell.GetCoordinatesVec() + direction;

                if (cellDictionary.TryGetValue(neighbourPosition, out HexCell neighbourCell) &&
                    neighbourCell is Land neighbourLand)
                {
                    stoneQuantity += neighbourLand.StoneAbundance * 5f;
                    neighbourLand.SetStoneAbundance(0f);
                }
            }

            best.cell.PlaceMine((int)stoneQuantity);
            best.cell.SetManager(village);
        }

    }

    public Land PlaceHouse(VillageManager village)
    {
        Land bestCell = null;
        float bestValue = float.MinValue;

        foreach (HexCell cell in cellDictionary.Values)
        {
            if (cell.BuildBlocked() || !(cell is Land land))
                continue;

            float value = 0;

            if (!land.GetIsWooded())
                value += 5;

            float distance = AStar.GetEstimatedPathcost(cell, campCells[village]);

            if (distance < 3) continue;

            if (distance < 30)
            {
                value += (30 - distance) / 4f;
            }

            if (value > bestValue)
            {
                bestValue = value;
                bestCell = land;
            }
        }

        if (bestCell != null)
        {
            bestCell.PlaceHouse();
            bestCell.SetManager(village);
        }

        return bestCell;
    }

    public void UpgradeHouse(Land house)
    {
        house.UpgradeHouse();
    }

    #endregion
}
