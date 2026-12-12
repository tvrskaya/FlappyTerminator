using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(SpriteRenderer))]
public class Projectile : BaseAttackType
{
    [SerializeField] private float _speed = 10f;
    [SerializeField] private float _lifetime = 2f;

    private Rigidbody2D _rigidbody2D;
    private HealthCollisionHandler _collisionHandler;
    private SpriteRenderer _spriteRenderer;
    private bool _hasHit;

    private void Awake()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();
        _collisionHandler = GetComponent<HealthCollisionHandler>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _spriteRenderer.sprite = _attackView.View; 
    }

    private void OnEnable()
    {
        _collisionHandler.CollisionDetected += ProcessCollision;
    }

    protected override void OnDisable()
    {
        _collisionHandler.CollisionDetected -= ProcessCollision;
        _rigidbody2D.linearVelocity = Vector2.zero;

        base.OnDisable();
    }

    protected override void OnAttackFinished()
    {
        _rigidbody2D.linearVelocity = Vector2.zero;
    }

    public override void Initialize(int damage, Vector2 direction, LayerMask mask)
    {
        base.Initialize(damage, direction, mask);
        _hasHit = false;
    }

    protected override IEnumerator AttackRoutine()
    {
        float endTime = Time.time + _lifetime;
        _rigidbody2D.linearVelocity = _direction * _speed;

        while (!_hasHit && Time.time < endTime)
        {
            yield return null;
        }

        EndAttack();
    }

    private void ProcessCollision(Health other)
    {
        if (_hasHit || (_mask.value & (1 << other.gameObject.layer)) == 0)
            return;
        
        _hasHit = true;
        _rigidbody2D.linearVelocity = Vector2.zero;
        other.TakeDamage(_damage);
    }
}
