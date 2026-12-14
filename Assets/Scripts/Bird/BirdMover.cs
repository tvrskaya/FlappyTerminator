using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class BirdMover : MonoBehaviour
{
    [SerializeField] private float _moveSpeed;
    [SerializeField] private float _tapForce;
    [SerializeField] private float _rotationSpeed;
    [SerializeField] private float _maxRotationZ;
    [SerializeField] private float _minRotationZ;
    [SerializeField] private EntityRenderer _renderer;

    private Vector3 _startPosition;
    private Rigidbody2D _rigidbody2D;
    private Quaternion _maxRotation;
    private Quaternion _minRotation;

    internal Quaternion VisualRotation => _renderer.transform.localRotation;

    private void Awake()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();
        _startPosition = transform.position;

        _maxRotation = Quaternion.Euler(0, 0, _maxRotationZ);
        _minRotation = Quaternion.Euler(0, 0, _minRotationZ);
    }

    private void Update()
    {
        _renderer.transform.localRotation = Quaternion.Lerp(_renderer.transform.localRotation, _minRotation, _rotationSpeed * Time.deltaTime);
    }

    public void Jump()
    {
        _rigidbody2D.linearVelocity = new Vector2(_moveSpeed, _tapForce);
        _renderer.transform.localRotation = _maxRotation;
    }

    public void Reset()
    {
        transform.position = _startPosition;
        _renderer.transform.localRotation = Quaternion.identity;
        _rigidbody2D.linearVelocity = Vector2.zero;
    }
}
