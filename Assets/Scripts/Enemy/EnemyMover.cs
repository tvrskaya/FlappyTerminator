using System.Collections;
using UnityEngine;

public class EnemyMover : MonoBehaviour
{
    [SerializeField] private float _moveSpeed;

    private Rigidbody2D _rgbody2d;

    private Coroutine _moveToPointRoutine;

    private void Awake()
    {
        _rgbody2d = GetComponent<Rigidbody2D>();
    }

    public void FlyLeft()
    {
        _rgbody2d.linearVelocity = Vector2.left * _moveSpeed;
    }

    public void MoveToPoint(Transform targetPoint)
    {
        StopMoving();
        _moveToPointRoutine = StartCoroutine(MoveToPointRoutine(targetPoint));
    }

    private void StopMoving()
    {
        if (_moveToPointRoutine != null)
        {
            StopCoroutine(_moveToPointRoutine);
            _moveToPointRoutine = null;
        }
    }

    private IEnumerator MoveToPointRoutine(Transform currentTarget)
    {
        var wait = new WaitForEndOfFrame();

        while (transform.position != currentTarget.transform.position)
        {
            var direction = currentTarget.position - transform.position;
            transform.Translate(direction * _moveSpeed * Time.deltaTime);

            yield return wait;
        }
    }
}
