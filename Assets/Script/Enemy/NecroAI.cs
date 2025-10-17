using UnityEngine;
using UnityEngine.AI;
using System;
using KnightAdventure.Utils;

public class NecromancerAI : MonoBehaviour
{
    [SerializeField] private State _startingState = State.Roaming;
    [SerializeField] private float _roamingDistanceMax = 10f;
    [SerializeField] private float _roamingDistanceMin = 5f;
    [SerializeField] private float _roamingTimerMax = 3f;

    [SerializeField] private bool _isChasingEnemy = true;
    [SerializeField] private float _chasingDistance = 12f;
    [SerializeField] private float _chasingSpeedMultiplier = 1.2f;
    [SerializeField] private float _slowdownDistance = 3f;

    [SerializeField] private bool _isAttackingEnemy = true;
    [SerializeField] private float _attackingDistance = 8f;

    [SerializeField] private GameObject fireSkullPrefab; // Префаб огненного черепа
    [SerializeField] private GameObject nightStalkerPrefab; // Префаб Night Stalker
    [SerializeField] private GameObject skeletonPrefab; // Префаб скелета

    private NavMeshAgent _navMeshAgent;
    private State _currentState;
    private float _roamingTimer;
    private Vector3 _roamPosition;
    private Vector3 _startingPosition;

    private float _roamingSpeed;
    private float _chasingSpeed;

    private float _nextCheckDirectionTime = 0f;
    private float _checkDirectionDuration = 0.1f;
    private Vector3 _lastPosition;

    private NecromancerSO _necromancerSO;
    private float _nextFireSkullTime = 0f;
    private float _nextSummonNightStalkerTime = 0f;
    private float _nextSummonSkeletonsTime = 0f;

    public event EventHandler OnFireSkullAttack;
    public event EventHandler OnSummonNightStalker;
    public event EventHandler OnSummonSkeletons;

    private void Awake()
    {
        _navMeshAgent = GetComponent<NavMeshAgent>();
        _necromancerSO = GetComponent<NecromancerEntity>().GetNecromancerSO();
        _navMeshAgent.updateRotation = false;
        _navMeshAgent.updateUpAxis = false;
        _currentState = _startingState;

        _roamingSpeed = _navMeshAgent.speed;
        _chasingSpeed = _navMeshAgent.speed * _chasingSpeedMultiplier;
    }

    private void Update()
    {
        StateHandler();
        MovementDirectionHandler();

        // Фиксация Z-позиции
        Vector3 currentPosition = transform.position;
        transform.position = new Vector3(currentPosition.x, currentPosition.y, 0f);

        // Фиксация вращения
        Vector3 currentRotation = transform.rotation.eulerAngles;
        float yRotation = Mathf.Approximately(currentRotation.y, 180f) ? 180f : 0f;
        transform.rotation = Quaternion.Euler(0, yRotation, 0);

        // Плавное торможение
        if (_currentState == State.Chasing)
        {
            float distanceToPlayer = Vector3.Distance(transform.position, Player.Instance.transform.position);
            if (distanceToPlayer <= _slowdownDistance)
            {
                float slowdownFactor = Mathf.Clamp01(distanceToPlayer / _slowdownDistance);
                _navMeshAgent.speed = Mathf.Lerp(_roamingSpeed, _chasingSpeed, slowdownFactor);
            }
            else
            {
                _navMeshAgent.speed = _chasingSpeed;
            }
        }
    }

    private void FixedUpdate()
    {
        Vector3 currentPosition = transform.position;
        transform.position = new Vector3(currentPosition.x, currentPosition.y, 0f);

        Vector3 currentRotation = transform.rotation.eulerAngles;
        float yRotation = Mathf.Approximately(currentRotation.y, 180f) ? 180f : 0f;
        transform.rotation = Quaternion.Euler(0, yRotation, 0);
    }

    private void LateUpdate()
    {
        Vector3 currentPosition = transform.position;
        transform.position = new Vector3(currentPosition.x, currentPosition.y, 0f);

        Vector3 currentRotation = transform.rotation.eulerAngles;
        float yRotation = Mathf.Approximately(currentRotation.y, 180f) ? 180f : 0f;
        transform.rotation = Quaternion.Euler(0, yRotation, 0);
    }

    public void SetDeathState()
    {
        _navMeshAgent.ResetPath();
        _currentState = State.Death;
    }

    public float GetRoamingAnimationSpeed()
    {
        return _navMeshAgent.speed / _roamingSpeed;
    }

    public bool IsRunning
    {
        get
        {
            if (_navMeshAgent.velocity == Vector3.zero)
            {
                return false;
            }
            else
            {
                return true;
            }
        }
    }

    private void StateHandler()
    {
        switch (_currentState)
        {
            case State.Roaming:
                _roamingTimer -= Time.deltaTime;
                if (_roamingTimer < 0)
                {
                    Roaming();
                    _roamingTimer = _roamingTimerMax;
                }
                CheckCurrentState();
                break;
            case State.Chasing:
                ChasingTarget();
                CheckCurrentState();
                break;
            case State.Attacking:
                AttackingTarget();
                CheckCurrentState();
                break;
            case State.Death:
                break;
            default:
            case State.Idle:
                break;
        }
    }

