using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{

    public static GameManager Instance;
    public LayerMask mask;
    
    public List<FSMNpc> npcs = new List<FSMNpc>();
    
    private void Awake()
    {
        Instance = this;
    }

    public bool InLineOfSight(Vector3 start, Vector3 end)
    {
        var dir = end - start;
        bool hasObstacle = Physics.Raycast(start, dir.normalized, dir.magnitude, mask);
        return !hasObstacle;
    }
}