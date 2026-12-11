using System.Collections;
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
        StartCoroutine(UpdateControlledEntity(2f));
    }

    private void Update()
    {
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
        if (Entity == null)
            return;

        switch (context.action.name)
        {
            case "Move":
                if (Entity.Movement != null)
                    Entity.Movement.SetInputMovement(context.ReadValue<Vector2>());
                break;
            case "Interact":
                if (!context.performed)
                    return;
                if (Entity.EffectManager != null)
                    Entity.EffectManager.ApplyEffect(EffectDefinitionIds.SpeedUp);

                break;
        }
    }

    private IEnumerator UpdateControlledEntity(float intervalSeconds)
    {
        var wait = new WaitForSeconds(intervalSeconds);

        while (true)
        {
            EntityComponent entity = GetComponentInParent<EntityComponent>();
            if (Entity != entity)
            {
                ResetEntity();
            }

            yield return wait;
        }
    }

}