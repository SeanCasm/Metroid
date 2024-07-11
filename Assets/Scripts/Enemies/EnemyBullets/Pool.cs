using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace MetroidDX.Enemies
{
    public class Pool : MonoBehaviour
    {
        [Header("General configuration")]
        [SerializeField] AssetReference bulletPrefab;
        [Tooltip("A transform array where the prefab is shooted, can be one or greater.")]
        [SerializeField] Transform[] shootPoint;
        [Tooltip("How many objects will be pooled into the shootpoints")]
        [SerializeField] int poolSize;
        private int actual = 0;
        public Transform[] ShootPoint => shootPoint;
        public List<Weapon> PoolList { get; private set; } = new();
        public bool HasAnyBulletIntoPool => PoolList.Count > 0;
        private void Start()
        {
            if (shootPoint.Length == 0) { shootPoint = new Transform[1]; shootPoint[0] = transform; }
            bulletPrefab.LoadAssetAsync<GameObject>().Completed += OnLoadDone;
        }
        public void ConfigurePool(Vector2 newPosition, GameObject beam)
        {
            shootPoint[0].position = newPosition;
            actual = 0;
            if (HasAnyBulletIntoPool)
                DestroyPool();

            for (int i = 0; i < poolSize; i++)
            {
                GameObject gObj = Instantiate(beam, shootPoint[0].position, Quaternion.identity, shootPoint[0]);
                var weapon = gObj.GetComponent<Weapon>();
                weapon.Parent = shootPoint[0];
                weapon.SetPooleable(true);
                PoolList.Add(weapon);
                gObj.SetActive(false);
            }
        }
        public Weapon EnableNextPoolObject()
        {
            PoolList[actual].gameObject.SetActive(true);
            PoolList[actual].transform.SetParent(null);
            actual++;
            if (actual == poolSize) actual = 0;
            return PoolList[actual];
        }
        public Weapon EnableNextPoolObject(Vector3 direction)
        {
            PoolList[actual].gameObject.SetActive(true);
            PoolList[actual].transform.SetParent(null);
            PoolList[actual].SetRotationAndApplyDirection(direction);
            actual++;
            if (actual == poolSize) actual = 0;
            return PoolList[actual];
        }
        public void EnableShootpointsNextPoolObject()
        {
            for (int i = 0; i < shootPoint.Length; i++)
            {
                PoolList[actual].gameObject.SetActive(true);
                PoolList[actual].transform.SetParent(null);
                actual++;
                if (actual == poolSize * shootPoint.Length) actual = 0;
            }
        }
        public void EnableShootpointsNextPoolObject(Vector3 direction)
        {
            for (int i = 0; i < shootPoint.Length; i++)
            {
                PoolList[actual].gameObject.SetActive(true);
                PoolList[actual].transform.SetParent(null);
                PoolList[actual].SetRotationAndApplyDirection(direction);
                actual++;
                if (actual == poolSize * shootPoint.Length) actual = 0;
            }
        }
        void OnLoadDone(UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<GameObject> obj)
        {
            for (int i = 0; i < poolSize; i++)
            {
                foreach (Transform item in shootPoint)
                {
                    GameObject gObj = Instantiate(obj.Result, item.position, Quaternion.identity, item);
                    var weapon = gObj.GetComponent<Weapon>();
                    weapon.Parent = item;
                    weapon.SetPooleable(true);
                    PoolList.Add(weapon);
                    gObj.SetActive(false);
                }
            }
        }
        private void DestroyPool()
        {
            PoolList.ForEach(item => { Destroy(item); });
            PoolList = new();
        }
        private void OnDestroy()
        {
            DestroyPool();
        }
    }
}

