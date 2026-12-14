using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Health), typeof(Collider2D))]
public class FlockMember : MonoBehaviour
{
    [SerializeField] private Flock _flock;
    [SerializeField] private BirdAnimator _birdAnimator;
    [SerializeField] private Attack _attack;
    [SerializeField, Min(0f)] private float _driftSpeed = 2f;

    private Rigidbody2D _body;
    private Health _health;
    private Collider2D _collider;
    private bool _isDead;

    public bool IsRecruited { get; private set; }

    private void Awake()
    {
        _body = GetComponent<Rigidbody2D>();
        _health = GetComponent<Health>();
        _collider = GetComponent<Collider2D>();
    }

    private void OnEnable()
    {
        _health.HealthEnded += Die;
    }

    private void OnDisable()
    {
        _health.HealthEnded -= Die;

        if (IsRecruited)
            _flock.Remove(this);
    }

    private void FixedUpdate()
    {
        if (!IsRecruited)
            _body.MovePosition(_body.position + Vector2.left * (_driftSpeed * Time.fixedDeltaTime));
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        ProcessContact(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        ProcessContact(other);
    }

    private void ProcessContact(Collider2D other)
    {
        if (_isDead)
            return;

        if (IsRecruited)
        {
            if (other.TryGetComponent(out Ground _))
                Die();

            return;
        }

        _flock.TryRecruit(this, other);
    }

    internal void Join(int playerLayer, AttackTypeCreator projectileCreator, AttackStats attackStats)
    {
        _attack.Initialize(projectileCreator, attackStats.Damage, attackStats.Cooldown);
        IsRecruited = true;
        gameObject.layer = playerLayer;
        _body.linearVelocity = Vector2.zero;
    }

    internal void FireVolleyShot(Vector2 direction)
    {
        _attack.Launch(direction);
    }

    public void Follow(Vector2 position)
    {
        _body.position = position;
    }

    public void PlayFlapAnimation()
    {
        _birdAnimator.PlayFlapAnimation();
    }

    internal void SetVisualRotation(Quaternion rotation)
    {
        _birdAnimator.transform.localRotation = rotation;
    }

    private void Die()
    {
        if (_isDead)
            return;

        _isDead = true;
        _collider.enabled = false;
        _flock.Remove(this);
        Destroy(gameObject);
    }
}
