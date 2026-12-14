using System;
using UnityEngine;

[RequireComponent(typeof(BirdMover))]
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

    public event Action BirdDied;
    public event Action Jumped;

    private void Awake()
    {
        _birdMover = GetComponent<BirdMover>();
        _collisionHandler = GetComponent<InteractableCollisionHandler>();
    }

    private void Start()
    {
        _attack.Initialize(_attackTypeCreator, _attackStats.Damage, _attackStats.Cooldown);
    }

    private void OnEnable()
    {
        _health.HealthEnded += ProcessHealthEnded;
        _collisionHandler.CollisionDetected += ProcessCollision;
    }

    private void OnDisable()
    {
        _health.HealthEnded -= ProcessHealthEnded;
        _collisionHandler.CollisionDetected -= ProcessCollision;
        DisconnectInput();
    }

    public void Initialize(InputReader reader)
    {
        DisconnectInput();
        _inputReader = reader;

        _inputReader.AttackPressed += _attack.PerformAttack;
        _inputReader.JumpPressed += Jump;
    }

    private void DisconnectInput()
    {
        if (_inputReader == null)
            return;

        _inputReader.AttackPressed -= _attack.PerformAttack;
        _inputReader.JumpPressed -= Jump;
        _inputReader = null;
    }

    private void Jump()
    {
        _birdMover.Jump();
        _birdAnimator.PlayFlapAnimation();
        Jumped?.Invoke();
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
