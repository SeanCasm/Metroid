using System.Collections.Generic;
using MetroidDX.Data;
using MetroidDX.Events;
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
        private void OnEnable()
        {
            GameEvents.instance.OnRoomChange += DestroyPoolOnRoomChange;
        }
        private void OnDisable()
        {
            GameEvents.instance.OnRoomChange -= DestroyPoolOnRoomChange;

        }
        private void Start()
        {
            if (shootPoint.Length == 0) { shootPoint = new Transform[1]; shootPoint[0] = transform; }
            bulletPrefab.LoadAssetAsync<GameObject>().Completed += OnLoadDone;
        }
        public Weapon EnableNextPoolObject()
        {
            PoolList[actual].gameObject.SetActive(true);
            actual++;
            if (actual == poolSize) actual = 0;
            return PoolList[actual];
        }
        public Weapon EnableNextPoolObjects(int amount, Vector2[] directions)
        {

            for (int i = 0; i < amount; i++)
            {
                EnableNextPoolObject(directions[i]);
            }
            return PoolList[actual];
        }
        public Weapon EnableNextPoolObject(Vector3 direction)
        {
            PoolList[actual].gameObject.SetActive(true);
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
                actual++;
                if (actual == poolSize * shootPoint.Length) actual = 0;
            }
        }
        public Weapon EnableShootpointNextPoolObjectByIndex(int shootpointIndex, Vector3 direction)
        {
            PoolList[actual].Parent = shootPoint[shootpointIndex];
            PoolList[actual].gameObject.SetActive(true);
            PoolList[actual].Direction = direction;
            actual++;
            if (actual == poolSize * shootPoint.Length) actual = 0;
            return PoolList[actual];
        }
        public void EnableShootpointsNextPoolObject(Vector3 direction)
        {
            for (int i = 0; i < shootPoint.Length; i++)
            {
                PoolList[actual].gameObject.SetActive(true);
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
                    GameObject gObj = Instantiate(obj.Result, item.position, Quaternion.identity, null);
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
            PoolList.ForEach(item =>
            {
                if (!item.gameObject.activeSelf) Destroy(item.gameObject);
            });
            PoolList = new();
        }
        private void DestroyPoolOnRoomChange(CurrentZone currentZone)
        {
            PoolList.ForEach(item =>
            {
                Destroy(item.gameObject);
            });
            PoolList = new();
        }
        private void OnDestroy()
        {
            DestroyPool();
        }
    }
}

