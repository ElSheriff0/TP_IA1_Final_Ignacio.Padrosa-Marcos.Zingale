using UnityEngine;

public class NPCIdleState : IState
{
    private FSM _fsm;
    private LeaderFollowingNpc _followingNpc;
    private FSMNpc _leader;
    private LayerMask _wallLayer;
    float distanceToNpc = default;
    public NPCIdleState(FSM fsm,LeaderFollowingNpc followingNpc,FSMNpc leader,LayerMask wallLayer)
    {
        _followingNpc = followingNpc;
        _fsm = fsm;
        _leader = leader;
        _wallLayer = wallLayer;
    }
    public void OnEnter()
    {
        distanceToNpc = Vector3.Distance(_followingNpc.transform.position, _leader.transform.position);
    }

    public void OnExit()
    {
        
    }

    public void OnUpdate()
    { 
       
        distanceToNpc = Vector3.Distance(_followingNpc.transform.position, _leader.transform.position);
        if (distanceToNpc > _followingNpc.radiusArrive) 
        {
            if (_followingNpc.InLineOfSight(_followingNpc.transform.position, _leader.transform.position,_wallLayer)) 
                _followingNpc.LeaderFollowingNpcAddForce(_leader);
            else _fsm.ChangeState(FSMStates.NPC_MoveWithPathfinding);
            
            
        }
        else if (distanceToNpc < _followingNpc.separationRadius) _followingNpc.SeparationAddForce();
        else
        {
            if(HasOtherNpcsInSeparationRadius()) _followingNpc.SeparationAddForce();
            else _followingNpc.Stop();
        }
        
        Vector3 obstacleAvoidance = _followingNpc.ObstacleAvoidance();
        _followingNpc.transform.position += (_followingNpc.Velocity + obstacleAvoidance) * Time.deltaTime;
        
        if (_followingNpc.Velocity != Vector3.zero)
            _followingNpc.transform.rotation = Quaternion.Slerp
            (
                _followingNpc.transform.rotation,
                Quaternion.LookRotation
                (_followingNpc.Velocity + 
                 obstacleAvoidance),
                Time.deltaTime * 5f
            );
        
    }
    
    private bool HasOtherNpcsInSeparationRadius()
    {
        foreach (FSMNpc npc in GameManager.Instance.npcs)
        {
            if (npc == _followingNpc) continue; 

            float distance = Vector3.Distance(_followingNpc.transform.position, npc.transform.position);

            if (distance < _followingNpc.separationRadius)
            {
                return true;
            }
        }

        return false;
    }
    
    
    
}