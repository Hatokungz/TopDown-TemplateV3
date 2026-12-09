using UnityEngine;

public class TransformMovement : BaseBehaviour
{
    private void FixedUpdate()
    {
        UpdateVelocity();
    }

    private void UpdateVelocity()
    {
        if (Entity.movement == null)
            return;

        transform.position += (Vector3)Entity.movement.CurrentVelocity * Time.fixedDeltaTime;
    }
}