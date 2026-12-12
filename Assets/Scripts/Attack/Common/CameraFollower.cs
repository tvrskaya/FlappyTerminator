using UnityEngine;

public class CameraFollower : MonoBehaviour
{
    [SerializeField] private Transform _followEntity;
    [SerializeField] private float _offsetX;

    // private void LateUpdate()
    // {
    //     var cameraPos = transform.position;
    //     cameraPos.x = _followEntity.position.x + _offsetX;

    //     transform.position = cameraPos;
    // }
}
