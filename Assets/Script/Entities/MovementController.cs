using UnityEngine;

public class MovementController : BaseBehaviour
{

    [Header("Movement Settings")]
    [SerializeField] private bool canMove = true;

    private float currentSpeed;
    private float targetSpeed;
    private float accelerationForce = 6f;
    private float decelerationForce = 12f;
    private float speedChangeVelocity;
    private Vector2 currentVelocity;
    private Vector2 targetVelocity;
    private Vector2 movementInput;

    public bool CanMove => canMove;
    public bool IsMoving => currentVelocity.sqrMagnitude > 0.1f;
    public Vector2 CurrentVelocity => currentVelocity;
    private bool IsTurning =>
        currentVelocity.sqrMagnitude > 0.001f &&
        targetVelocity.sqrMagnitude > 0.001f &&
        Vector2.Dot(currentVelocity.normalized, targetVelocity.normalized) < 0.99f;

    private void Start()
    {
        UpdateTargetSpeed();
    }

    private void FixedUpdate()
    {
        CalculateSpeed();
        CalculateTargetVelocity();
        CalculateVelocity();
    }

    private void OnEnable() => SubscribeEvent();
    private void OnDisable() => UnsubscribeEvent();

    public void SetInputMovement(Vector2 inputVelocity)
    {
        if (
            !float.IsFinite(inputVelocity.x) ||
            !float.IsFinite(inputVelocity.y)
        )
        {
            Log.Warning(this, $"Invalid value '({inputVelocity.x}, {inputVelocity.y})'. ");
            return;
        }

        movementInput = Vector2.ClampMagnitude(inputVelocity, 1);

    }

    private void CalculateSpeed()
    {

        if (!canMove)
            return;

        float desiredSpeed = targetSpeed;

        float rate = currentSpeed > desiredSpeed ?
            decelerationForce : accelerationForce;

        float smoothTime = 1f / Mathf.Max(rate, 0.001f);

        currentSpeed = Mathf.SmoothDamp(
            currentSpeed,
            desiredSpeed,
            ref speedChangeVelocity,
            smoothTime,
            float.MaxValue,
            Time.fixedDeltaTime
        );

    }

    private void CalculateTargetVelocity()
    {

        if (!canMove)
        {
            targetVelocity = Vector2.zero;
            return;
        }

        targetVelocity = currentSpeed * movementInput;

    }

    private void CalculateVelocity()
    {
        bool shouldBrake = movementInput == Vector2.zero || IsTurning || !canMove;

        float rate = shouldBrake ?
            decelerationForce : accelerationForce;

        float smooth = GetSmoothFactor(rate, Time.fixedDeltaTime);

        currentVelocity = Vector2.Lerp(currentVelocity, targetVelocity, smooth);
    }

    private float GetSmoothFactor(float rate, float deltaTime)
    {
        return 1f - Mathf.Exp(-rate * deltaTime);
    }

    private void SubscribeEvent()
    {
        if (Entity.EffectManager != null)
        {
            Entity.EffectManager.OnEffectChanges += HandleOnEffectChanges;
        }
    }

    private void UnsubscribeEvent()
    {
        if (Entity.EffectManager != null)
        {
            Entity.EffectManager.OnEffectChanges -= HandleOnEffectChanges;
        }
    }

    private void HandleOnEffectChanges()
    {
        UpdateTargetSpeed();
    }

    private void UpdateTargetSpeed()
    {
        if (Entity.StatManager != null)
        {
            targetSpeed = Entity.StatManager.GetStatValue(AffectedStat.MovementSpeed);
        }
    }

}