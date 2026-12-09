using UnityEngine;

public class EntityComponent : BaseBehaviour
{
    public MovementController movement;

    protected override void Awake()
    {
        base.Awake();
        movement = Entity.GetComponentInChildren<MovementController>();
    }
}
