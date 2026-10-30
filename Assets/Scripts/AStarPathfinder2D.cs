using System.Collections.Generic;
using UnityEngine;

public class AStarPathfinder2D : MonoBehaviour
{
    public static AStarPathfinder2D Instance { get; private set; }

    [Header("Grid Settings")]
    [SerializeField] private Vector2 gridWorldSize = new Vector2(40f, 40f);
    [SerializeField] private float nodeRadius = 0.4f;
    [SerializeField] private LayerMask obstacleMask;
    [Tooltip("Walkability check box size in node diameters. Raise it (e.g. 1.6) so paths keep a body-width away from walls.")]
    [SerializeField] private float clearanceScale = 1.2f;
    [Tooltip("Max nodes one search may expand before giving up. Stops frame spikes when the target is unreachable.")]
    [SerializeField] private int maxExpandedNodes = 2000;

    private bool warnedSearchCap;

    private Node[,] grid;
    private float nodeDiameter;
    private int gridSizeX, gridSizeY;

    private class Node
    {
        public bool walkable;
        public Vector2 worldPosition;
        public int gridX, gridY;
        public int gCost, hCost;
        public Node parent;

        public int fCost => gCost + hCost;

        public Node(bool walkable, Vector2 worldPosition, int gridX, int gridY)
        {
            this.walkable = walkable;
            this.worldPosition = worldPosition;
            this.gridX = gridX;
            this.gridY = gridY;
        }
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        nodeDiameter = nodeRadius * 2f;
        gridSizeX = Mathf.RoundToInt(gridWorldSize.x / nodeDiameter);
        gridSizeY = Mathf.RoundToInt(gridWorldSize.y / nodeDiameter);
        CreateGrid();
    }

    public void CreateGrid()
    {
        grid = new Node[gridSizeX, gridSizeY];
        Vector2 worldBottomLeft = (Vector2)transform.position - Vector2.right * gridWorldSize.x / 2f - Vector2.up * gridWorldSize.y / 2f;

        for (int x = 0; x < gridSizeX; x++)
        {
            for (int y = 0; y < gridSizeY; y++)
            {
                Vector2 worldPoint = worldBottomLeft + Vector2.right * (x * nodeDiameter + nodeRadius) + Vector2.up * (y * nodeDiameter + nodeRadius);
                bool walkable = !Physics2D.OverlapBox(worldPoint, Vector2.one * (nodeDiameter * clearanceScale), 0f, obstacleMask);
                grid[x, y] = new Node(walkable, worldPoint, x, y);
            }
        }
    }

    public List<Vector2> FindPath(Vector2 startPos, Vector2 targetPos)
    {
        if (grid == null) return null;

        // Outside the grid the node lookup clamps to the border, which sends Wotch toward the grid edge.
        // Return no path instead; Wotch then flies straight at its target.
        if (!IsInsideGrid(startPos) || !IsInsideGrid(targetPos)) return null;

        Node startNode = NodeFromWorldPoint(startPos);
        Node targetNode = NodeFromWorldPoint(targetPos);

        // Fallback: If start node overlaps terrain, find nearest walkable node
        if (startNode != null && !startNode.walkable)
        {
            startNode = GetNearestWalkableNode(startNode);
        }

        // Fallback: If target node overlaps terrain, find nearest walkable node
        if (targetNode != null && !targetNode.walkable)
        {
            targetNode = GetNearestWalkableNode(targetNode);
        }

        if (startNode == null || targetNode == null) return null;

        // Nodes are reused between searches - clear leftovers from the previous path
        startNode.gCost = 0;
        startNode.hCost = 0;
        startNode.parent = null;

        List<Node> openSet = new List<Node> { startNode };
        HashSet<Node> openLookup = new HashSet<Node> { startNode }; // O(1) "is it in openSet" check
        HashSet<Node> closedSet = new HashSet<Node>();
        int expanded = 0;

        while (openSet.Count > 0)
        {
            // Unreachable target = the search floods the whole grid. Bail out instead of stalling the frame.
            if (++expanded > maxExpandedNodes)
            {
                if (!warnedSearchCap)
                {
                    warnedSearchCap = true;
                    Debug.LogWarning($"A* gave up after {maxExpandedNodes} nodes: {startPos} -> {targetPos} is probably unreachable or outside the grid.");
                }
                return null;
            }

            Node currentNode = openSet[0];
            for (int i = 1; i < openSet.Count; i++)
            {
                if (openSet[i].fCost < currentNode.fCost || (openSet[i].fCost == currentNode.fCost && openSet[i].hCost < currentNode.hCost))
                {
                    currentNode = openSet[i];
                }
            }

            openSet.Remove(currentNode);
            openLookup.Remove(currentNode);
            closedSet.Add(currentNode);

            if (currentNode == targetNode)
            {
                return RetracePath(startNode, targetNode);
            }

            foreach (Node neighbor in GetNeighbors(currentNode))
            {
                if (!neighbor.walkable || closedSet.Contains(neighbor)) continue;

                int newMovementCostToNeighbor = currentNode.gCost + GetDistance(currentNode, neighbor);
                if (newMovementCostToNeighbor < neighbor.gCost || !openLookup.Contains(neighbor))
                {
                    neighbor.gCost = newMovementCostToNeighbor;
                    neighbor.hCost = GetDistance(neighbor, targetNode);
                    neighbor.parent = currentNode;

                    if (openLookup.Add(neighbor)) openSet.Add(neighbor);
                }
            }
        }

        return null;
    }
    // Searches outward ring by ring and returns the closest walkable node (old version only checked 1 ring, first hit)
    private Node GetNearestWalkableNode(Node node, int maxRadius = 4)
    {
        Node best = null;
        float bestSqr = float.MaxValue;

        for (int r = 1; r <= maxRadius && best == null; r++)
        {
            for (int x = -r; x <= r; x++)
            {
                for (int y = -r; y <= r; y++)
                {
                    if (Mathf.Abs(x) != r && Mathf.Abs(y) != r) continue; // ring cells only

                    int cx = node.gridX + x;
                    int cy = node.gridY + y;
                    if (cx < 0 || cx >= gridSizeX || cy < 0 || cy >= gridSizeY) continue;

                    Node candidate = grid[cx, cy];
                    if (!candidate.walkable) continue;

                    float sqr = (candidate.worldPosition - node.worldPosition).sqrMagnitude;
                    if (sqr < bestSqr)
                    {
                        bestSqr = sqr;
                        best = candidate;
                    }
                }
            }
        }

        return best;
    }

