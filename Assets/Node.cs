using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class Node : MonoBehaviour
{
    [FormerlySerializedAs("_neighbords")] [SerializeField] List<Node> _neighbors = new();
    [SerializeField] int _cost;
    [HideInInspector]public List<Node> Neighbors { get; private set; } 
    public int Cost { get => _cost; set => _cost = value; }

    public bool Block ;
    public  bool IsHealingNode ;
    int _x, _y;
    public int GridX; 
    public int GridY;
    Grid _grid;
    public void Initialize(Grid grid, int x, int y,bool isBlocked,bool isHealingNode)
    {
        _x = x;
        _y = y;
        GridX = x;
        GridY = y;
        _grid = grid;
        Block = isBlocked;
        IsHealingNode = isHealingNode;
        Cost = isBlocked ? int.MaxValue : Random.Range(1,5);
        Neighbors = new List<Node>();
    }
    
    public void UpdateNeighbords()
    {
        _neighbors.Clear();
        AddNeighbord(_grid.GetNeighborNode(_x - 1, _y));
        AddNeighbord(_grid.GetNeighborNode(_x + 1, _y));
        AddNeighbord(_grid.GetNeighborNode(_x, _y - 1)); 
        AddNeighbord(_grid.GetNeighborNode(_x, _y + 1)); 
       
    }
    
    private void AddNeighbord(Node node)
    {
        if (node != null && !node.Block)
        {
            _neighbors.Add(node);
        }
    }
    public List<Node> GetNeighbors
    {
        get 
        { 
            if(_neighbors.Count > 0) return _neighbors;
            return _neighbors;
        }
    }




    private void OnDrawGizmos()
    {
        Gizmos.color = Block ? Color.black : Color.red;

       
        Gizmos.DrawCube(transform.position, Vector3.one * 0.5f);
        
        if (!Block)
        {
            Gizmos.color = Color.red;
            foreach (var item in _neighbors)
            {
                Gizmos.DrawLine(transform.position, item.transform.position);
            }
        }
    }
}