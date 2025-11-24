using System.Collections.Generic;
using UnityEngine;

public class GridManager : MonoBehaviour
{
    [System.Serializable]
    public class Node
    {
        public int x;
        public int y;
        public bool isWalkable;
        public Vector3 worldPos;

        public Node(int x, int y, bool isWalkable, Vector3 worldPos)
        {
            this.x = x;
            this.y = y;
            this.isWalkable = isWalkable;
            this.worldPos = worldPos;
        }
    }

    [Header("Grid Settings")]
    public int width = 20;
    public int height = 20;
    public float cellSize = 10f;

    [Header("Obstacles")]
    public LayerMask unwalkableMask;

    private Node[,] grid;

    void Awake()
    {
        GenerateGrid();
    }

    void GenerateGrid()
    {
        grid = new Node[width, height];

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector3 worldPoint = new Vector3(x * cellSize, 0, y * cellSize);
                bool isWalkable = !Physics.CheckSphere(worldPoint, cellSize * 0.4f, unwalkableMask);
                grid[x, y] = new Node(x, y, isWalkable, worldPoint);
            }
        }
    }

    public Node GetNode(Vector3 worldPos)
    {
        int x = Mathf.RoundToInt(worldPos.x / cellSize);
        int y = Mathf.RoundToInt(worldPos.z / cellSize);

        if (x >= 0 && x < width && y >= 0 && y < height)
        {
            return grid[x, y];
        }

        return null;
    }

    public List<Node> GetNeighbours(Node node)
    {
        List<Node> neighbours = new List<Node>();

        int[,] directions = new int[,]
        {
            { 0, 1 },
            { 1, 0 },
            { 0, -1 },
            { -1, 0 }
        };

        for (int i = 0; i < directions.GetLength(0); i++)
        {
            int checkX = node.x + directions[i, 0];
            int checkY = node.y + directions[i, 1];

            if (checkX >= 0 && checkX < width && checkY >= 0 && checkY < height)
            {
                neighbours.Add(grid[checkX, checkY]);
            }
        }

        return neighbours;
    }

    void OnDrawGizmos()
    {
        if (grid == null) return;

        foreach (Node node in grid)
        {
            Gizmos.color = node.isWalkable ? Color.white : Color.red;
            Gizmos.DrawCube(node.worldPos, Vector3.one * (cellSize * 0.5f));
        }
    }
}
