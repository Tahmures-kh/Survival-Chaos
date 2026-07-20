using UnityEngine;

public class EnemyFollow : MonoBehaviour
{
    public float moveSpeed = 2.5f;

    private Rigidbody2D rb;
    private Transform player;

    private float baseMoveSpeed;
    private float stopUntilTime = 0f;
    private float immobilizedUntilTime = 0f;
    private float statusSpeedMultiplier = 1f;

    public float CurrentSpeedMultiplier => statusSpeedMultiplier;
    public bool IsMovementBlocked => Time.time < stopUntilTime || Time.time < immobilizedUntilTime;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        baseMoveSpeed = moveSpeed;
    }

    private bool speedInitialized = false;

    // Scaled base speed, safe to read after Start. Used by archetype AI
    // (archer stop-and-shoot, berserker rage) as its reference speed.
    public float BaseMoveSpeed => speedInitialized ? baseMoveSpeed : moveSpeed;

    void Start()
    {
        InitializeSpeed();

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
            player = playerObject.transform;
    }

    // Applies the time-scaling multiplier to whatever moveSpeed currently is.
    // ApplyArchetype runs between Awake and Start, so archetype speeds set
    // before Start are picked up here (previously they were overwritten).
    void InitializeSpeed()
    {
        if (speedInitialized) return;

        float multiplier = EnemyScalingManager.Instance != null
            ? EnemyScalingManager.Instance.GetSpeedMultiplier()
            : 1f;

        baseMoveSpeed = moveSpeed * multiplier;
        moveSpeed = baseMoveSpeed;
        speedInitialized = true;
    }

    // For AI code that wants to change the enemy's base speed at any time
    // (pre- or post-Start) without worrying about double time-scaling.
    public void SetBaseMoveSpeed(float speed)
    {
        if (speedInitialized)
        {
            float multiplier = EnemyScalingManager.Instance != null
                ? EnemyScalingManager.Instance.GetSpeedMultiplier()
                : 1f;

            baseMoveSpeed = speed * multiplier;
            moveSpeed = baseMoveSpeed;
        }
        else
        {
            moveSpeed = speed; // InitializeSpeed will scale it in Start
        }
    }

    void FixedUpdate()
    {
        if (player == null) return;
        if (IsMovementBlocked) return;

        Vector2 currentPosition = rb.position;
        Vector2 targetPosition = player.position;
        Vector2 direction = (targetPosition - currentPosition).normalized;

        // moveSpeed (not baseMoveSpeed) so AI speed changes (archer stop,
        // berserker rage, boss enrage, shaman buff) actually take effect.
        float finalMoveSpeed = moveSpeed * statusSpeedMultiplier;
        rb.MovePosition(currentPosition + direction * finalMoveSpeed * Time.fixedDeltaTime);
    }

    // Small hit-stun/knockback pause. Used by normal damage feedback.
    public void StopMoving(float duration)
    {
        stopUntilTime = Mathf.Max(stopUntilTime, Time.time + Mathf.Max(0f, duration));
    }

    // Hard crowd-control pause. Used by Root and Freeze.
    public void Immobilize(float duration)
    {
        immobilizedUntilTime = Mathf.Max(immobilizedUntilTime, Time.time + Mathf.Max(0f, duration));
    }

    // Soft movement control. Used by Slow/Freeze slow effects.
    // Applied as a multiplier in FixedUpdate so it stacks cleanly with
    // AI speed changes instead of overwriting them.
    public void SetStatusSpeedMultiplier(float multiplier)
    {
        statusSpeedMultiplier = Mathf.Clamp(multiplier, 0f, 1f);
    }

    public void ClearStatusSpeedMultiplier()
    {
        statusSpeedMultiplier = 1f;
    }
}
