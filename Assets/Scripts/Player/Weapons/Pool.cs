using System.Collections.Generic;
using UnityEngine;

namespace MetroidDX.Player.Weapon
{
    public class Pool : MonoBehaviour
    {
        [Header("General configuration")]
        [Tooltip("A transform array where the prefab is shooted.")]
        [SerializeField] Transform shootPoint;
        [SerializeField] int bombPoolSize, beamPoolSize;
        private int actual = 0;
        private int actualBP = 0;
        public static System.Action OnPoolChanged, OnBombPoolChanged;
        private List<GameObject> pool = new();
        private List<GameObject> bombPool = new();
        public void EnableChargedBeam(GameObject chargedBeamPrefab)
        {
            var beam = Instantiate(chargedBeamPrefab, shootPoint.position, Quaternion.identity, null);
            beam.GetComponent<IPooleable>().Parent = shootPoint;
            beam.SetActive(true);
        }
        public void InitializeBeamPool(GameObject beamPrefab)
        {
            ClearBeams();
            for (int i = 0; i < beamPoolSize; i++)
            {
                var gObj = Instantiate(beamPrefab, shootPoint.position, Quaternion.identity, null);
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
                var gObj = Instantiate(prefab, shootPoint.position, Quaternion.identity, null);
                gObj.GetComponent<IPooleable>().Parent = shootPoint;
                bombPool.Add(gObj);
                gObj.SetActive(false);
            }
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
            actualBP++;
        }
        public void EnableNextPoolObject()
        {
            if (shootPoint.childCount == 0)
                return;
            if (actual == beamPoolSize) actual = 0;
            pool[actual].SetActive(true);
            actual++;
        }
    }
}