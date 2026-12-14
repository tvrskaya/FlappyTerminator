using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Bird : MonoBehaviour
{
    [SerializeField] private Attack _attack;
    [SerializeField] private AttackTypeCreator _attackTypeCreator;
    [SerializeField] private AttackStats _attackStats;
    [SerializeField] private Health _health;
    [SerializeField] private BirdAnimator _birdAnimator;

    private InteractableCollisionHandler _collisionHandler;

    private InputReader _inputReader;
    private BirdMover _birdMover;
    private BirdJumpMover _jumpMover;

    public event Action BirdDied;

    private void Awake()
    {
        _birdMover = GetComponent<BirdMover>();
        _jumpMover = GetComponent<BirdJumpMover>();
        _collisionHandler = GetComponent<InteractableCollisionHandler>();
    }

    private void Start()
    {
        _attack.Initialize(_attackTypeCreator, _attackStats.Damage, _attackStats.Cooldown);
    }

    private void OnEnable()
    {
        _health.HealthEnded += ProcessHealthEnded;
        if (_collisionHandler != null)
            _collisionHandler.CollisionDetected += ProcessCollision;
    }

    private void OnDisable()
    {
        _health.HealthEnded -= ProcessHealthEnded;
        if (_collisionHandler != null)
            _collisionHandler.CollisionDetected -= ProcessCollision;
        DisconnectInput();
    }

    public void Initialize(InputReader reader)
    {
        DisconnectInput();
        _inputReader = reader;

        _inputReader.AttackPressed += _attack.PerformAttack;
        if (_jumpMover != null)
            _inputReader.JumpPressed += Jump;
        if (_birdMover != null)
            _inputReader.PointerPositionRead += _birdMover.SetPointerPosition;
    }

    private void DisconnectInput()
    {
        if (_inputReader == null)
            return;

        _inputReader.AttackPressed -= _attack.PerformAttack;
        _inputReader.JumpPressed -= Jump;
        if (_birdMover != null)
            _inputReader.PointerPositionRead -= _birdMover.SetPointerPosition;
        _inputReader = null;
    }

    private void Jump()
    {
        _jumpMover.Jump();
        _birdAnimator.PlayFlapAnimation();
    }

    public void Reset()
    {
        _health.Reset();
    }

    private void ProcessHealthEnded()
    {
        BirdDied?.Invoke();
    }

    private void ProcessCollision(IInteractable interactable)
    {
        if (interactable is Ground)
        {
            BirdDied?.Invoke();
        }
    }
}
