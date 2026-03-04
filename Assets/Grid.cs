using UnityEngine;
using System.Collections.Generic;

public class Grid : MonoBehaviour
{
    
    public static Grid Instance;
    public Node prefab;
    public int width = 10, height = 10; 
    [Range(6, 10)] public float offset = 1f;
    [Range(1,10)]public float rayLength = 1f;
    private Node[,] _grid;
    [SerializeField] LayerMask _obstacleLayer;
    [SerializeField] LayerMask _healingZone;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        GenerateGrid();
    }

    private void GenerateGrid()
    {
        
        _grid = new Node[width, height];

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                var node = Instantiate(prefab, transform);
          
                node.transform.position = transform.position + new Vector3(x, 0, y) * offset;
                bool isBlocked = CheckObstacleAboveOrBelow(node.transform.position,_obstacleLayer);
                bool isHealingNode = CheckObstacleAboveOrBelow(node.transform.position,_healingZone);
                node.name = $"Node ({x}, {y})";
                node.Initialize(this, x, y,isBlocked,isHealingNode);
                _grid[x, y] = node;
            }
        }
        
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                _grid[x, y].UpdateNeighbords();
            }
        }
        
    }
    
    private bool CheckObstacleAboveOrBelow(Vector3 position,LayerMask obstacleLayer)
    {
        
        if (Physics.Raycast(position, Vector3.up, rayLength, obstacleLayer))
        {
            return true;
        }
        
        if (Physics.Raycast(position, Vector3.down, rayLength, obstacleLayer))
        {
            return true;
        }

        return false; 
    }

    public Node GetNode(int x, int y)
    {
        if (x < 0 || y < 0 || x >= width || y >= height)
            return null;

        Node targetNode = _grid[x, y];

        if (targetNode.Block)
        {
            targetNode = FindNearestNonBlockedNodeBfs(x, y);
        }

        return targetNode;
    }

    public Node GetNeighborNode(int x, int y)
    {
        if (x < 0 || y < 0 || x >= width || y >= height)
            return null;
        
        Node targetNode = _grid[x, y];
        if(targetNode.Block) return null;
        return targetNode;
    }
    
    private Node FindNearestNodeBfs(int startX, int startY, System.Predicate<Node> condition)
    {
        if (startX < 0 || startY < 0 || startX >= width || startY >= height)
            return null;

        Queue<Node> queue = new Queue<Node>();
        HashSet<Node> visited = new HashSet<Node>();

        Node startNode = _grid[startX, startY];
        if (startNode == null)
            return null;

        queue.Enqueue(startNode);

        Vector2Int[] directions = new Vector2Int[]
        {
            new Vector2Int(0, 1), 
            new Vector2Int(1, 0), 
            new Vector2Int(0, -1),
            new Vector2Int(-1, 0), 
            new Vector2Int(1, 1), 
            new Vector2Int(1, -1), 
            new Vector2Int(-1, 1),
            new Vector2Int(-1, -1)
        };

        while (queue.Count > 0)
        {
            Node current = queue.Dequeue();

            if (current == null || visited.Contains(current))
                continue;

            visited.Add(current);

            
            if (condition(current))
            {
                return current;
            }

          
            foreach (var dir in directions)
            {
                int neighborX = current.GridX + dir.x;
                int neighborY = current.GridY + dir.y;

                if (neighborX < 0 || neighborY < 0 || neighborX >= width || neighborY >= height)
                    continue;

                Node neighbor = _grid[neighborX, neighborY];
                if (neighbor != null && !visited.Contains(neighbor))
                {
                    queue.Enqueue(neighbor);
                }
            }
        }

        return null;
    }

    private Node FindNearestNonBlockedNodeBfs(int startX, int startY) => FindNearestNodeBfs(startX, startY, node => !node.Block);
    
    
    public Node GetNearestHealingNodeBfs(int startX, int startY) => FindNearestNodeBfs(startX, startY, node => node.IsHealingNode);
    

    

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;

        
        Vector3 start = transform.position;

       
        for (int x = 0; x <= width; x++)
        {
            Gizmos.DrawLine(
                start + new Vector3(x * offset, 0, 0),
                start + new Vector3(x * offset, 0, height * offset)
            );
        }

        for (int y = 0; y <= height; y++)
        {
            Gizmos.DrawLine(
                start + new Vector3(0, 0, y * offset),
                start + new Vector3(width * offset, 0, y * offset)
            );
        }

      
        if (_grid != null)
        {
            Gizmos.color = Color.green;
            foreach (var node in _grid)
            {
                if (node != null)
                    Gizmos.DrawSphere(node.transform.position, offset * 0.2f);
            }
        }
    }
}