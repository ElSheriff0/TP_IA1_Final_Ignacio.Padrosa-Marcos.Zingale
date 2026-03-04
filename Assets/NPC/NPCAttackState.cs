using UnityEngine;

public class NPCAttackState : IState
{
    private FSM _fsm;
    private LeaderFollowingNpc _npc;
    private int _damage;
    private float _attackCooldown = 1.0f; 
    private float _timeSinceLastAttack = 0.0f;
    public NPCAttackState(FSM fsm,LeaderFollowingNpc npc,int damage)
    {
        _npc = npc;
        _fsm = fsm;
        _damage = damage;
  
    }
    public void OnEnter()
    {
        Debug.Log($"Enter attack State{_npc.TeamType}");
        
    }

    public void OnExit()
    {
        
    }

    public void OnUpdate()
    {
        if (!_npc.CheckForEnemies(out var enemyNpc))
        {
            _fsm.ChangeState(FSMStates.NPC_Idle);
            return;
        }
        _timeSinceLastAttack += Time.deltaTime; 
        if (_timeSinceLastAttack >= _attackCooldown)
        {
            _timeSinceLastAttack = 0.0f;
            enemyNpc.TakeDamage(_damage); 
            Debug.Log($"Attacked {enemyNpc.name} for {_damage} damage.");
        }
        
    }
    
}


public class NPCOnHealingState : IState // healing Mthod falta
{
    private FSM _fsm;
    private LeaderFollowingNpc _npc;
    private int _damage;
    private float _attackCooldown = 1.0f; 
    private float _timeSinceLastAttack = 0.0f;
    public  NPCOnHealingState(FSM fsm,LeaderFollowingNpc npc,int damage)
    {
        _npc = npc;
        _fsm = fsm;
        _damage = damage;
  
    }
    public void OnEnter()
    {
        Debug.Log($"Enter attack State{_npc.TeamType}");
        
    }

    public void OnExit()
    {
        
    }

    public void OnUpdate()
    {
        if (!_npc.CheckForEnemies(out var enemyNpc))
        {
            _fsm.ChangeState(FSMStates.NPC_Idle);
            return;
        }
        _timeSinceLastAttack += Time.deltaTime; 
        if (_timeSinceLastAttack >= _attackCooldown)
        {
            _timeSinceLastAttack = 0.0f;
            enemyNpc.TakeDamage(_damage); 
            Debug.Log($"Attacked {enemyNpc.name} for {_damage} damage.");
        }
        
    }

}