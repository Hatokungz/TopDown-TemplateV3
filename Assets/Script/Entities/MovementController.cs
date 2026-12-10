using UnityEngine;

public class MovementController : BaseBehaviour
{

    const float MINIMUM_SPEED_POSSIBLE = 0f;
    const float MAXIMUM_SPEED_POSSIBLE = 12f;
    const float INITIAL_SPEED = 4f;

    [Header("Movement Settings")]
    [SerializeField] private bool canMove = true;
    [SerializeField] private float initialSpeed = INITIAL_SPEED;

    private float baseSpeed = INITIAL_SPEED;
    private float targetSpeed = INITIAL_SPEED;
    private float currentSpeed;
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

    protected override void Awake()
    {
        base.Awake();
        baseSpeed = initialSpeed;
    }

    private void Start()
    {
        CalculateTargetSpeed();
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
        CalculateTargetSpeed();
    }

    private void CalculateTargetSpeed()
    {

        if (Entity.EffectManager == null)
            return;

        float flat = 0;
        float modifier = 1f;
        float cap = MAXIMUM_SPEED_POSSIBLE;
        float set = 0;

        int currentPriority = int.MinValue;
        bool hasSetModifierType = false;

        for (int i = Entity.EffectManager.OrderedEffects.Count - 1; i >= 0; i--)
        {
            Effect effect = Entity.EffectManager.OrderedEffects[i];

            if (effect.AffectedStat != AffectedStat.MovementSpeed)
                continue;

            switch (effect.ModifierType)
            {
                case ModifierType.FlatAddition:
                    flat += effect.Value;
                    break;

                case ModifierType.Multiplier:
                    modifier *= effect.Value;
                    break;

                case ModifierType.Cap:
                    cap = effect.Value < cap && effect.Value >= 0 ? effect.Value : cap;
                    break;

                case ModifierType.Set:
                    if (currentPriority > effect.EffectPriority)
                        continue;

                    hasSetModifierType = true;
                    set = effect.Value;
                    currentPriority = effect.EffectPriority;
                    break;
            }
        }

        float resultSpeed = hasSetModifierType ? set : (baseSpeed * modifier) + flat / 100;

        targetSpeed = Mathf.Clamp(resultSpeed, MINIMUM_SPEED_POSSIBLE, cap);

    }

}