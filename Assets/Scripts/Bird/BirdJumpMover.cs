using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class BirdJumpMover : MonoBehaviour
{
    [SerializeField] private float _moveSpeed;
    [SerializeField] private float _tapForce;
    [SerializeField] private float _rotationSpeed;
    [SerializeField] private float _maxRotationZ;
    [SerializeField] private float _minRotationZ;
    [SerializeField] private EntityRenderer _renderer;

    private Rigidbody2D _body;
    private Quaternion _jumpRotation;
    private Quaternion _fallRotation;

    private void Awake()
    {
        _body = GetComponent<Rigidbody2D>();
        _jumpRotation = Quaternion.Euler(0, 0, _maxRotationZ);
        _fallRotation = Quaternion.Euler(0, 0, _minRotationZ);
    }

    private void Update()
    {
        Transform view = _renderer.transform;
        view.localRotation = Quaternion.Lerp(view.localRotation, _fallRotation, _rotationSpeed * Time.deltaTime);
    }

    internal void Jump()
    {
        _body.linearVelocity = new Vector2(_moveSpeed, _tapForce);
        _renderer.transform.localRotation = _jumpRotation;
    }
}
