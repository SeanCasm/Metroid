using System.Collections.Generic;
using UnityEngine;

namespace MetroidDX.Player.Weapon
{
    public class Pool : MonoBehaviour
    {
        [Header("General configuration")]
        [Tooltip("A transform array where the prefab is shooted.")]
        [SerializeField] Transform shootPoint;
        [SerializeField] int bombPoolSize, beamPoolSize, chargePoolSize;
        private int actual = 0;
        private int actualCP = 0;
        private int actualBP = 0;
        public static System.Action OnPoolChanged, OnBombPoolChanged;
        private List<GameObject> pool = new();
        private List<GameObject> bombPool = new();
        private List<GameObject> chargedPool = new();
        public void UpdateAquaPiercerEffect(bool removeEffect)
        {
            pool.ForEach(p => p.GetComponent<Projectil>().SlowUnderwater = removeEffect);
            chargedPool.ForEach(p => p.GetComponent<Projectil>().SlowUnderwater = removeEffect);
        }
        public void InitializeBeamPool(GameObject beamPrefab)
        {
            ClearBeams();
            for (int i = 0; i < beamPoolSize; i++)
            {
                var gObj = Instantiate(beamPrefab, shootPoint.position, Quaternion.identity, shootPoint);
                gObj.GetComponent<IPooleable>().Parent = shootPoint;

                pool.Add(gObj);
                gObj.SetActive(false);
            }
        }
        public void InitializeBombPool(GameObject prefab)
        {
            ClearBombs();
            for (int i = 0; i < bombPoolSize; i++)
            {
                var gObj = Instantiate(prefab, shootPoint.position, Quaternion.identity, shootPoint);
                gObj.GetComponent<IPooleable>().Parent = shootPoint;
                bombPool.Add(gObj);
                gObj.SetActive(false);
            }
        }
        public void InitializeChargedBeamPool(GameObject beamPrefab)
        {
            ClearChargeBeams();
            for (int i = 0; i < chargePoolSize; i++)
            {
                var gObj = Instantiate(beamPrefab, shootPoint.position, Quaternion.identity, shootPoint);
                gObj.GetComponent<IPooleable>().Parent = shootPoint;
                chargedPool.Add(gObj);
                gObj.SetActive(false);
            }
        }
        public void ClearChargeBeams()
        {
            OnPoolChanged?.Invoke();
            chargedPool.ForEach(item =>
            {
                if (!item.activeSelf) Destroy(item);
            });
            chargedPool.Clear();
        }
        public void ClearBombs()
        {
            OnBombPoolChanged?.Invoke();
            bombPool.ForEach(item =>
            {
                if (!item.activeSelf) Destroy(item);
            });
            bombPool.Clear();
        }
        public void ClearBeams()
        {
            OnPoolChanged?.Invoke();
            pool.ForEach(item =>
            {
                if (!item.activeSelf) Destroy(item);
            });
            pool.Clear();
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
            if (actualCP == chargePoolSize) actualCP = 0;
            chargedPool[actualCP].SetActive(true);
            chargedPool[actualCP].transform.SetParent(null);
            actualCP++;
        }
        public void ActiveNextPoolObject()
        {
            if (shootPoint.childCount == 0)
                return;
            if (actual == beamPoolSize) actual = 0;
            pool[actual].SetActive(true);
            pool[actual].transform.SetParent(null);
            actual++;
        }
    }
}