using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class BirdMover : MonoBehaviour
{
    [SerializeField] private Camera _pointerCamera;
    [SerializeField, Min(0.01f)] private float _pointerFollowSpeed = 25f;
    [SerializeField] private Vector2 _pointerEdgePadding = new Vector2(1.1f, 0.6f);

    private Vector3 _startPosition;
    private Rigidbody2D _rigidbody2D;
    private Vector2? _pointerPosition;

    private void Awake()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();
        _startPosition = transform.position;
    }

    private void FixedUpdate()
    {
        if (_pointerCamera != null && _pointerPosition.HasValue)
            _rigidbody2D.MovePosition(GetFormationAnchor());
    }

    internal void SetPointerPosition(Vector2 position)
    {
        _pointerPosition = position;
    }

    internal Vector2 GetFormationAnchor()
    {
        Vector2 position = _rigidbody2D.position;
        if (_pointerCamera == null || !_pointerPosition.HasValue)
            return position;

        float depth = transform.position.z - _pointerCamera.transform.position.z;
        Vector2 target = _pointerCamera.ScreenToWorldPoint(new Vector3(_pointerPosition.Value.x, _pointerPosition.Value.y, depth));
        Vector2 min = (Vector2)_pointerCamera.ViewportToWorldPoint(new Vector3(0f, 0f, depth));
        Vector2 max = (Vector2)_pointerCamera.ViewportToWorldPoint(new Vector3(1f, 1f, depth));
        Vector2 padding = Vector2.Min(_pointerEdgePadding, (max - min) * 0.5f);
        target.x = Mathf.Clamp(target.x, min.x + padding.x, max.x - padding.x);
        target.y = Mathf.Clamp(target.y, min.y + padding.y, max.y - padding.y);
        return Vector2.MoveTowards(position, target, _pointerFollowSpeed * Time.fixedDeltaTime);
    }

    public void Reset()
    {
        _pointerPosition = null;
        transform.position = _startPosition;
        _rigidbody2D.linearVelocity = Vector2.zero;
    }
}
