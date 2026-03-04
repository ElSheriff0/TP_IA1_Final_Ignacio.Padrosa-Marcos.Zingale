using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveState : IState
{
    private FSM _fsm;
    private FSMNpc _fsmNpc;
    private Pathfinding _pathfinding;
    
    Grid _grid;
    List<Node> _currentPath; 
    float _speed;
    LiderInput _liderInput;
    
    public MoveState(FSM fsm,Pathfinding path, FSMNpc fsmNpc,Grid grid,float speed,List<Node> currentPath,LiderInput liderInput)
    {
        _fsmNpc = fsmNpc;
        _fsm = fsm;
        _pathfinding = path;
        _grid = grid;
        _speed = speed;
        _currentPath = currentPath;
        _liderInput = liderInput;
    }
    public void OnEnter()
    {
        Debug.Log($"OnEnter MoveState {_fsmNpc.TeamType}");
        _liderInput.MouseClicked += OnMouseClick;
    }

    public void OnExit()
    {
        _liderInput.MouseClicked -= OnMouseClick;
    }

    public void OnUpdate()
    { 
        if(_currentPath == null || _currentPath.Count == 0) _fsm.ChangeState(FSMStates.Idle);
        _liderInput.Inputs();
    }
    
    public void SetTarget(Vector3 targetPosition)
    {
        Node targetNode = GetNodeFromPosition(targetPosition);

        if (targetNode != null && !targetNode.Block)
        {
            MoveToTargetNode(targetNode);
        }
        else
        {
            Debug.LogWarning("Invalid target position or node is blocked.");
        }
    }
    private void OnMouseClick(Vector3 clickPosition)
    {
        Node targetNode = GetNodeFromPosition(clickPosition);

        if (targetNode != null && !targetNode.Block)
        {
            MoveToTargetNode(targetNode);
        }
        else
        {
            Debug.LogWarning("Invalid target position or node is blocked.");
        }
    }
    
    private Node GetNodeFromPosition(Vector3 position)
    {
        
        int x = Mathf.FloorToInt((position.x - _grid.transform.position.x) / _grid.offset);
        int y = Mathf.FloorToInt((position.z - _grid.transform.position.z) / _grid.offset);
        
        return _grid.GetNode(x, y);
    }

    private void MoveToTargetNode(Node targetNode)
    {
        Node startNode = GetNodeFromPosition(_fsmNpc.transform.position);

        if (startNode != null && targetNode != null)
        {
            _currentPath = _pathfinding.CalculateTheta(startNode, targetNode);
        
            
            if (_currentPath == null || _currentPath.Count == 0)
            {
                Debug.LogWarning("Pathfinding failed: No valid path found.");
                return;
            }
            Debug.Log($"Path found with {_currentPath.Count} nodes.");
        
            _fsmNpc.StopAllCoroutines();
            _fsmNpc.StartCoroutine(FollowPath());
        }
    }
    
    private IEnumerator FollowPath()
    {
        foreach (var node in _currentPath)
        {
            Vector3 targetPosition = node.transform.position;

            while (Vector3.Distance(_fsmNpc.transform.position, targetPosition) > 0.1f)
            {
               
                Vector3 desiredDirection = (targetPosition - _fsmNpc.transform.position).normalized;


                Vector3 obstacleAvoidance = _fsmNpc.ObstacleAvoidance();
                    

              
                Vector3 combinedDirection = (desiredDirection + obstacleAvoidance).normalized;

               
                _fsmNpc.transform.position += combinedDirection * _speed * Time.deltaTime;

                
                if (desiredDirection.magnitude > 0.01f)
                {
                    _fsmNpc.transform.rotation = Quaternion.Slerp(
                        _fsmNpc.transform.rotation,
                        Quaternion.LookRotation(desiredDirection),
                        Time.deltaTime * 5f);
                }

                yield return null;
            }
        }

  
        if (_fsmNpc.CheckForEnemies(out var enemies))
        {
            _fsm.ChangeState(FSMStates.Attack);
            yield break;
        }

        
        _fsm.ChangeState(FSMStates.Idle);
    }

}
