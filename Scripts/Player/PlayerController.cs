using UnityEngine;
using UnityEngine.InputSystem;

public enum PlayerState
{
    Run,
    Jump,
    ChangeColor
}

public class PlayerController : MonoBehaviour
{
    // 事件中心注册名
    private const string LevelLoadCompleteEventName = "LevelLoadComplete";
    private const string PausePlayerMovementEventName = "PausePlayerMovement";
    private const string ResumePlayerMovementEventName = "ResumePlayerMovement";

    //实例参数配置
    [Header("玩家配置")] public PlayerDataSO playerData;
    [Header("地面检测")] public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    [Header("特效")] public ParticleSystem landEffect;
    public GameObject breakEffectPrefab;
    [Header("失败检测")] public Renderer playerColorRenderer;
    public float groundColorRayDistance = 0.75f;
    [Range(0f, 0.5f)] public float colorTolerance = 0.08f;
    [Header("变色")] public bool debugColorChange;
    public Color startColor = Color.white;
    public float speedLogInterval = 0.1f;

    //组件
    private Rigidbody rb;
    private Collider col;
    private PlayerInput playerInput;
    private Animator animator;

    //输入
    private InputAction jumpAction;
    private InputAction changeColorAction;

    //蓄力
    private float chargeTimer;
    private bool isCharging;

    //状态数据
    private PlayerState currentState;
    private bool isGrounded;
    private bool wasGrounded;
    private bool isGameOver;
    private bool isLevelCompleted;
    private bool isMovementPaused;
    private bool canMoveForward;
    private bool canChangeColor;
    private Renderer currentColorTargetRenderer;
    private float speedLogTimer;

    private bool savedCanMoveForward;
    private bool savedUseGravity;
    private bool savedIsKinematic;
    private bool savedPlayerInputEnabled;
    private Vector3 savedVelocity;
    private Vector3 savedAngularVelocity;
    private float savedAnimatorSpeed;
    private bool hasPauseSnapshot;

    //Animator参数
    private static readonly int RushHash = Animator.StringToHash("Rush");
    private static readonly int SlowScaleHash = Animator.StringToHash("Slow Scale");
    private static readonly int AirHash = Animator.StringToHash("Air");
    private static readonly int SwitchColorHash = Animator.StringToHash("Switch Color");

    private void Awake()
    {
        //组件、参数初始化
        rb = GetComponent<Rigidbody>();
        col = GetComponent<Collider>();
        playerInput = GetComponent<PlayerInput>();
        animator = GetComponent<Animator>();

        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;

        jumpAction = playerInput.actions["Jump & Rush"];
        changeColorAction = playerInput.actions["Change Color"];

        ApplyStartColor();
    }

    private void OnEnable()
    {
        //事件监听
        jumpAction.performed += OnJumpPerformed;
        jumpAction.canceled += OnJumpCanceled;
        changeColorAction.performed += OnChangeColorPerformed;
        EventCenter.Instance.AddEventListener(LevelLoadCompleteEventName, OnLevelLoadComplete);
        EventCenter.Instance.AddEventListener(PausePlayerMovementEventName, OnPausePlayerMovement);
        EventCenter.Instance.AddEventListener(ResumePlayerMovementEventName, OnResumePlayerMovement);
    }

    private void OnDisable()
    {
        //事件监听注销
        jumpAction.performed -= OnJumpPerformed;
        jumpAction.canceled -= OnJumpCanceled;
        changeColorAction.performed -= OnChangeColorPerformed;
        EventCenter.Instance.RemoveEventListener(LevelLoadCompleteEventName, OnLevelLoadComplete);
        EventCenter.Instance.RemoveEventListener(PausePlayerMovementEventName, OnPausePlayerMovement);
        EventCenter.Instance.RemoveEventListener(ResumePlayerMovementEventName, OnResumePlayerMovement);
    }

    private void Update()
    {
        if (playerData == null || isLevelCompleted || isMovementPaused) return;

        //蓄力计时
        if (isCharging)
        {
            chargeTimer += Time.deltaTime;

            //蓄力进度（0~1）
            float progress = Mathf.Clamp01(chargeTimer / playerData.chargeTime);
            EventCenter.Instance.SetEventTrigger("JumpHold", progress);
        }
        
    }

