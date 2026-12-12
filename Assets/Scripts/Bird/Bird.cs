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
        StopListeningToInput();

        _health.HealthEnded -= ProcessHealthEnded;
        _collisionHandler.CollisionDetected -= ProcessCollision;
    }

    public void Initialize(InputReader reader)
    {
        StopListeningToInput();

        _inputReader = reader;

        _inputReader.AttackPressed += _attack.PerformAttack;
        _inputReader.JumpPressed += _birdMover.Jump;
        _inputReader.JumpPressed += _birdAnimator.PlayFlapAnimation;
    }

    public void StopListeningToInput()
    {
        if (_inputReader == null)
        {
            return;
        }

        _inputReader.AttackPressed -= _attack.PerformAttack;
        _inputReader.JumpPressed -= _birdMover.Jump;
        _inputReader.JumpPressed -= _birdAnimator.PlayFlapAnimation;
        _inputReader = null;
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
