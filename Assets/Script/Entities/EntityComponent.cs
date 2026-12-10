using UnityEngine;

public class EntityComponent : BaseBehaviour
{
    public MovementController Movement { get; private set; }
    public EffectManagerComponent EffectManager { get; private set; }

    protected override void Awake()
    {
        base.Awake();
        Movement = Entity.GetComponentInChildren<MovementController>();
        EffectManager = Entity.GetComponentInChildren<EffectManagerComponent>();
    }
}
