using UnityEngine;

public class TransformMovement : BaseBehaviour
{
    private void FixedUpdate()
    {
        UpdateVelocity();
    }

    private void UpdateVelocity()
    {
        if (Entity.Movement == null)
            return;

        transform.position += (Vector3)Entity.Movement.CurrentVelocity * Time.fixedDeltaTime;
    }
}