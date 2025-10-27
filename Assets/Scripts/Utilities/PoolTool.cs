using UnityEngine;
using UnityEngine.Pool;

[DefaultExecutionOrder(order:-100)]
public class PoolTool : MonoBehaviour
{
    public GameObject objectPrefab;
    private ObjectPool<GameObject> pool;

    private void Awake()
    {
        //初始化對象
        pool = new ObjectPool<GameObject>(
            createFunc: () => Instantiate(objectPrefab, transform),
            actionOnGet: (obj) => obj.SetActive(value: true),
            actionOnRelease: (obj) => obj.SetActive(value: false),
            actionOnDestroy: (obj) => Destroy(obj),
            collectionCheck: false,
            defaultCapacity: 10,
            maxSize: 20
        );
        PreFillPool(7);
    }

    private void PreFillPool(int Count)
    {
        var PreFillArray = new GameObject[Count];
        for (int i = 0; i < Count; i++)
        {
            PreFillArray[i] = pool.Get();
        }

        foreach (var item in PreFillArray)
        {
            pool.Release(item);
        }
    }

    public GameObject GetObjectFromPool()
    {
        return pool.Get();
    }

    public void ReturnObjectToPool(GameObject obj)
    {
        pool.Release(obj);
    }
}
