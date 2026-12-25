using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    public Vector2 MoveDirection { get; private set; }
    public bool isFiring { get; private set; }

    private PlayerControls controls;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        controls = new PlayerControls();
    }

    private void OnEnable()
    {
        controls.Gameplay.Enable();

        controls.Gameplay.Move.performed += OnMove;
        controls.Gameplay.Move.canceled += OnMove;

        controls.Gameplay.Fire.performed += OnFireStarted;
        controls.Gameplay.Fire.canceled += OnFireCanceled;
    }

    private void OnDisable()
    {

        controls.Gameplay.Move.performed -= OnMove;
        controls.Gameplay.Move.canceled -= OnMove;

        controls.Gameplay.Fire.performed -= OnFireStarted;
        controls.Gameplay.Fire.canceled -= OnFireCanceled;

        controls.Gameplay.Enable();

    }

    private void OnMove(InputAction.CallbackContext context)
    {
        MoveDirection = context.ReadValue<Vector2>();
    }

    private void OnFireStarted(InputAction.CallbackContext context)
    {
        isFiring = true;
    }

    private void OnFireCanceled(InputAction.CallbackContext context)
    {
        isFiring = false;
    }


}
