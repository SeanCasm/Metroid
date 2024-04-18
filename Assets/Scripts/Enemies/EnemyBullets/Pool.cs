using System.Collections;
using System.Collections.Generic;
using MetroidDX.Game.Weapon;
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
        [SerializeField] int poolSize;
        public Transform[] ShootPoint => shootPoint;
        public int actual { get; set; } = 0;
        public int PoolSize => poolSize;
        public List<GameObject> pool { get; private set; } = new();
        private System.Action OnShoot = delegate { };
        private void Awake()
        {
            if (shootPoint.Length == 0) { shootPoint = new Transform[1]; shootPoint[0] = transform; }
            bulletPrefab.LoadAssetAsync<GameObject>().Completed += OnLoadDone;
        }
        public bool anyBulletIntoPool => pool.Count > 0;
        public GameObject EnableNextPoolObject()
        {
            OnShoot?.Invoke();
            pool[actual].SetActive(true);
            pool[actual].transform.SetParent(null);
            actual++;
            if (actual == poolSize) actual = 0;
            return pool[actual];
        }

        void OnLoadDone(UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<GameObject> obj)
        {
            for (int i = 0; i < poolSize; i++)
            {
                foreach (Transform item in shootPoint)
                {
                    GameObject gObj = Instantiate(obj.Result, item.position, Quaternion.identity, item);
                    var weapon = gObj.GetComponent<WeaponBase<int>>();
                    weapon.Parent = item;
                    weapon.SetPooleable(true);
                    pool.Add(gObj);
                    gObj.SetActive(false);
                }
            }
        }
        private void OnDestroy()
        {
            pool.ForEach(item => { Destroy(item); });
        }
    }
}

