using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Serialization;

public class Lider : FSMNpc
{
     [SerializeField] Pathfinding _pathfinding;
     [SerializeField] Grid _grid;
     [SerializeField] LayerMask _groundLayer; 
     [SerializeField] List<Node> _currentPath;
     [SerializeField] MouseButton _clickButton;
     LiderInput _liderInputs;

     protected override void Awake()
     {
         base.Awake();
         _liderInputs = new LiderInput(_clickButton,_groundLayer);
     }
     
     
     private void Start()
     { 
         base.Start();
         FSMRegistri(_fsm);
     }
     private void Update()
    {
        _fsm.Excecute();
        if (CheckForEnemies(out var enemies) && _fsm.CurrentState != FSMStates.Attack)
        {
            _fsm.ChangeState(FSMStates.Attack);
        }
        
    }
    protected override void FSMRegistri(FSM fsm)
    {
        fsm.AddState(FSMStates.Move,new MoveState(fsm,_pathfinding,this,_grid,_maxSpeed,_currentPath,_liderInputs));
        fsm.AddState(FSMStates.Attack, new AttackState(fsm,  this,_liderInputs,_grid,_damage));
        fsm.AddState(FSMStates.Idle, new IdleState(fsm,  this,_liderInputs,_grid),true);
    }


    private void OnDrawGizmos()
    {
       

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

public enum TeamType
{
    TeamOne,
    TeamTwo,
}