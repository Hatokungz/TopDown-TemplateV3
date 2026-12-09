using UnityEngine;

public class MovementController : BaseBehaviour
{

    const float MINIMUM_SPEED_POSSIBLE = 0f;
    const float MAXIMUM_SPEED_POSSIBLE = 8f;
    const float INITIAL_SPEED = 2f;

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

    private void FixedUpdate()
    {
        CalculateSpeed();
        CalculateTargetVelocity();
        CalculateVelocity();
    }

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

        float desiredSpeed = IsMoving ? targetSpeed : baseSpeed;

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

}