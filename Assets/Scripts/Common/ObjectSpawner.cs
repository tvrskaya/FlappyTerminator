using UnityEngine;
using UnityEngine.Pool;

public class ObjectCreator<TPrefab> : MonoBehaviour where TPrefab : Component
{
    [SerializeField] private TPrefab _prefab;
    [SerializeField] private int _poolCapacity = 10;
    [SerializeField] private int _poolMaxSize = 10;

    private ObjectPool<TPrefab> _objectsPool;

    protected TPrefab Prefab => _prefab;

    private void Awake()
    {
        _objectsPool = new ObjectPool<TPrefab>(
            createFunc: CreateObject,
            actionOnGet: ActionOnGet,
            actionOnRelease: ProcessOnRelease,
            actionOnDestroy: ProcessOnDestroy,
            collectionCheck: true,
            defaultCapacity: _poolCapacity,
            maxSize: _poolMaxSize
        );
    }

    private void OnDestroy()
    {
        _objectsPool?.Clear();
    }

    public TPrefab Get()
    {
        return _objectsPool.Get();
    }

    public void Release(TPrefab instance)
    {
        _objectsPool.Release(instance);
    }

    protected virtual void ActionOnGet(TPrefab instance)
    {
        instance.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
        instance.gameObject.SetActive(true);
    }

    protected virtual void ProcessOnRelease(TPrefab instance)
    {
        instance.gameObject.SetActive(false);
    }

    private TPrefab CreateObject()
    {
        return Instantiate(_prefab);
    }

    private void ProcessOnDestroy(TPrefab instance)
    {
        if (instance != null)
            Destroy(instance.gameObject);
    }
}
