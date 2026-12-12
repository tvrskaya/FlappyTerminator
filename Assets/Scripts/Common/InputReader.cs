using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputReader : MonoBehaviour
{
    private static readonly string JumpActionName = "Jump";
    private static readonly string AttackActionName = "Attack";

    private InputAction _jumpAction;
    private InputAction _attackAction;

    public event Action JumpPressed;
    public event Action AttackPressed;

    private void Start()
    {
        _jumpAction = InputSystem.actions.FindAction(JumpActionName);
        _attackAction = InputSystem.actions.FindAction(AttackActionName);
    }

    private void Update()
    {
        ProcessJump();
        ProcessAttack();
    }

    private void ProcessJump()
    {
        if (_jumpAction.WasPressedThisFrame())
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
