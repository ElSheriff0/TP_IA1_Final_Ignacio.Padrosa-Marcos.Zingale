using System.Collections.Generic;
using UnityEngine;

public abstract class LeaderFollowingNpc : FSMNpc
{
    
    public float MaxV { get { return _maxSpeed; } }
    
    
    [SerializeField] protected float _radiusArrive;
    public float radiusArrive { get { return _radiusArrive; } }
    [SerializeField] protected float _separationRadius; 
    public float separationRadius { get { return _separationRadius; } }
    
    protected Vector3 _storedVelocity;
    
    bool _isStopped = false;
    public void LeaderFollowingNpcAddForce(FSMNpc fsmNpc)
    {
        _isStopped = false;
        AddForce(Separation(GameManager.Instance.npcs, _separationRadius));
        AddForce(Arrive(fsmNpc.transform.position));
       
    }

    public void SeparationAddForce()
    {
        if (WallInFront())
        {
            Debug.Log("Wall detected in front - Stopping NPC.");
            Stop();
            return; // 检测到墙壁，直接停止
        }
        Debug.Log("Separation");
        AddForce(Separation(GameManager.Instance.npcs, _separationRadius));
        
    }
    protected virtual void AddForce(Vector3 dir)
    {
        if (_isStopped) return;
        _velocity = Vector3.ClampMagnitude(_velocity + dir, _maxSpeed);
        
    }
    
    public override Vector3 ObstacleAvoidance()
    {
        Vector3 pos = transform.position;
        Vector3 dir = transform.forward;
        float dist = _velocity.magnitude;

        Debug.DrawLine(pos, pos + (dir * dist));

        if(Physics.SphereCast(pos, 1, dir, out RaycastHit hit, dist, obstacleLayerMask))
        {
            var obstacle = hit.transform;
            Vector3 dirToObj = obstacle.position - pos;
            float angleInBetween = Vector3.SignedAngle(transform.forward, dirToObj, Vector3.up);
            Vector3 desired = angleInBetween >= 0 ? -transform.right : transform.right;
            desired.Normalize();
            desired *= _maxSpeed;

            Vector3 steering = Vector3.ClampMagnitude(desired - _velocity, _maxForce);

            return steering;
        }

        return Vector3.zero;
    }
    
    public Vector3 Stop()
    {
        _storedVelocity = _velocity;
        _velocity = Vector3.zero;
        _isStopped = true;
        return _velocity;
    }



    protected Vector3 Seek(Vector3 target)
    {
        Vector3 desiredDirection = target - transform.position;
        desiredDirection.Normalize();
        desiredDirection *= _maxSpeed;
        Vector3 steering = desiredDirection - _velocity;
        steering = Vector3.ClampMagnitude(steering, _maxForce);
        return steering;
    }
    
    protected Vector3 Arrive(Vector3 target)
    {
        float distance = Vector3.Distance(transform.position, target);

        if (distance > _radiusArrive) return Seek(target);

        Vector3 desired = target - transform.position;
        desired.Normalize();
        desired *= _maxSpeed * (distance / _radiusArrive);

        Vector3 steering = desired - _velocity;
        steering = Vector3.ClampMagnitude(steering, _maxForce);
        return steering;
    }
    
    protected Vector3 Separation(List<FSMNpc> npcs, float radius)
    {
        Vector3 desired = Vector3.zero;
        foreach (FSMNpc npc in npcs)
        {
            var dir = npc.transform.position - transform.position;
            
            dir.y = 0;

            if (dir.magnitude > radius || npc == this) continue;

            desired -= dir.normalized / dir.magnitude; 
        }

        if (desired == Vector3.zero) return desired;

       
        desired.y = 0;
        desired.Normalize();
        desired *= _maxSpeed;

        
        var steering = desired - _velocity;
        steering.y = 0; 
        steering = Vector3.ClampMagnitude(steering, _maxForce);

        return steering;
    }
    
    
    protected FSMNpc FindClosestNpc(List<FSMNpc> npcs)
    {
        FSMNpc closestNpc = null;
        float closestDistance = Mathf.Infinity;

        foreach (FSMNpc npc in npcs)
        {
            if (npc == this) continue; 

            float distance = Vector3.Distance(transform.position, npc.transform.position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestNpc = npc;
            }
        }

        return closestNpc;
    }
    
    
    protected override void FSMRegistri(FSM fsm)
    {
        if (fsm == null)
        {
            Debug.LogError("FSM Registri Error, Check the new Scripts, probably no overrided");
            return;
        }
    }
    
    
}
