using UnityEngine;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(SpriteRenderer))]
public class DeerVisual : MonoBehaviour
{
    [SerializeField] private AnimalAI _deerAI; // Ссылка на AI оленя
    [SerializeField] private AnimalEntity _deerEntity;
    [SerializeField] private GameObject _deerShadow;

    private Animator _animator;

    private const string DEER_WALKING = "DeerWalking";
    private const string DEER_TAKE_DAMAGE = "DeerTakeDamage";
    private const string DEER_DIE = "DeerDie";
    private const string DEER_LOOK_UP = "DeerLookUp";
    private const string DEER_EATING = "DeerEating";

    private SpriteRenderer _spriteRenderer;

    private float _lookUpTimer; // Таймер для поднятия головы
    private bool isEating = false; // Переменная для состояния поедания

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        _deerEntity.OnTakeHit += _deerEntity_OnTakeHit;
        _deerEntity.OnDeath += _deerEntity_OnDeath;

        ResetLookUpTimer();
    }

    private void _deerEntity_OnDeath(object sender, System.EventArgs e)
    {
        _animator.SetBool(DEER_DIE, true);
        _spriteRenderer.sortingOrder = -1;
        _deerShadow.SetActive(false);
    }

    private void _deerEntity_OnTakeHit(object sender, System.EventArgs e)
    {
        _animator.SetTrigger(DEER_TAKE_DAMAGE);
    }

    private void Update()
    {
        _animator.SetBool(DEER_WALKING, _deerAI.IsRunning);

        if (isEating) // Если олень ест
        {
            _animator.SetBool(DEER_EATING, true); // Включаем анимацию поедания
            _deerAI.DisablePlayerCheck(true); // Отключаем проверку игрока, если олень ест
            HandleLookUpDuringEating(); // Проверяем таймер поднятия головы
        }
        else
        {
            _animator.SetBool(DEER_EATING, false); // Отключаем анимацию поедания
            _deerAI.DisablePlayerCheck(false); // Включаем проверку игрока, если олень не ест
        }
    }

    private void HandleLookUpDuringEating()
    {
        if (_lookUpTimer <= 0 && _animator.GetCurrentAnimatorStateInfo(0).IsName(DEER_EATING))
        {
            Debug.Log("Triggering DeerLookUp animation");
            _animator.SetTrigger(DEER_LOOK_UP); // Включаем триггер для поднятия головы
            ResetLookUpTimer();
        }
    }

    private void ResetLookUpTimer()
    {
        _lookUpTimer = Random.Range(3f, 5f); // Случайное время от 3 до 5 секунд
    }

    // Метод для начала поедания
    public void StartEating()
    {
        isEating = true; // Устанавливаем состояние поедания в true
    }

    // Метод для прекращения поедания
    public void StopEating()
    {
        isEating = false; // Устанавливаем состояние поедания в false
    }
}
