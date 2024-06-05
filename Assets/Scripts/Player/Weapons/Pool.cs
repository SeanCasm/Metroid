using System.Collections.Generic;
using UnityEngine;

namespace MetroidDX.Player.Weapon
{
    public class Pool : MonoBehaviour
    {
        [Header("General configuration")]
        [Tooltip("A transform array where the prefab is shooted.")]
        [SerializeField] Transform shootPoint;
        [SerializeField] int bombPoolSize;
        private int actual = 0;
        private int actualCP = 0;
        private int actualBP = 0;
        private int poolSize = 12;
        public static System.Action OnPoolChanged;
        private List<GameObject> pool = new();
        private List<GameObject> bombPool = new();
        private List<GameObject> chargedPool = new();
        public bool IsBombPoolInitialized { get; private set; }
        public void InitializeBeamPool(GameObject beamPrefab)
        {
            OnPoolChanged?.Invoke();
            pool.ForEach(item =>
            {
                if (!item.activeSelf) Destroy(item);
            });
            pool.Clear();
            for (int i = 0; i < poolSize; i++)
            {
                var gObj = Instantiate(beamPrefab, shootPoint.position, Quaternion.identity, shootPoint);
                gObj.GetComponent<IPooleable>().Parent = shootPoint;

                pool.Add(gObj);
                gObj.SetActive(false);
            }
        }
        public void InitializeBombPool(GameObject prefab)
        {
            for (int i = 0; i < bombPoolSize; i++)
            {
                var gObj = Instantiate(prefab, shootPoint.position, Quaternion.identity, shootPoint);
                gObj.GetComponent<IPooleable>().Parent = shootPoint;
                bombPool.Add(gObj);
                gObj.SetActive(false);
            }
            IsBombPoolInitialized = true;
        }
        public void SetChargedBeamToPool(GameObject beamPrefab)
        {
            OnPoolChanged?.Invoke();
            chargedPool.ForEach(item =>
            {
                if (!item.activeSelf) Destroy(item);
            });
            chargedPool.Clear();
            for (int i = 0; i < poolSize; i++)
            {
                var gObj = Instantiate(beamPrefab, shootPoint.position, Quaternion.identity, shootPoint);
                gObj.GetComponent<IPooleable>().Parent = shootPoint;
                chargedPool.Add(gObj);
                gObj.SetActive(false);
            }
        }
        public void EnableNextBombPoolObject()
        {
            if (shootPoint.childCount == 0)
                return;

            if (actualBP == bombPoolSize) actualBP = 0;
            bombPool[actualBP].SetActive(true);
            bombPool[actualBP].transform.SetParent(null);
            actualBP++;
        }
        public void ActiveNextChargedPoolObject()
        {
            if (shootPoint.childCount == 0)
                return;
            if (actualCP == poolSize) actualCP = 0;
            chargedPool[actualCP].SetActive(true);
            chargedPool[actualCP].transform.SetParent(null);
            actualCP++;
        }
        public void ActiveNextPoolObject()
        {
            if (shootPoint.childCount == 0)
                return;
            if (actual == poolSize) actual = 0;
            pool[actual].SetActive(true);
            pool[actual].transform.SetParent(null);
            actual++;
        }
    }
}