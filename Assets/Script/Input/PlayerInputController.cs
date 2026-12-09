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
                if (Entity.movement != null)
                    Entity.movement.SetInputMovement(context.ReadValue<Vector2>());
                break;
        }
    }

}