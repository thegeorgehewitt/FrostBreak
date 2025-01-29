using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

// pathfinding class
public class AStar : MonoBehaviour
{
    // generate paths between points
    public static List<HexCell> FindPath(HexCell startNode, HexCell endNode)
    {
        // define list of cells in current check
        List<HexCell> open = new List<HexCell>() { startNode };
        // define list of cells that have been checked
        List<HexCell> closed = new List<HexCell>();

        // hold reference to current cell calculating from
        HexCell current;

        // reset g value of first point
        startNode.g = 0;
        // set h to esimated distance to end
        startNode.h = GetEstimatedPathcost(startNode, endNode);

        // while there are cells left to check
        while (open.Any())
        {
            // oreder list to check by g values (and F if g are equal)
            open = open.OrderBy(x => x.F).ThenByDescending(x => x.g).ToList();
            current = open[0];

            // move point being checked from open to closed list so it isn't checked again
            closed.Add(current);
            open.Remove(current);

            // increment the current point's g value (to assign to next point in step)
            int g = current.g + 1;

            // if reached last node
            if (current == endNode)
            {
                // create list to hold final path
                List<HexCell> finalPath = new List<HexCell>();

                if (closed.Contains(endNode))
                {
                    // add final node to path
                    current = endNode;
                    finalPath.Add(current);

                    // work backwards through the checked points and assign the points with the correct g value to the final path
                    for (int i = endNode.g - 1; i >= 0; i--)
                    {
                        current = closed.Find(x => x.g == i && FindObjectOfType<HexGrid>().GetNeighbours(current).Contains(x));
                        if (current != null)
                                { finalPath.Add(current); }
                    }

                    // reverse order of final path as it was created form end to start
                    finalPath.Reverse();
                }

                return finalPath;
            }

            // find neighbours of current point
            List<HexCell> neighbours = FindObjectOfType<HexGrid>().GetNeighbours(current);
            foreach (HexCell neighbour in neighbours)
            {
                // if it's been checked, don't do anything else
                if (closed.Contains(neighbour))
                {
                    continue;
                }
                // if it's not been checked before, add it to the list to check, assinging g and h values
                if (!open.Contains(neighbour))
                {
                    neighbour.g = g;
                    neighbour.h = GetEstimatedPathcost(neighbour, endNode);
                    open.Add(neighbour);
                }
                // if already checked AND F value calculated here is lower than the previous, update g
                else if (neighbour.F > g + neighbour.H)
                {
                    neighbour.g = g;
                }
            }

            if (!open.Any())
            {
                //Debug.Log(startNode.name + " No available nodes");
            }
        }

        return null;
    }

    // distance to end (straight line)
    private static int GetEstimatedPathcost(HexCell current, HexCell end)
    {
        return (int)Vector3.Distance(current.transform.position, end.transform.position);
    }
}
