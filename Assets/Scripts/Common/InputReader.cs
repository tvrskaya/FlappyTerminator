using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputReader : MonoBehaviour
{
    [SerializeField] private string _actionMapName = "Main";

    private static readonly string JumpActionName = "Jump";
    private static readonly string AttackActionName = "Attack";

    private InputAction _jumpAction;
    private InputAction _attackAction;
    private InputAction _pointerPosition;

    public event Action JumpPressed;
    public event Action AttackPressed;
    public event Action<Vector2> PointerPositionRead;

    private void Start()
    {
        var map = InputSystem.actions.FindActionMap(_actionMapName, throwIfNotFound: true);
        _jumpAction = map.FindAction(JumpActionName);
        _attackAction = map.FindAction(AttackActionName, throwIfNotFound: true);
        _pointerPosition = map.FindAction("PointerPosition");
    }

    private void Update()
    {
        if (_pointerPosition != null)
        {
            if (Time.timeScale == 0f || Mouse.current == null)
                return;

            PointerPositionRead?.Invoke(_pointerPosition.ReadValue<Vector2>());
        }

        ProcessJump();
        ProcessAttack();
    }

    private void ProcessJump()
    {
        if (_jumpAction != null && _jumpAction.IsPressed())
        {
            JumpPressed?.Invoke();
        }
    }

    private void ProcessAttack()
    {
        if (_attackAction.IsPressed())
        {
            AttackPressed?.Invoke();
        }
    }
}
