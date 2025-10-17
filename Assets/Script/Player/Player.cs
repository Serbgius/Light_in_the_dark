using System;
using System.Collections;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;
using Unity.Cinemachine;

[SelectionBase]
public class Player : AudioManager
{
    public static Player Instance { get; private set; }
    [SerializeField] private PlayerVisual playerVisual;
    [SerializeField] private GameObject lightOrbPrefab; // Префаб светового шара
    [SerializeField] private GameObject soulPrefab; // Префаб для душ (название "soul")
    [SerializeField] private GameObject areaStrikePrefab;
    [SerializeField] private bool hasAreaStrike = false;
    [SerializeField] private bool hasHealing = false;
    [SerializeField] private bool hasSharpDash = false;

    private Rigidbody2D _rb;
    private KnockBack _knockBack;
    private GameObject currentLightOrb;
    private Collider2D swordCollider;

    public event EventHandler OnPlayerDeath;
    public event EventHandler OnPlayerTakeHit;
    public event EventHandler OnPlayerAttack2;
    public event EventHandler OnPlayerDash;
    public event EventHandler<int> OnMaxHealthChanged;
    public event EventHandler OnAbilityUnlocked;

    [SerializeField] private float _movingSpeed = 5f;
    [SerializeField] private int _maxHealth = 10;
    private const int MIN_HEALTH = 10;
    [SerializeField] private float _damageRecoveryTime = 0.5f;
    [SerializeField] private float _maxMana = 100f;
    [SerializeField] private float _manaRegenRate = 5f;

    [SerializeField] private float _dashDuration = 0.2f;
    [SerializeField] private float _dashCooldown = 1f;
    [SerializeField] private float _dashManaCost = 5f;
    [SerializeField] private float _dashSpeed = 15f;

    private float _minMovingSpeed = 0.1f;
    private bool _isRunning = false;
    private float _currentMana;
    private bool _canDash = true;
    private bool _isDashing = false;

    private Vector2 inputVector;
    private Vector2 dashDirection;
    public int _currentHealth;
    private bool _canTakeDamage;
    private bool _isAlive;
    public int attackIndex = 0;
    private bool playerIsAttacking = false;
    private float lastClickTime = 0f;
    private const float doubleClickThreshold = 0.3f;

    private const float attackInterval = 0.5f;

    private float lastStepTime = 0f;
    private const float stepInterval = 0.5f;

    public event EventHandler OnSwordSwing;

    private float _currentSpeedMultiplier = 1f;

    private PlayerInputActions inputActions;

    public bool IsDashing => _isDashing;
    public float CurrentMana => _currentMana;
    public float MaxMana => _maxMana;
    public int CurrentHealth => _currentHealth;
    public int MaxHealth
    {
        get => _maxHealth;
        set
        {
            _maxHealth = Mathf.Max(MIN_HEALTH, value);
            Debug.Log($"MaxHealth set to: {_maxHealth}");
            _currentHealth = Mathf.Min(_currentHealth, _maxHealth);
            OnMaxHealthChanged?.Invoke(this, _maxHealth);
        }
    }

    [SerializeField] private int areaStrikeDamage = 5;
    [SerializeField] private float areaStrikeCooldown = 2f;
    private bool canUseAreaStrike = true;
    private const string POWER_STRIKE_KEY = "HasPowerStrike_1";
    private const string SPEED_BOOST_KEY = "HasSpeedBoost_1";
    private const string SHIELD_KEY = "HasShield_1";
    private const string AREA_STRIKE_KEY = "HasAreaStrike_1";
    private const string HEALING_KEY = "HasHealing_1";
    private const string SHARP_DASH_KEY = "HasSharpDash_1";