    private void ChasingTarget()
    {
        float distanceToPlayer = Vector3.Distance(transform.position, Player.Instance.transform.position);
        if (distanceToPlayer > _attackingDistance)
        {
            _navMeshAgent.SetDestination(Player.Instance.transform.position);
        }
        else
        {
            _navMeshAgent.isStopped = true;
        }
    }

    private enum State
    {
        Idle,
        Roaming,
        Chasing,
        Attacking,
        Death
    }

    private void CheckCurrentState()
    {
        float distanceToPlayer = Vector3.Distance(transform.position, Player.Instance.transform.position);
        State newState = State.Roaming;

        if (_isChasingEnemy)
        {
            if (distanceToPlayer <= _chasingDistance)
            {
                newState = State.Chasing;
            }
        }

        if (_isAttackingEnemy)
        {
            if (distanceToPlayer <= _attackingDistance)
            {
                newState = State.Attacking;
            }
        }

        if (newState != _currentState)
        {
            if (newState == State.Chasing)
            {
                _navMeshAgent.ResetPath();
                _navMeshAgent.speed = _chasingSpeed;
            }
            else if (newState == State.Roaming)
            {
                _roamingTimer = 0f;
                _navMeshAgent.speed = _roamingSpeed;
            }
            else if (newState == State.Attacking)
            {
                _navMeshAgent.ResetPath();
            }

            _currentState = newState;
        }
    }

    private void AttackingTarget()
    {
        // Выбираем способность только если кулдаун истёк
        if (Time.time > _nextSummonSkeletonsTime)
        {
            Debug.Log("Triggering SummonSkeletons at: " + Time.time);
            OnSummonSkeletons?.Invoke(this, EventArgs.Empty);
            _nextSummonSkeletonsTime = Time.time + 30f; // 30 секунд кулдаун
            return; // Выходим, чтобы не проверять другие способности
        }
        else if (Time.time > _nextSummonNightStalkerTime)
        {
            Debug.Log("Triggering SummonNightStalker at: " + Time.time);
            OnSummonNightStalker?.Invoke(this, EventArgs.Empty);
            _nextSummonNightStalkerTime = Time.time + 20f; // 20 секунд кулдаун
            return; // Выходим, чтобы не проверять другие способности
        }
        else if (Time.time > _nextFireSkullTime)
        {
            Debug.Log("Triggering FireSkull at: " + Time.time);
            OnFireSkullAttack?.Invoke(this, EventArgs.Empty);
            _nextFireSkullTime = Time.time + 2f; // 2 секунды кулдаун
            return; // Выходим, чтобы не перезапускать
        }
    }

    public void ShootFireSkull()
    {
        Vector3 direction = (Player.Instance.transform.position - transform.position).normalized;
        GameObject fireSkull = Instantiate(fireSkullPrefab, transform.position + direction * 1f, Quaternion.Euler(0, 0, 0)); // Устанавливаем вращение 0, 0, 0
        Rigidbody2D rb = fireSkull.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = direction * _necromancerSO.fireSkullSpeed; // Используем linearVelocity
            rb.freezeRotation = true; // Блокируем вращение Rigidbody
        }
    }

    public void SummonNightStalker()
    {
        Debug.Log("Summoning NightStalker at: " + Time.time);
        Vector3 spawnPosition = transform.position + new Vector3(UnityEngine.Random.Range(-2f, 2f), UnityEngine.Random.Range(-2f, 2f), 0f);
        Instantiate(nightStalkerPrefab, spawnPosition, Quaternion.identity);
    }

    public void SummonSkeletons()
    {
        Debug.Log("Summoning Skeletons at: " + Time.time);
        for (int i = 0; i < _necromancerSO.maxSkeletonsToSummon; i++)
        {
            Vector3 spawnPosition = transform.position + new Vector3(UnityEngine.Random.Range(-2f, 2f), UnityEngine.Random.Range(-2f, 2f), 0f);
            Instantiate(skeletonPrefab, spawnPosition, Quaternion.identity);
        }
    }

    private void MovementDirectionHandler()
    {
        if (Time.time > _nextCheckDirectionTime)
        {
            if (IsRunning)
            {
                ChangeFacingDirection(_lastPosition, transform.position);
            }
            else if (_currentState == State.Attacking)
            {
                ChangeFacingDirection(transform.position, Player.Instance.transform.position);
            }

            _lastPosition = transform.position;
            _nextCheckDirectionTime = Time.time + _checkDirectionDuration;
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
        return _startingPosition + Utils.GetRandomDir() * UnityEngine.Random.Range(_roamingDistanceMin, _roamingDistanceMax);
    }

    private void ChangeFacingDirection(Vector3 sourcePosition, Vector3 targetPosition)
    {
        if (sourcePosition.x > targetPosition.x)
        {
            transform.rotation = Quaternion.Euler(0, 180, 0);
        }
        else
        {
            transform.rotation = Quaternion.Euler(0, 0, 0);
        }
    }
}