    private List<Vector2> RetracePath(Node startNode, Node endNode)
    {
        List<Vector2> path = new List<Vector2>();
        Node currentNode = endNode;

        while (currentNode != startNode)
        {
            path.Add(currentNode.worldPosition);
            currentNode = currentNode.parent;
        }

        path.Reverse();
        return path;
    }

    // Reused buffer: avoids allocating a new list for every expanded node
    private readonly List<Node> neighborBuffer = new List<Node>(8);

    private List<Node> GetNeighbors(Node node)
    {
        neighborBuffer.Clear();

        for (int x = -1; x <= 1; x++)
        {
            for (int y = -1; y <= 1; y++)
            {
                if (x == 0 && y == 0) continue;

                int checkX = node.gridX + x;
                int checkY = node.gridY + y;

                if (checkX < 0 || checkX >= gridSizeX || checkY < 0 || checkY >= gridSizeY) continue;

                // No corner cutting: a diagonal step needs both side cells open
                if (x != 0 && y != 0 &&
                    (!grid[node.gridX + x, node.gridY].walkable || !grid[node.gridX, node.gridY + y].walkable)) continue;

                neighborBuffer.Add(grid[checkX, checkY]);
            }
        }

        return neighborBuffer;
    }

    private bool IsInsideGrid(Vector2 worldPosition)
    {
        Vector2 local = worldPosition - (Vector2)transform.position;
        return Mathf.Abs(local.x) <= gridWorldSize.x * 0.5f && Mathf.Abs(local.y) <= gridWorldSize.y * 0.5f;
    }

    private Node NodeFromWorldPoint(Vector2 worldPosition)
    {
        Vector2 localPos = worldPosition - (Vector2)transform.position;
        float percentX = Mathf.Clamp01((localPos.x + gridWorldSize.x / 2f) / gridWorldSize.x);
        float percentY = Mathf.Clamp01((localPos.y + gridWorldSize.y / 2f) / gridWorldSize.y);

        int x = Mathf.RoundToInt((gridSizeX - 1) * percentX);
        int y = Mathf.RoundToInt((gridSizeY - 1) * percentY);
        return grid[x, y];
    }

    private int GetDistance(Node nodeA, Node nodeB)
    {
        int dstX = Mathf.Abs(nodeA.gridX - nodeB.gridX);
        int dstY = Mathf.Abs(nodeA.gridY - nodeB.gridY);

        if (dstX > dstY) return 14 * dstY + 10 * (dstX - dstY);
        return 14 * dstX + 10 * (dstY - dstX);
    }
}