    private void Awake()
    {
        playerVisual = GetComponentInChildren<PlayerVisual>();
        if (playerVisual == null)
        {
            Debug.LogError("PlayerVisual component is missing on this GameObject or its children!");
        }
        else
        {
            swordCollider = playerVisual.GetComponentInChildren<Collider2D>();
            if (swordCollider == null)
            {
                Debug.LogWarning("Sword collider not found in PlayerVisual!");
            }
        }
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            Debug.Log("Duplicate Player instance destroyed.");
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        Debug.Log("Player instance created and set to DontDestroyOnLoad");

        _rb = GetComponent<Rigidbody2D>();
        if (_rb == null)
        {
            Debug.LogError("Rigidbody2D component is missing on this GameObject!");
        }
        _knockBack = GetComponent<KnockBack>();
        if (_knockBack == null)
        {
            Debug.LogError("KnockBack component is missing on this GameObject!");
        }
        inputActions = new PlayerInputActions();
        LoadBindings();
        inputActions.Player.Enable();
        inputActions.Player.Attack.performed += ctx => HandleAttack();
        inputActions.Player.Dash.performed += ctx => TryDash();
        inputActions.Player.Heal.performed += ctx => Heal();
        inputActions.Player.AreaStrike.performed += ctx => PerformAreaStrike();
        inputActions.Player.Move.performed += ctx => inputVector = ctx.ReadValue<Vector2>();
        inputActions.Player.Move.canceled += ctx => inputVector = Vector2.zero;
        LoadAbilities();
    }

    private void Start()
    {
        if (ShakeOnPlayerHit.Instance == null)
        {
            Debug.LogError("ShakeOnPlayerHit.Instance is null!");
        }
        else
        {
            ShakeOnPlayerHit.Instance.ShakeIfPlayer(0f, 0f);
        }
        _isAlive = true;
        _canTakeDamage = true;
        _currentHealth = _maxHealth;
        _currentMana = _maxMana;
        Debug.Log($"Player Start: MaxHealth={_maxHealth}, CurrentHealth={_currentHealth}");
    }

    private void Update()
    {
        if (playerVisual == null)
        {
            Debug.LogError("playerVisual is null in Update!");
            return;
        }
        if (!_isDashing)
        {
            if (Input.GetKeyDown(KeyCode.F))
            {
                ToggleLightOrb();
            }
            if (Input.GetKeyDown(KeyCode.X)) // Спавн 10 душ при нажатии "X"
            {
                SpawnLightParticles(10); // Спавн 10 душ
            }
        }
        RegenerateMana();
    }

    private void FixedUpdate()
    {
        if (_knockBack != null && _knockBack.IsGettingKnockBack)
            return;
        HandleMovement();
    }

    private void TryDash()
    {
        if (SpendMana(_dashManaCost) && _canDash && _isAlive && !playerIsAttacking) // Dash всегда доступен
        {
            StartCoroutine(Dash());
        }
        else
        {
            Debug.Log("Not enough mana for dash or conditions not met!");
        }
    }

    private IEnumerator Dash()
    {
        _canDash = false;
        _isDashing = true;
        OnPlayerDash?.Invoke(this, EventArgs.Empty);

        dashDirection = inputVector.normalized;
        if (dashDirection == Vector2.zero)
        {
            dashDirection = transform.right;
        }

        ParticleSystem[] particleSystems = GetComponentsInChildren<ParticleSystem>(true);
        ParticleSystem dashPS = particleSystems.FirstOrDefault(ps => ps.gameObject.name == "DashEffect");
        if (dashPS != null)
        {
            dashPS.Play();
            PlaySound(sounds[4]);
        }
        else
        {
            Debug.LogWarning("DashEffect not found in Player!");
        }

        if (hasSharpDash && swordCollider != null)
        {
            swordCollider.enabled = true;
            Debug.Log("Player Dash: Sharp Dash activated, sword collider enabled");
        }

        float elapsedTime = 0f;
        while (elapsedTime < _dashDuration)
        {
            _rb.MovePosition(_rb.position + dashDirection * _dashSpeed * Time.fixedDeltaTime);
            elapsedTime += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }

        if (hasSharpDash && swordCollider != null)
        {
            swordCollider.enabled = false;
        }

        if (dashPS != null)
        {
            dashPS.Stop();
        }

        _isDashing = false;
        yield return new WaitForSeconds(_dashCooldown);
        _canDash = true;
    }

    private void RegenerateMana()
    {
        if (_currentMana < _maxMana)
        {
            _currentMana += _manaRegenRate * Time.deltaTime;
            _currentMana = Mathf.Clamp(_currentMana, 0f, _maxMana);
        }
    }

    public bool SpendMana(float amount)
    {
        if (_currentMana >= amount)
        {
            _currentMana -= amount;
            return true;
        }
        return false;
    }

