using UnityEngine;

public class GroundMover : MonoBehaviour
{
    [SerializeField] private Ground _ground;
    [SerializeField] private float _groundMovingSpeed;
    [SerializeField] private float _moveOffset;

    private Vector3 _groundInitialPosition;

    private void Awake()
    {
        _groundInitialPosition = _ground.transform.localPosition;
    }

    private void Update()
    {
        Transform groundTransform = _ground.transform;
        Vector3 position = groundTransform.localPosition;
        position.x -= _groundMovingSpeed * Time.deltaTime;

        float distanceTraveled = _groundInitialPosition.x - position.x;

        if (_moveOffset > 0f && distanceTraveled >= _moveOffset)
        {
            position.x = _groundInitialPosition.x - distanceTraveled % _moveOffset;
        }

        groundTransform.localPosition = position;
    }
}
