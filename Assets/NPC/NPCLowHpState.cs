using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCLowHpState : IState
{
    private FSM _fsm;
    private List<Node> _currentPath;
    private LeaderFollowingNpc _fsmNpc;
    private Node _target;
    private Node _startNode;
    public NPCLowHpState(FSM fsm, LeaderFollowingNpc fsmNpc)
    {
        _fsm = fsm;
        _fsmNpc = fsmNpc;
        _currentPath = new List<Node>();
        _target = default;
    }
    public void OnEnter()
    {
        Debug.Log("Entered NPCLowHpState");
        _startNode = GetNodeFromPosition(_fsmNpc.transform.position);
        if(_startNode == null) return;
        _target = Grid.Instance.GetNearestHealingNodeBfs((int)_startNode.transform.position.x,(int)_startNode.transform.position.y);
        MoveToTargetNode(_target);
    }

    public void OnUpdate()
    {
        
    }

    public void OnExit()
    {
        _fsmNpc.StopAllCoroutines();
    }
    
    private Node GetNodeFromPosition(Vector3 position)
    {
        int x = Mathf.FloorToInt((position.x - Grid.Instance.transform.position.x) / Grid.Instance.offset);
        int y = Mathf.FloorToInt((position.z - Grid.Instance.transform.position.z) /Grid.Instance.offset);
        return Grid.Instance.GetNode(x, y);
    }
    
    private void MoveToTargetNode(Node targetNode)
    {
        if (targetNode == null)
        {
            
            _fsm.ChangeState(FSMStates.NPC_Idle);
            return;
        }
        
        if (_startNode == null)
        {
            
            _fsm.ChangeState(FSMStates.NPC_Idle);
            return;
        }
        
        if (_startNode != null && targetNode != null)
        {
            _currentPath = Pathfinding.Instance.CalculateTheta(_startNode, targetNode);
            
            if (_currentPath == null || _currentPath.Count == 0|| Vector3.Distance(_startNode.transform.position, targetNode.transform.position) < 0.1f)
            {
                _fsm.ChangeState(FSMStates.NPC_Idle);
                return;
            }
            if (_currentPath != null && _currentPath.Count > 0)
            {
                _fsmNpc.StopAllCoroutines();
                _fsmNpc.StartCoroutine(FollowPath());
            }
            else
            {
                _fsm.ChangeState(FSMStates.NPC_Idle);
            }
        }
    }

    private IEnumerator FollowPath()
    {
        if (_currentPath == null || _currentPath.Count == 0)
        {
            
            _fsm.ChangeState(FSMStates.NPC_Idle);
            yield break;
        }

        foreach (var node in _currentPath)
        {
            if (node == null || node.transform == null)
            {
               
                continue;
            }

            if (_currentPath.Count == 0)
            {
                _fsm.ChangeState(FSMStates.NPC_Idle);
                yield break;
            }

            Vector3 targetPosition = node.transform.position;

            if (Vector3.Distance(_fsmNpc.transform.position, targetPosition) < 0.1f)
            {
                if (_currentPath.IndexOf(node) == _currentPath.Count - 1)
                {
                    _fsm.ChangeState(FSMStates.NPC_Idle);
                    yield break;
                }
                continue;
            }

            while (Vector3.Distance(_fsmNpc.transform.position, targetPosition) > 0.1f)
            {
                
                Vector3 desiredDirection = (targetPosition - _fsmNpc.transform.position).normalized;


                Vector3 obstacleAvoidance = _fsmNpc.ObstacleAvoidance();
                
                Vector3 combinedDirection = (desiredDirection + obstacleAvoidance).normalized;
                
         
                
                _fsmNpc.transform.position += combinedDirection * _fsmNpc.MaxV * Time.deltaTime;
                
                if (combinedDirection != Vector3.zero)
                {
                    _fsmNpc.transform.rotation = Quaternion.Slerp(
                        _fsmNpc.transform.rotation,
                        Quaternion.LookRotation(desiredDirection),
                        Time.deltaTime * 5f
                    );
                }
                yield return null;
            }
        }
        _fsm.ChangeState(FSMStates.NPC_Idle);
    }
    
}