    public void RestoreMana(float amount)
    {
        _currentMana += amount;
        _currentMana = Mathf.Clamp(_currentMana, 0f, _maxMana);
        Debug.Log($"Mana restored by {amount}. Current mana: {_currentMana}");
    }

    public bool IsRunning()
    {
        return _isRunning;
    }

    public Vector3 GetPlayerScreenPosition()
    {
        return Camera.main.WorldToScreenPoint(transform.position);
    }

    public void TakeDamage(Transform damageSource, int damage, bool applyKnockback = true)
    {
        if (_canTakeDamage && _isAlive && !_isDashing)
        {
            _canTakeDamage = false;
            _currentHealth = Mathf.Max(0, _currentHealth - damage);
            if (applyKnockback && _knockBack != null)
            {
                _knockBack.GetKnockBack(damageSource);
            }

            StartCoroutine(DamageRecoveryRoutine());
            OnPlayerTakeHit?.Invoke(this, EventArgs.Empty);
            PlaySound(sounds[6]);
        }
        if (ShakeOnPlayerHit.Instance != null)
        {
            ShakeOnPlayerHit.Instance.ShakeIfPlayer(5f, 0.1f);
        }
        DetectDeath();
    }

    public void UpgradeMaxHealth(int amount)
    {
        MaxHealth += amount;
        _currentHealth = _maxHealth;
        Debug.Log($"UpgradeMaxHealth: MaxHealth={_maxHealth}, CurrentHealth={_currentHealth}");
        OnMaxHealthChanged?.Invoke(this, _maxHealth);
    }

    public bool IsAlive()
    {
        return _isAlive;
    }

    public int GetAttackIndex()
    {
        return attackIndex;
    }

    public bool IsInIdleState()
    {
        return playerVisual != null && playerVisual.IsInIdleState();
    }

    public bool IsCanTakeDamage()
    {
        return _canTakeDamage;
    }

    public void SetSlowed(float speedMultiplier)
    {
        _currentSpeedMultiplier = speedMultiplier;
    }

    public void EndAttack()
    {
        playerIsAttacking = false;

        if (PlayerVisual.Instance != null && PlayerVisual.Instance.IsInIdleState())
        {
            attackIndex = 0;
        }
    }

    private IEnumerator DamageRecoveryRoutine()
    {
        yield return new WaitForSeconds(_damageRecoveryTime);
        _canTakeDamage = true;
    }

    private void DetectDeath()
    {
        if (_currentHealth == 0)
        {
            _isAlive = false;
            if (_knockBack != null)
            {
                _knockBack.StopKnockBackMovement();
            }
            if (GameInput.Instance != null)
            {
                GameInput.Instance.DisableMovement();
            }

            OnPlayerDeath?.Invoke(this, EventArgs.Empty);
            DeathManager deathManager = FindFirstObjectByType<DeathManager>();
            if (deathManager != null)
            {
                deathManager.ShowDeathScreen();
            }
            else
            {
                Debug.LogError("DeathManager not found in scene!");
            }
        }
    }

    private void HandleMovement()
    {
        if (_rb != null && !_isDashing)
        {
            if (inputVector.magnitude > 0.1f)
            {
                _rb.MovePosition(_rb.position + inputVector.normalized * (_movingSpeed * _currentSpeedMultiplier * Time.fixedDeltaTime));
                _isRunning = true;
                if (Time.time - lastStepTime >= stepInterval)
                {
                    PlaySound(sounds[0]);
                    lastStepTime = Time.time;
                }
            }
            else
            {
                _isRunning = false;
            }
        }
    }

    public void PlayAttackSound()
    {
        PlaySound(sounds[5]);
    }

    public void PlayAttackSound1()
    {
        PlaySound(sounds[5]);
    }

    private void HandleAttack()
    {
        if (!IsAlive() || playerIsAttacking || _isDashing || playerVisual == null) return;

        float timeSinceLastClick = Time.time - lastClickTime;
        lastClickTime = Time.time;

        if (timeSinceLastClick <= doubleClickThreshold)
        {
            PerformAttack(1);
        }
        else
        {
            PerformAttack(0);
        }

        playerIsAttacking = true;
        attackIndex = (attackIndex + 1) % 2;
        OnSwordSwing?.Invoke(this, EventArgs.Empty);
    }

