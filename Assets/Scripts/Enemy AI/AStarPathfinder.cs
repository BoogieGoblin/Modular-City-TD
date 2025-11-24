using System.Collections.Generic;
using UnityEngine;

public class AStarPathfinder
{
    public static List<GridManager.Node> FindPath(GridManager grid, Vector3 start, Vector3 end)
    {
        var startNode = grid.GetNode(start);
        var endNode = grid.GetNode(end);

        if (startNode == null || endNode == null)
        {
            Debug.LogError($"Start or End node is null. Start: {start}, End: {end}");
            return null;
        }

        var open = new List<GridManager.Node> { startNode };
        var closed = new HashSet<GridManager.Node>();

        var cameFrom = new Dictionary<GridManager.Node, GridManager.Node>();
        var gScore = new Dictionary<GridManager.Node, float>();
        var fScore = new Dictionary<GridManager.Node, float>();

        gScore[startNode] = 0;
        fScore[startNode] = Vector3.Distance(startNode.worldPos, endNode.worldPos);

        while (open.Count > 0)
        {
            open.Sort((a, b) => fScore.GetValueOrDefault(a, float.MaxValue).CompareTo(fScore.GetValueOrDefault(b, float.MaxValue)));
            var current = open[0];

            if (current == endNode)
                return ReconstructPath(cameFrom, current);

            open.Remove(current);
            closed.Add(current);

            foreach (var neighbor in grid.GetNeighbours(current))
            {
                if (!neighbor.isWalkable || closed.Contains(neighbor)) continue;

                float tentativeGScore = gScore[current] + Vector3.Distance(current.worldPos, neighbor.worldPos);

                if (!open.Contains(neighbor))
                    open.Add(neighbor);
                else if (tentativeGScore >= gScore.GetValueOrDefault(neighbor, float.MaxValue))
                    continue;

                cameFrom[neighbor] = current;
                gScore[neighbor] = tentativeGScore;
                fScore[neighbor] = gScore[neighbor] + Vector3.Distance(neighbor.worldPos, endNode.worldPos);
            }
        }

        Debug.LogWarning("Path not found!");
        return null;
    }

    static List<GridManager.Node> ReconstructPath(Dictionary<GridManager.Node, GridManager.Node> cameFrom, GridManager.Node current)
    {
        var path = new List<GridManager.Node> { current };
        while (cameFrom.ContainsKey(current))
        {
            current = cameFrom[current];
            path.Insert(0, current);
        }
        return path;
    }
}
