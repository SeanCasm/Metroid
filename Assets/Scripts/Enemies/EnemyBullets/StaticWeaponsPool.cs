using System.Collections.Generic;
using MetroidDX.Data;
using MetroidDX.Events;
using MetroidDX.Game.Weapon;
using UnityEngine;
using UnityEngine.AddressableAssets;


namespace MetroidDX.Enemies
{
    public class StaticWeaponsPool : MonoBehaviour
    {
        [Header("General configuration")]
        [SerializeField] AssetReference bulletPrefab;
        [Tooltip("The transform where the prefab is instantiated.")]
        [SerializeField] Transform shootPoint;
        [Tooltip("How many objects will be pooled into the shootpoints")]
        [SerializeField] int poolSize;
        public List<StaticWeapon> PoolList { get; private set; } = new();
        private int actual = 0;
        public bool HasAnyBulletIntoPool => PoolList.Count > 0;
        private void Start()
        {
            bulletPrefab.LoadAssetAsync<GameObject>().Completed += OnLoadDone;
        }
        private void OnEnable()
        {
            GameEvents.instance.OnRoomChange += DestroyPoolOnRoomChange;
        }
        private void OnDisable()
        {
            GameEvents.instance.OnRoomChange -= DestroyPoolOnRoomChange;

        }
        void OnLoadDone(UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<GameObject> obj)
        {
            for (int i = 0; i < poolSize; i++)
            {
                GameObject gObj = Instantiate(obj.Result, shootPoint.position, Quaternion.identity, shootPoint);
                var weapon = gObj.GetComponent<StaticWeapon>();
                weapon.Parent = shootPoint;
                weapon.SetPooleable(true);
                PoolList.Add(weapon);
                gObj.SetActive(false);
            }
        }
        public GameObject EnableNextPoolObject()
        {
            PoolList[actual].gameObject.SetActive(true);
            PoolList[actual].transform.SetParent(null);
            actual++;
            if (actual == poolSize) actual = 0;
            return PoolList[actual].gameObject;
        }
        private void DestroyPool()
        {
            PoolList.ForEach(item =>
           {
               if (!item.gameObject.activeSelf) Destroy(item.gameObject);
           });
        }
        private void DestroyPoolOnRoomChange(CurrentZone currentZone)
        {
            PoolList.ForEach(item =>
            {
                Destroy(item.gameObject);
            });
        }
        private void OnDestroy()
        {
            DestroyPool();
        }
    }
}