    private void PerformAttack(int attackIndex)
    {
        this.attackIndex = attackIndex;
        playerIsAttacking = true;
        OnSwordSwing?.Invoke(this, EventArgs.Empty);
    }

    private void UseAttack2()
    {
        OnPlayerAttack2?.Invoke(this, EventArgs.Empty);
        PlaySound(sounds[5]);
    }

    private void ToggleLightOrb()
    {
        if (currentLightOrb == null && lightOrbPrefab != null)
        {
            Vector3 spawnPosition = transform.position + new Vector3(0.5f, 0.5f, 0f);
            currentLightOrb = Instantiate(lightOrbPrefab, spawnPosition, Quaternion.identity);
        }
        else if (currentLightOrb != null)
        {
            Destroy(currentLightOrb);
            currentLightOrb = null;
        }
    }

    private void SpawnLightParticles(int count)
    {
        if (soulPrefab != null)
        {
            for (int i = 0; i < count; i++)
            {
                Vector3 offset = new Vector3(UnityEngine.Random.Range(-1f, 1f), UnityEngine.Random.Range(-1f, 1f), 0f).normalized * 0.5f;
                Vector3 spawnPosition = transform.position + offset;
                GameObject particle = Instantiate(soulPrefab, spawnPosition, Quaternion.identity);
                LightParticle lightParticle = particle.GetComponent<LightParticle>();
                if (lightParticle != null)
                {
                    lightParticle.moveSpeed = 2f; // Настройка скорости движения
                    lightParticle.lifetime = 5f;  // Настройка времени жизни
                    lightParticle.value = 1;      // Количество добавляемых душ
                    lightParticle.manaRestoreAmount = 10f; // Количество восстанавливаемой маны
                }
            }
            PlaySound(sounds[5]); // Добавим звук для эффекта
        }
        else
        {
            Debug.LogWarning("soulPrefab is not assigned!");
        }
    }

    public void UnlockAbility(string abilityName)
    {
        switch (abilityName)
        {
            case "Удар по области":
                hasAreaStrike = true;
                SaveAbilities();
                Debug.Log("Способность 'Удар по области' разблокирована!");
                break;
            case "Лечение":
                hasHealing = true;
                SaveAbilities();
                Debug.Log("Способность 'Лечение' разблокирована!");
                break;
            case "Острый рывок":
                hasSharpDash = true;
                SaveAbilities();
                Debug.Log("Способность 'Острый рывок' разблокирована!");
                break;
        }
        OnAbilityUnlocked?.Invoke(this, EventArgs.Empty);
    }

    public bool HasAbility(string abilityName)
    {
        switch (abilityName)
        {
            case "Удар по области": return hasAreaStrike;
            case "Лечение": return hasHealing;
            case "Острый рывок": return hasSharpDash;
            default: return false;
        }
    }

    private void PerformAreaStrike()
    {
        if (hasAreaStrike && SpendMana(10) && canUseAreaStrike && !_isDashing && !playerIsAttacking)
        {
            Vector3 spawnPosition = transform.position;
            GameObject areaStrikeInstance = Instantiate(areaStrikePrefab, spawnPosition, Quaternion.identity);
            AreaStrikeEffect areaStrike = areaStrikeInstance.GetComponent<AreaStrikeEffect>();
            if (areaStrike != null)
            {
                areaStrike.Activate();
            }
            if (playerVisual != null)
            {
                playerVisual.TriggerExplosionAnimation();
            }
            PlaySound(sounds[5]);
            canUseAreaStrike = false;
            StartCoroutine(AreaStrikeCooldown());
            Debug.Log("Player PerformAreaStrike: Ability used successfully");
        }
        else
        {
            Debug.LogWarning("Player PerformAreaStrike: Not enough mana, ability not unlocked, or conditions not met!");
        }
    }

    private IEnumerator AreaStrikeCooldown()
    {
        yield return new WaitForSeconds(areaStrikeCooldown);
        canUseAreaStrike = true;
        Debug.Log("Player AreaStrikeCooldown: Ability ready again");
    }

