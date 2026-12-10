using Game.Constants;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInput))]
public class PlayerInputController : BaseBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerInput playerInput;

    protected override void Awake()
    {
        base.Awake();
        playerInput = GetComponent<PlayerInput>();
    }

    private void OnEnable() => SubscribeEvent();
    private void OnDisable() => UnsubscribeEvent();

    private void SubscribeEvent()
    {
        if (playerInput != null)
        {
            playerInput.onActionTriggered += HandleOnActionTriggered;
        }
    }

    private void UnsubscribeEvent()
    {
        if (playerInput != null)
        {
            playerInput.onActionTriggered -= HandleOnActionTriggered;
        }
    }

    private void HandleOnActionTriggered(InputAction.CallbackContext context)
    {
        switch (context.action.name)
        {
            case "Move":
                if (Entity.Movement != null)
                    Entity.Movement.SetInputMovement(context.ReadValue<Vector2>());
                break;
            case "Interact":
                if (!context.performed)
                    return;
                Log.Info(this, "hiii");
                if (Entity.EffectManager != null)
                    Entity.EffectManager.AddEffect(EffectDefinitionIds.SpeedUp);

                break;
        }
    }

}