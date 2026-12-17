using System;
using UnityEngine;

public class FlockMember : MonoBehaviour, IInteractable
{
    protected Health _health;
    protected Attack _attack;
    protected InteractableCollisionHandler _collisionHandler;

    public event Action<FlockMember> NewMemberTouched;

    public event Action<FlockMember> MemberDied;

    protected virtual void Awake()
    {
        _health = GetComponent<Health>();
        _attack = GetComponent<Attack>();
        _collisionHandler = GetComponent<InteractableCollisionHandler>();
    }

    protected virtual void Start()
    {
    }

    public bool IsRecruited { get; protected set; }

    protected virtual void OnEnable()
    {
        _health.HealthEnded += ProcessMemberDied;
        _collisionHandler.CollisionDetected += ProcessContact;
    }

    protected virtual void OnDisable()
    {
        _health.HealthEnded -= ProcessMemberDied;
        _collisionHandler.CollisionDetected -= ProcessContact;
    }

    public void Join(int playerLayer)
    {
        if (IsRecruited)
            return;

        IsRecruited = true;
        gameObject.layer = playerLayer;
    }

    private void ProcessContact(IInteractable interactable)
    {
        if (IsRecruited == false)
            return;

        if (interactable is FlockMember == false)
            return;


        NewMemberTouched?.Invoke((FlockMember)interactable);
    }

    private void ProcessMemberDied()
    {
        MemberDied?.Invoke(this);
    }
}
