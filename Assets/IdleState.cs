using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IdleState : IState
{
    private FSM _fsm;
    private FSMNpc _fsmNpc;
    LiderInput _controller;
    Grid _grid;
    public IdleState(FSM fsm,FSMNpc fsmNpc,LiderInput controller,Grid grid)
    {
        _fsmNpc = fsmNpc;
        _fsm = fsm;
        _controller = controller;
        _grid = grid;
    }
    public void OnEnter()
    {
       
        _controller.MouseClicked += OnMouseClick;
    }

    public void OnExit()
    {
        _controller.MouseClicked -= OnMouseClick;
    }

    public void OnUpdate()
    {
        _controller.Inputs();  
    }
    
    private void OnMouseClick(Vector3 clickPosition)
    {
        if( clickPosition == null ) return;
        Node targetNode = GetNodeFromPosition(clickPosition);
        if(targetNode == null) return;
        if(targetNode.Block) return;
        var moveState = (MoveState)_fsm.GetState(FSMStates.Move);
        moveState.SetTarget(clickPosition);
        _fsm.ChangeState(FSMStates.Move);
    }

    
    private Node GetNodeFromPosition(Vector3 position)
    {
        int x = Mathf.FloorToInt((position.x - _grid.transform.position.x) / _grid.offset);
        int y = Mathf.FloorToInt((position.z - _grid.transform.position.z) / _grid.offset);
        return _grid.GetNode(x, y);
    }
   
}