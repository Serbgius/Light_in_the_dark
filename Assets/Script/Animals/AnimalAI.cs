using UnityEngine;
using UnityEngine.AI;

public class AnimalAI : MonoBehaviour
{
    [SerializeField] private float _roamingDistanceMax = 7f;
    [SerializeField] private float _roamingDistanceMin = 3f;
    [SerializeField] private float _roamingTimerMax = 2f;
    [SerializeField] private float _fleeDistance = 5f;
    [SerializeField] private float _fleeSpeedMultiplier = 2f;

    [SerializeField] private State _startingState = State.Idle; // Возможность выбрать стартовое состояние

    private NavMeshAgent _navMeshAgent;
    private State _currentState;
    private float _roamingTimer;
    private Vector3 _roamPosition;
    private Vector3 _startingPosition;

    private float _roamingSpeed;
    private float _fleeSpeed;

    private bool _canCheckForPlayer = true;

    private void Awake()
    {
        _navMeshAgent = GetComponent<NavMeshAgent>();
        _navMeshAgent.updateRotation = false;
        _navMeshAgent.updateUpAxis = false;

        _currentState = _startingState;
        _roamingSpeed = _navMeshAgent.speed;
        _fleeSpeed = _navMeshAgent.speed * _fleeSpeedMultiplier;
    }

    private void Update()
    {
        StateHandler();
        HandleRotation(); // Обработка разворота объекта
    }

    private void StateHandler()
    {
        switch (_currentState)
        {
            case State.Roaming:
                _roamingTimer -= Time.deltaTime;
                if (_roamingTimer <= 0)
                {
                    Roaming();
                    _roamingTimer = _roamingTimerMax;
                }
                CheckForPlayer();
                break;

            case State.Running:
                FleeFromPlayer();
                break;

            case State.Idle:
                CheckForPlayer();
                break;

            case State.Death:
                _navMeshAgent.ResetPath();
                break;
        }
    }

    public void DisablePlayerCheck(bool disable)
    {
        _canCheckForPlayer = !disable;
    }

    private void CheckForPlayer()
    {
        if (!_canCheckForPlayer) return;

        float distanceToPlayer = Vector3.Distance(transform.position, Player.Instance.transform.position);
        if (distanceToPlayer <= _fleeDistance)
        {
            _currentState = State.Running;
            _navMeshAgent.speed = _fleeSpeed;
        }
    }

    private void Roaming()
    {
        _startingPosition = transform.position;
        _roamPosition = GetRoamingPosition();
        _navMeshAgent.SetDestination(_roamPosition);
    }

    private Vector3 GetRoamingPosition()
    {
        return _startingPosition + UnityEngine.Random.insideUnitSphere * UnityEngine.Random.Range(_roamingDistanceMin, _roamingDistanceMax);
    }

    private void FleeFromPlayer()
    {
        Vector3 fleeDirection = (transform.position - Player.Instance.transform.position).normalized;
        Vector3 fleePosition = transform.position + fleeDirection * _fleeDistance;

        _navMeshAgent.SetDestination(fleePosition);

        if (Vector3.Distance(transform.position, Player.Instance.transform.position) > _fleeDistance * 2)
        {
            _currentState = State.Roaming;
            _navMeshAgent.speed = _roamingSpeed;
        }
    }

    private void HandleRotation()
    {
        if (_navMeshAgent.velocity.sqrMagnitude > 0.1f)
        {
            Vector3 direction = _navMeshAgent.velocity.normalized;
            if (direction.x < 0)
            {
                transform.rotation = Quaternion.Euler(0, 180, 0);
            }
            else
            {
                transform.rotation = Quaternion.Euler(0, 0, 0);
            }
        }
    }

    public bool IsRunning => _navMeshAgent.velocity != Vector3.zero;

    public void SetDeathState()
    {
        _currentState = State.Death;
        _navMeshAgent.ResetPath();
    }

    private enum State
    {
        Idle,
        Roaming,
        Running,
        Death
    }
}
