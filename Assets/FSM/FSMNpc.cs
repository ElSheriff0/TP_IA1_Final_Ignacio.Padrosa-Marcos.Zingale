using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public abstract class FSMNpc :MonoBehaviour,IDamageable
{
    protected FSM _fsm;
    [SerializeField] protected TeamType _teamType;
    [SerializeField] float _maxHp = 20f;
    [SerializeField] protected float _currentHp;
    [SerializeField] protected LayerMask obstacleLayerMask;
    [Range(15f, 50f)]
    [SerializeField] protected float _maxSpeed;
    [Range(0f, 1f)]
    [SerializeField] protected float _maxForce = 0.5f;
    [Range(5f, 10f)]
    [SerializeField] protected float _distanceToCheckObstacle;
    protected Vector3 _velocity;
    
    [SerializeField] protected Image _hpFillImage;

    [SerializeField] protected LayerMask _wallLayer;

    [SerializeField] protected float _viewRadius;
    [SerializeField] protected float _viewAngle;
    
    
    [FormerlySerializedAs("_walldetectionDistance")] [SerializeField]float _wallDetectionDistance = 5f; 
    [FormerlySerializedAs("_wallsphereRadius")] [SerializeField]float _wallSphereRadius = 3f; 
    
    
    [SerializeField] protected int _damage;
    public Vector3 Velocity { get { return _velocity; } }
    public float MaxF { get { return _maxForce; } }
    public TeamType TeamType { get { return _teamType; } }
    protected virtual void Awake()
    {
        _fsm = new FSM();
        _currentHp = _maxHp;
        _hpFillImage.fillAmount = _currentHp/_maxHp;
    }

    protected virtual void Start()
    {
        GameManager.Instance.npcs.Add(this);
    }
    public  void TakeDamage(float damage)
    {
        Debug.Log("Taking damage");
        _currentHp -= damage;
        _hpFillImage.fillAmount = _currentHp/_maxHp;
    }
    protected abstract void FSMRegistri(FSM fsm);
    
    public bool CheckForEnemies(out FSMNpc enemy)
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, _viewRadius);
        foreach (var collider in colliders)
        {
            var npc = collider.GetComponent<FSMNpc>();
            if (npc != null && npc.TeamType != _teamType && InFOV(npc.transform))
            {
                enemy = npc;
                return true; 
            }
        }

        enemy = null;
        return false;
    }
    
     
    public bool InFOV(Transform obj)
    {
        var dir = obj.position - transform.position;

        if (dir.magnitude <= _viewRadius)
        {
            if (Vector3.Angle(_velocity, dir) <= _viewAngle * 0.5f)
                return InLineOfSight(transform.position, obj.position,_wallLayer);
        }

        return false;
    }
    public virtual Vector3 ObstacleAvoidance()
    {
        Vector3 pos = transform.position;
        Vector3 dir = transform.forward;
        
        Debug.DrawLine(pos, pos + (dir * _maxSpeed),Color.black);
        
        if(Physics.SphereCast(pos, 5, dir, out RaycastHit hit, _maxSpeed, obstacleLayerMask))
        {
            var obstacle = hit.transform;
            Vector3 dirToObj = obstacle.position - pos;
            float angleInBetween = Vector3.SignedAngle(transform.forward, dirToObj, Vector3.up);
            Vector3 desired = angleInBetween >= 0 ? -transform.right : transform.right;
            desired.Normalize();
            desired *= _maxSpeed;
    
            Vector3 steering = Vector3.ClampMagnitude(desired - transform.forward* _maxSpeed, _maxForce);
    
            return steering;
        }
    
        return Vector3.zero;
    }
    
    
    public bool InLineOfSight(Vector3 start, Vector3 end,LayerMask detectionLayerMask)
    {
        var dir = end - start;
        bool hasObstacle = Physics.Raycast(start, dir.normalized, dir.magnitude, detectionLayerMask);
        return !hasObstacle;
    }
    
    
    protected bool WallInFront()
    {
        

        Vector3 origin = transform.position;
        Vector3 direction = transform.forward;

      
        if (Physics.SphereCast(origin, _wallSphereRadius, direction, out RaycastHit hit, _wallDetectionDistance, obstacleLayerMask))
        {
            if (hit.collider.gameObject.layer == _wallLayer)
            {
                Debug.DrawLine(origin, hit.point, Color.red);
                return true; 
            }
        }

       
        Debug.DrawLine(origin, origin + direction * _wallDetectionDistance, Color.green);
        return false; 
    }
    
    

}


public interface IDamageable
{
    void TakeDamage(float damage);
}