    private void Heal()
    {
        if (hasHealing && SpendMana(20))
        {
            _currentHealth = Mathf.Min(_maxHealth, _currentHealth + 2);
            Debug.Log("Player Heal: Restored 2 health, current health: " + _currentHealth);
            ParticleSystem[] particleSystems = GetComponentsInChildren<ParticleSystem>(true);
            ParticleSystem healPS = particleSystems.FirstOrDefault(ps => ps.gameObject.name == "HealingEffect");
            if (healPS != null)
            {
                StartCoroutine(HealingEffect(healPS));
            }
            else
            {
                Debug.LogWarning("HealingEffect not found in Player!");
            }
            Debug.Log("Player Heal: Ability used successfully");
        }
        else
        {
            Debug.LogWarning("Player Heal: Healing not available or not enough mana!");
        }
    }

    private IEnumerator HealingEffect(ParticleSystem healPS)
    {
        if (healPS != null && !healPS.isPlaying)
        {
            healPS.Play();
            Debug.Log("Healing effect started");
            float duration = healPS.main.duration;
            yield return new WaitForSeconds(duration);
            healPS.Stop();
            Debug.Log("Healing effect stopped");
        }
    }

    private void SaveAbilities()
    {
        PlayerPrefs.SetInt(AREA_STRIKE_KEY, hasAreaStrike ? 1 : 0);
        PlayerPrefs.SetInt(HEALING_KEY, hasHealing ? 1 : 0);
        PlayerPrefs.SetInt(SHARP_DASH_KEY, hasSharpDash ? 1 : 0);
        PlayerPrefs.Save();
        Debug.Log("Player SaveAbilities: Saved abilities - AreaStrike: " + hasAreaStrike + ", Healing: " + hasHealing + ", SharpDash: " + hasSharpDash);
    }

    private void LoadAbilities()
    {
        hasAreaStrike = PlayerPrefs.GetInt(AREA_STRIKE_KEY, 0) == 1;
        hasHealing = PlayerPrefs.GetInt(HEALING_KEY, 0) == 1;
        hasSharpDash = PlayerPrefs.GetInt(SHARP_DASH_KEY, 0) == 1;
        Debug.Log("Player LoadAbilities: Loaded abilities - AreaStrike: " + hasAreaStrike + ", Healing: " + hasHealing + ", SharpDash: " + hasSharpDash);
    }

    public void ResetAbilities()
    {
        hasAreaStrike = false;
        hasHealing = false;
        hasSharpDash = false;
        SaveAbilities();
        LoadAbilities(); // Перезагружаем способности для синхронизации
        Debug.Log("Player ResetAbilities: All abilities reset to false");
    }

    public void LoadBindings()
    {
        if (PlayerPrefs.HasKey("InputBindings"))
        {
            inputActions.LoadBindingOverridesFromJson(PlayerPrefs.GetString("InputBindings"));
            Debug.Log("Bindings loaded from PlayerPrefs");
        }
    }

    public void ReloadBindings()
    {
        inputActions.Player.Disable();
        inputActions.Dispose();
        inputActions = new PlayerInputActions();
        LoadBindings();
        inputActions.Player.Enable();
        inputActions.Player.Attack.performed += ctx => HandleAttack();
        inputActions.Player.Dash.performed += ctx => TryDash();
        inputActions.Player.Heal.performed += ctx => Heal();
        inputActions.Player.AreaStrike.performed += ctx => PerformAreaStrike();
        inputActions.Player.Move.performed += ctx => inputVector = ctx.ReadValue<Vector2>();
        inputActions.Player.Move.canceled += ctx => inputVector = Vector2.zero;
        Debug.Log("Bindings reloaded");
    }

    private void OnDestroy()
    {
        inputActions.Player.Attack.performed -= ctx => HandleAttack();
        inputActions.Player.Dash.performed -= ctx => TryDash();
        inputActions.Player.Heal.performed -= ctx => Heal();
        inputActions.Player.AreaStrike.performed -= ctx => PerformAreaStrike();
        inputActions.Player.Move.performed -= ctx => inputVector = ctx.ReadValue<Vector2>();
        inputActions.Player.Move.canceled -= ctx => inputVector = Vector2.zero;
        inputActions.Player.Disable();
    }
}