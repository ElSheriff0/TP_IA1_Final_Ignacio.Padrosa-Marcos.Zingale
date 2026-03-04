using System;
using UnityEngine;
using UnityEngine.Serialization;

public class Entities : LeaderFollowingNpc
{

    [SerializeField] FSMNpc _closestNpc;
    private float distanceToNpc;
    [SerializeField] private float _escapeWhenLifeHits;
    protected override void Start()
    {
        base.Start();
        FSMRegistri(_fsm);
    }

    protected void Update()
    {
        _fsm.Excecute();
        if (_currentHp <= _escapeWhenLifeHits && _fsm.CurrentState != FSMStates.NPC_LowHp) 
        {
            _fsm.ChangeState(FSMStates.NPC_LowHp);
            return;
        }
        
        if (CheckForEnemies(out var enemies) && _fsm.CurrentState != FSMStates.NPC_Attack && _fsm.CurrentState != FSMStates.NPC_LowHp)
        {
            _fsm.ChangeState(FSMStates.NPC_Attack);
        }
    }
    
    protected override void FSMRegistri(FSM fsm)
    {
        fsm.AddState(FSMStates.NPC_Idle,new NPCIdleState(fsm,this,_closestNpc,_wallLayer),true);
        fsm.AddState(FSMStates.NPC_MoveWithPathfinding,new NPCMovePathfindingState(fsm,this,_closestNpc));
        fsm.AddState(FSMStates.NPC_Attack,new NPCAttackState(fsm,this,_damage));
        fsm.AddState(FSMStates.NPC_LowHp,new NPCLowHpState(fsm,this));
    }
    
    

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position,_separationRadius);
        

        if (_maxSpeed * transform.forward.sqrMagnitude > 0.01f)
        {
           

            Vector3 leftBoundary = Quaternion.Euler(0, -_viewAngle * 0.5f, 0) * transform.forward * _viewRadius;
            Vector3 rightBoundary = Quaternion.Euler(0, _viewAngle * 0.5f, 0) * transform.forward * _viewRadius;

            Gizmos.color = Color.red;
            Gizmos.DrawLine(transform.position, transform.position + leftBoundary);
            Gizmos.DrawLine(transform.position, transform.position + rightBoundary);
        }
    }
}