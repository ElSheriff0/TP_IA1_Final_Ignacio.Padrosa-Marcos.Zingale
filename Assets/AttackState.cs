using UnityEngine;

public class AttackState : IState
{
    private FSM _fsm;
    private FSMNpc _fsmNpc;
    LiderInput _controller;
    Grid _grid;
    private int _damage;
    
    private float _attackCooldown = 1.0f; 
    private float _timeSinceLastAttack = 0.0f;
    public AttackState(FSM fsm,FSMNpc fsmNpc,LiderInput controller,Grid grid,int damage)
    {
        _fsmNpc = fsmNpc;
        _fsm = fsm;
        _controller = controller;
        _grid = grid;
        _damage = damage;
    }
    public void OnEnter()
    {
        Debug.Log($"Enter attack State{_fsmNpc.TeamType}");
        _controller.MouseClicked += OnMouseClick;
    }

    public void OnExit()
    {
        _controller.MouseClicked -= OnMouseClick;
    }

    public void OnUpdate()
    {
        _controller.Inputs();  
        if(!_fsmNpc.CheckForEnemies(out var npc)) _fsm.ChangeState(FSMStates.Idle);
        _timeSinceLastAttack += Time.deltaTime; 
        if (_timeSinceLastAttack >= _attackCooldown)
        {
            _timeSinceLastAttack = 0.0f;
            npc.TakeDamage(_damage); 
            
            Debug.Log($"Attacked {npc.name} for {_damage} damage.");
        }
        
    }
    
    private void OnMouseClick(Vector3 clickPosition)
    {
        Node targetNode = GetNodeFromPosition(clickPosition);
        if(targetNode == null && targetNode.Block) return;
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