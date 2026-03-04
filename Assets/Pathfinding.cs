using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pathfinding : MonoBehaviour
{
    public static Pathfinding Instance;
    [SerializeField] private LayerMask mask;
    private void Awake()
    {
        Instance = this;
    }

    public List<Node> CalculateAStar(Node startingNode, Node goalNode)
    {
        
        var frontier = new PriorityQueue<Node>();
        frontier.Enqueue(startingNode, 0);
        var cameFrom = new Dictionary<Node, Node>();
        var costSoFar = new Dictionary<Node, int>();
        costSoFar.Add(startingNode, 0);

        while (frontier.Count > 0)
        {
            var current = frontier.Dequeue();

            if (current == goalNode)
            {
                List<Node> path = new List<Node>();

                while (current != startingNode)
                {
                    path.Add(current);
                    current = cameFrom[current];
                }

                path.Add(current);
                path.Reverse();

                return path;
            }

            foreach (var node in current.GetNeighbors)
            {
                if (node.Block) continue;

                int newCost = costSoFar[current] + node.Cost;
                float priority = newCost + Vector3.Distance(node.transform.position, goalNode.transform.position);

                if (!costSoFar.ContainsKey(node))
                {
                    costSoFar.Add(node, newCost);
                    frontier.Enqueue(node, priority);
                    cameFrom.Add(node, current);
                }
                else if (costSoFar[node] > newCost)
                {
                    frontier.Enqueue(node, priority);
                    cameFrom[node] = current;
                    costSoFar[node] = newCost;
                }
            }
        }

        return new List<Node>();
    }
    public List<Node> CalculateTheta(Node startingNode, Node goalNode)
    {
            var path = CalculateAStar(startingNode, goalNode);
            if(path.Count < 2) return path;
    
            int current = 0;
    
            while(current + 2 < path.Count)
            {
                if (InLineOfSight(path[current].transform.position, path[current + 2].transform.position))
                    path.RemoveAt(current + 1);
                else
                    current ++;
            }
            return path;
    }
    
    public bool InLineOfSight(Vector3 start, Vector3 end)
    {
        var dir = end - start;
        bool hasObstacle = Physics.Raycast(start, dir.normalized, dir.magnitude, mask);
        return !hasObstacle;
    }
}