    private void FixedUpdate()
    {
        if (playerData == null) return;

        if (isLevelCompleted)
        {
            StopRigidbodyMotion();
            return;
        }

        if (isMovementPaused)
        {
            StopRigidbodyMotion();
            return;
        }

        wasGrounded = isGrounded;
        RefreshGroundedState();
        if (!wasGrounded && isGrounded) PlayLandEffect();

        CheckGroundColorFailure();
        if (isGameOver) return;

        if (isGrounded && currentState == PlayerState.Jump && !isCharging)
        {
            currentState = PlayerState.Run;
        }
        else if (currentState == PlayerState.ChangeColor)
        {
            currentState = PlayerState.Run;
        }

        Vector3 velocity = rb.velocity;

        //角色始终沿当前朝向前进，速度由配置数据决定
        if (canMoveForward)
        {
            float speed = IsRushing() ? playerData.rushSpeed : playerData.normalSpeed;
            Vector3 moveDirection = GetForwardMoveDirection();
            velocity.x = moveDirection.x * speed;
            velocity.z = moveDirection.z * speed;
        }
        else
        {
            velocity.x = 0f;
            velocity.z = 0f;
        }

        velocity = ApplyExtraGravity(velocity);
        rb.velocity = velocity;

        UpdateAnimatorParameters();
    }

    #region 跳跃 & Rush

    private void OnJumpPerformed(InputAction.CallbackContext context)
    {
        RefreshGroundedState();

        if (!isGrounded) return;

        isCharging = true;
        chargeTimer = 0f;
    }

    private void OnJumpCanceled(InputAction.CallbackContext context)
    {
        if (!isCharging) return;

        RefreshGroundedState();
        isCharging = false;

        if (!isGrounded)
        {
            EventCenter.Instance.SetEventTrigger("JumpHold", 0f);
            chargeTimer = 0f;
            return;
        }

        //计算蓄力跳跃力度
        float t = Mathf.Clamp01(chargeTimer / playerData.chargeTime);
        float jumpForce = Mathf.Lerp(playerData.minJumpForce, playerData.maxJumpForce, t);
        float jumpLaunchSpeed = jumpForce * Mathf.Max(0.1f, playerData.jumpLaunchMultiplier);
        float slowScale = Mathf.Lerp(playerData.maxSlowScale, playerData.minSlowScale, t);

        Vector3 velocity = rb.velocity;
        velocity.y = jumpLaunchSpeed;
        rb.velocity = velocity;

        currentState = PlayerState.Jump;
        isGrounded = false;
        SetAnimatorFloat(SlowScaleHash, slowScale);

        //结束蓄力
        EventCenter.Instance.SetEventTrigger("JumpHold", 0f);
        chargeTimer = 0f;
    }

    #endregion

    #region 变色

    private void OnChangeColorPerformed(InputAction.CallbackContext context)
    {
        if (isGameOver || !canChangeColor) return;
        if (!TryGetCurrentColorTarget(out Color targetColor)) return;
        if (!ChangePlayerColor(targetColor)) return;

        if (debugColorChange) Debug.Log($"[Player] ChangeColor success target={targetColor}");
    }

    #endregion

    public PlayerState GetCurrentState()
    {
        return currentState;
    }

    public void EnterColorChangeZone(Renderer targetRenderer)
    {
        currentColorTargetRenderer = targetRenderer;
        canChangeColor = targetRenderer != null && TryGetCurrentColorTarget(out _);

        if (debugColorChange) Debug.Log($"[Player] EnterColorChangeZone canChangeColor={canChangeColor} target={targetRenderer}");
    }

    public void ExitColorChangeZone(Renderer targetRenderer)
    {
        if (targetRenderer != null && currentColorTargetRenderer != targetRenderer) return;

        currentColorTargetRenderer = null;
        canChangeColor = false;
        RestoreTimeScale();

        if (debugColorChange) Debug.Log("[Player] ExitColorChangeZone");
    }

    public bool CollectColorItem(Renderer targetRenderer)
    {
        if (isGameOver || isLevelCompleted) return false;
        if (!TryGetRendererColor(targetRenderer, false, out Color targetColor)) return false;

        bool changed = ChangePlayerColor(targetColor);
        if (changed && debugColorChange) Debug.Log($"[Player] CollectColorItem success target={targetColor}");

        return changed;
    }

    public void CompleteLevel()
    {
        if (isGameOver || isLevelCompleted) return;

        isLevelCompleted = true;
        isMovementPaused = false;
        isCharging = false;
        canChangeColor = false;
        currentColorTargetRenderer = null;
        currentState = PlayerState.Run;
        RestoreTimeScale();

        if (playerInput != null) playerInput.enabled = false;

        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }

