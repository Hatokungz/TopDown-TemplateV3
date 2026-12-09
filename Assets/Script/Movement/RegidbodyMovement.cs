using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class RigidbodyMovement : BaseBehaviour
{
    [Header("References")]
    [SerializeField] private Rigidbody2D rb;

    protected override void Awake()
    {
        base.Awake();
        rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        UpdateVelocity();
    }

    private void UpdateVelocity()
    {
        if (Entity.movement == null)
            return;

        rb.linearVelocity = Entity.movement.CurrentVelocity;
    }
}