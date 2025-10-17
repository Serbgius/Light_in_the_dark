using System;
using System.Collections;
using UnityEngine;

public class PlayerVisual : MonoBehaviour
{
    public static PlayerVisual Instance { get; private set; }

    [SerializeField] private GameObject sword;
    [SerializeField] private string Attack2AnimationName = "Attack2";
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private const string IS_RUNNING = "IsRunning";
    private const string ATTACK = "Attack";
    private const string IDLE = "Idle";
    private const string ISDIE = "IsDie";
    private const string TAKEHIT = "TakeHit";
    private const string ATTACK2 = "Attack2";
    private const string DASH = "Dash";
    private const string EXPLOSION = "Explosion"; // Новый триггер для анимации взрыва
    private bool isAttacking = false;
    private Collider2D swordCollider;
    private bool IsHoldingAttack2 = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        animator = GetComponent<Animator>();
        if (animator == null)
        {
            Debug.LogError("Animator component is missing on this GameObject!");
        }
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            Debug.LogError("SpriteRenderer component is missing on this GameObject!");
        }
        if (sword == null)
        {
            Debug.LogError("Sword GameObject is not assigned in the Inspector!");
        }
        else
        {
            swordCollider = sword.GetComponent<Collider2D>();
            if (swordCollider == null)
            {
                Debug.LogError("Collider2D component is missing on the Sword GameObject!");
            }
        }
    }

    private void Start()
    {
        if (Player.Instance == null)
        {
            Debug.LogError("Player.Instance is null!");
            return;
        }
        Player.Instance.OnPlayerTakeHit += Player_OnPlayerTakeHit;
        Player.Instance.OnPlayerDeath += Player_OnPlayerDeath;
        Player.Instance.OnSwordSwing += Sword_OnSwordSwing;
        Player.Instance.OnPlayerAttack2 += Player_OnPlayerAttack2Use;
        Player.Instance.OnPlayerDash += Player_OnPlayerDash;
        if (swordCollider != null)
        {
            swordCollider.enabled = false;
        }
    }

    private void Update()
    {
        if (Player.Instance == null || animator == null) return;
        animator.SetBool(IS_RUNNING, Player.Instance.IsRunning());
        if (Player.Instance.IsAlive())
            AdjustPlayerFacingDirection();

        if (Input.GetMouseButtonDown(0))
        {
            StartAttack2();
        }

        if (Input.GetMouseButton(0))
        {
            HoldAttack2AtMidpoint();
        }

        if (Input.GetMouseButtonUp(0))
        {
            ResumeAttack2();
        }
    }

    private void AdjustPlayerFacingDirection()
    {
        if (GameInput.Instance == null || spriteRenderer == null || sword == null) return;
        Vector3 mousePos = GameInput.Instance.GetMousePosition();
        Vector3 playerPosition = Player.Instance.GetPlayerScreenPosition();
        if (mousePos.x < playerPosition.x)
        {
            spriteRenderer.flipX = true;
            sword.transform.rotation = Quaternion.Euler(0, 180, 0);
            sword.transform.localPosition = new Vector3(-Mathf.Abs(sword.transform.localPosition.x), sword.transform.localPosition.y, sword.transform.localPosition.z);
        }
        else
        {
            spriteRenderer.flipX = false;
            sword.transform.rotation = Quaternion.Euler(0, 0, 0);
            sword.transform.localPosition = new Vector3(Mathf.Abs(sword.transform.localPosition.x), sword.transform.localPosition.y, sword.transform.localPosition.z);
        }
    }

    private void Sword_OnSwordSwing(object sender, System.EventArgs e)
    {
        if (isAttacking || animator == null) return;

        int attackIndex = Player.Instance.GetAttackIndex();
        animator.SetInteger("attackIndex", attackIndex);
        animator.SetTrigger(ATTACK);

        isAttacking = true;
        StartCoroutine(HandleAttack());
    }

    private IEnumerator HandleAttack()
    {
        yield return new WaitForSeconds(animator.GetCurrentAnimatorStateInfo(0).length);
        isAttacking = false;
        if (Player.Instance != null)
        {
            Player.Instance.EndAttack();
        }
    }

    private void OnDestroy()
    {
        if (Player.Instance != null)
        {
            Player.Instance.OnSwordSwing -= Sword_OnSwordSwing;
            Player.Instance.OnPlayerTakeHit -= Player_OnPlayerTakeHit;
            Player.Instance.OnPlayerDeath -= Player_OnPlayerDeath;
            Player.Instance.OnPlayerAttack2 -= Player_OnPlayerAttack2Use;
            Player.Instance.OnPlayerDash -= Player_OnPlayerDash;
        }
    }

    public bool IsInIdleState()
    {
        return animator != null && animator.GetCurrentAnimatorStateInfo(0).IsName("Idle");
    }

    private void Player_OnPlayerDeath(object sender, System.EventArgs e)
    {
        if (animator != null)
        {
            animator.SetBool(ISDIE, true);
        }
    }

    private void Player_OnPlayerTakeHit(object sender, EventArgs e)
    {
        if (animator != null && Player.Instance != null && !Player.Instance.IsDashing) // Игнорируем урон во время рывка
        {
            animator.SetTrigger(TAKEHIT);
        }
    }

    private void Player_OnPlayerAttack2Use(object sender, EventArgs e)
    {
        if (animator != null)
        {
            animator.SetTrigger(ATTACK2);
        }
    }

    private void Player_OnPlayerDash(object sender, EventArgs e)
    {
        if (animator != null)
        {
            animator.SetTrigger(DASH);
        }
    }

    private void StartAttack2()
    {
        if (animator != null)
        {
            animator.SetTrigger(ATTACK2);
            animator.SetBool("IsHoldingAttack2", true);
            IsHoldingAttack2 = true;
        }
    }

    private void HoldAttack2AtMidpoint()
    {
        if (IsHoldingAttack2 && animator != null)
        {
            AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
            if (stateInfo.IsName(Attack2AnimationName) && stateInfo.normalizedTime >= 0.5f)
            {
                animator.speed = 0f;
            }
        }
    }

    private void ResumeAttack2()
    {
        if (IsHoldingAttack2 && animator != null)
        {
            animator.speed = 1f;
            animator.SetBool("IsHoldingAttack2", false);
            IsHoldingAttack2 = false;
        }
    }

    // Методы для анимационных событий
    public void TriggerAttackSound()
    {
        if (Player.Instance != null)
        {
            Player.Instance.PlayAttackSound(); // Вызываем метод из Player для базовой атаки
        }
    }

    public void TriggerAttackSound1()
    {
        if (Player.Instance != null)
        {
            Player.Instance.PlayAttackSound1(); // Вызываем метод для двойной атаки
        }
    }

    // Новый метод для анимации взрыва
    public void TriggerExplosionAnimation()
    {
        if (animator != null)
        {
            animator.SetTrigger(EXPLOSION);
            Debug.Log("PlayerVisual TriggerExplosionAnimation: Explosion animation triggered");
        }
        else
        {
            Debug.LogError("PlayerVisual TriggerExplosionAnimation: Animator is null!");
        }
    }
}