        StopRigidbodyMotion();
    }

    private void RefreshGroundedState()
    {
        if (playerData == null)
        {
            isGrounded = false;
            return;
        }

        Vector3 checkPosition = GetGroundCheckPosition();
        float checkRadius = Mathf.Max(groundCheckRadius, 0.01f);

        isGrounded = Physics.CheckSphere(checkPosition, checkRadius, playerData.groundLayer, QueryTriggerInteraction.Ignore);
    }

    private Vector3 ApplyExtraGravity(Vector3 velocity)
    {
        if (rb == null || playerData == null || isGrounded) return velocity;

        bool isRising = velocity.y > 0f;
        float gravityMultiplier = isRising
            ? Mathf.Max(1f, playerData.riseGravityMultiplier)
            : Mathf.Max(1f, playerData.fallGravityMultiplier);

        if (Mathf.Approximately(gravityMultiplier, 1f)) return velocity;

        velocity += Physics.gravity * ((gravityMultiplier - 1f) * Time.fixedDeltaTime);

        if (!isRising && playerData.maxFallSpeed > 0f) velocity.y = Mathf.Max(velocity.y, -playerData.maxFallSpeed);

        return velocity;
    }

    private Vector3 GetGroundCheckPosition()
    {
        if (groundCheck != null)
            return groundCheck.position;

        if (col != null)
        {
            Bounds bounds = col.bounds;
            float extraDistance = playerData != null ? Mathf.Max(playerData.groundCheckDistance, 0f) : 0f;
            float radius = Mathf.Max(groundCheckRadius, 0.01f);
            return bounds.center + Vector3.down * (bounds.extents.y - radius + extraDistance);
        }

        return transform.position;
    }

    private Vector3 GetForwardMoveDirection()
    {
        Vector3 moveDirection = Vector3.ProjectOnPlane(transform.forward, Vector3.up);

        if (moveDirection.sqrMagnitude < 0.0001f) return Vector3.forward;

        return moveDirection.normalized;
    }

    private bool IsRushing()
    {
        return isCharging && chargeTimer >= playerData.rushTransitionTime;
    }

    private void UpdateAnimatorParameters()
    {
        if (animator == null) return;

        animator.SetBool(RushHash, IsRushing());
        animator.SetBool(AirHash, !isGrounded);
    }

    private void SetAnimatorFloat(int parameterHash, float value)
    {
        if (animator == null) return;
        animator.SetFloat(parameterHash, Mathf.Clamp01(value));
    }

    private void TriggerAnimator(int parameterHash)
    {
        if (animator == null) return;
        animator.SetTrigger(parameterHash);
    }

    private void PlayLandEffect()
    {
        if (landEffect == null) return;

        landEffect.transform.position = GetGroundCheckPosition();
        landEffect.Play();
    }

    private void CheckGroundColorFailure()
    {
        if (isGameOver || isLevelCompleted || !isGrounded) return;
        if (!TryGetPlayerColor(out Color playerColor)) return;
        if (!TryGetGroundColor(out Color groundColor)) return;
        if (AreColorsMatching(playerColor, groundColor)) return;

        TriggerGameOver();
    }

    private bool TryGetGroundColor(out Color groundColor)
    {
        groundColor = default;

        Vector3 rayOrigin = GetGroundCheckPosition() + Vector3.up * 0.1f;
        float rayDistance = Mathf.Max(groundColorRayDistance, groundCheckRadius + 0.1f);

        if (!Physics.Raycast(
                rayOrigin,
                Vector3.down,
                out RaycastHit hit,
                rayDistance,
                playerData.groundLayer,
                QueryTriggerInteraction.Ignore))
        {
            return false;
        }

        Renderer groundRenderer = hit.collider.GetComponent<Renderer>();
        if (groundRenderer == null) groundRenderer = hit.collider.GetComponentInChildren<Renderer>();
        if (groundRenderer == null) groundRenderer = hit.collider.GetComponentInParent<Renderer>();

        return TryGetRendererColor(groundRenderer, false, out groundColor);
    }

    private bool TryGetPlayerColor(out Color playerColor)
    {
        playerColor = default;
        Renderer targetRenderer = GetPlayerColorRenderer();

        return TryGetRendererColor(targetRenderer, false, out playerColor);
    }

    private Renderer GetPlayerColorRenderer()
    {
        if (playerColorRenderer == null)
            playerColorRenderer = GetComponentInChildren<Renderer>();

        return playerColorRenderer;
    }

    private bool TryGetRendererColor(Renderer targetRenderer, bool useInstancedMaterial, out Color targetColor)
    {
        targetColor = default;
        if (targetRenderer == null) return false;

        Material material = useInstancedMaterial ? targetRenderer.material : targetRenderer.sharedMaterial;
        if (material == null) return false;

        if (material.HasProperty("_BaseColor"))
        {
            targetColor = material.GetColor("_BaseColor");
            return true;
        }

        if (material.HasProperty("_Color"))
        {
            targetColor = material.GetColor("_Color");
            return true;
        }

        return false;
    }

    private bool AreColorsMatching(Color firstColor, Color secondColor)
    {
        return Mathf.Abs(firstColor.r - secondColor.r) <= colorTolerance
               && Mathf.Abs(firstColor.g - secondColor.g) <= colorTolerance
               && Mathf.Abs(firstColor.b - secondColor.b) <= colorTolerance;
    }

    private bool TryGetCurrentColorTarget(out Color targetColor)
    {
        targetColor = default;
        if (currentColorTargetRenderer == null)
        {
            canChangeColor = false;
            return false;
        }

        canChangeColor = TryGetRendererColor(currentColorTargetRenderer, false, out targetColor);
        return canChangeColor;
    }

    private bool ApplyPlayerColor(Color targetColor)
    {
        Renderer targetRenderer = GetPlayerColorRenderer();
        if (targetRenderer == null) return false;

        Material playerMaterial = targetRenderer.sharedMaterial;
        if (playerMaterial == null) return false;

        bool applied = false;
        if (playerMaterial.HasProperty("_BaseColor"))
        {
            playerMaterial.SetColor("_BaseColor", targetColor);
            applied = true;
        }

        if (playerMaterial.HasProperty("_Color"))
        {
            playerMaterial.SetColor("_Color", targetColor);
            applied = true;
        }

        return applied;
    }

    private bool ChangePlayerColor(Color targetColor)
    {
        if (!ApplyPlayerColor(targetColor)) return false;

        TriggerAnimator(SwitchColorHash);
        currentState = PlayerState.ChangeColor;
        RestoreTimeScale();
        return true;
    }

    private void ApplyStartColor()
    {
        ApplyPlayerColor(startColor);
    }

    private void TriggerGameOver()
    {
        if (isGameOver) return;
        isGameOver = true;

        if (breakEffectPrefab != null)
            Instantiate(breakEffectPrefab, transform.position, Quaternion.identity);

        PanelManager.Instance.HidePanels("Game Panel", "Gaming Menu Panel", "Timer Panel");
        PanelManager.Instance.PanelDisplay<GameOverPanel>("Gaming/", "Game Over Panel", UILayer.Top);

        gameObject.SetActive(false);
    }

    private void RestoreTimeScale()
    {
        Time.timeScale = 1f;
    }

    private void OnLevelLoadComplete()
    {
        canMoveForward = false;
        isMovementPaused = false;
        hasPauseSnapshot = false;
    }

    private void OnPausePlayerMovement()
    {
        if (isGameOver || isLevelCompleted || isMovementPaused || rb == null) return;

        savedCanMoveForward = canMoveForward;
        savedUseGravity = rb.useGravity;
        savedIsKinematic = rb.isKinematic;
        savedPlayerInputEnabled = playerInput != null && playerInput.enabled;
        savedVelocity = rb.velocity;
        savedAngularVelocity = rb.angularVelocity;
        savedAnimatorSpeed = animator != null ? animator.speed : 1f;
        hasPauseSnapshot = true;

        isMovementPaused = true;
        canMoveForward = false;

        if (playerInput != null) playerInput.enabled = false;

        if (animator != null) animator.speed = 0f;

        rb.useGravity = false;
        rb.isKinematic = true;
        StopRigidbodyMotion();
    }

    private void OnResumePlayerMovement()
    {
        if (isGameOver || isLevelCompleted) return;

        if (!hasPauseSnapshot)
        {
            isMovementPaused = false;
            canMoveForward = true;
            return;
        }

        isMovementPaused = false;
        canMoveForward = savedCanMoveForward;

        if (playerInput != null) playerInput.enabled = savedPlayerInputEnabled;

        if (animator != null) animator.speed = savedAnimatorSpeed;

        if (rb != null)
        {
            rb.isKinematic = savedIsKinematic;
            rb.useGravity = savedUseGravity;
            rb.velocity = savedVelocity;
            rb.angularVelocity = savedAngularVelocity;
        }

        hasPauseSnapshot = false;
    }

    private void StopRigidbodyMotion()
    {
        if (rb == null) return;

        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }
}
