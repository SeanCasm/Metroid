using System.Collections;
using System.Collections.Generic;
using MetroidDX.Player;
using MetroidDX.Scriptables;
using UnityEngine;

namespace MetroidDX.Game
{
    public class BossBattleDrop : MonoBehaviour
    {
        public static BossBattleDrop current;
        [SerializeField] Vector3 dropBoundsSize;
        private PlayerHealth health;
        private HandCannon handCannon;
        private List<Drop> ammoDrops = new();
        private List<Drop> healthDrops = new();
        private void Awake()
        {
            current = this;
            SetPlayerReferences();
            FilterDrops();
        }
        public void DropABunch(Transform bossTransform)
        {
            Bounds bounds = CreateDropBounds(bossTransform);
            DropItems(bounds);
        }
        Bounds CreateDropBounds(Transform bossTransform) => new(bossTransform.position, dropBoundsSize);
        void DropItems(Bounds bounds)
        {
            if (!health.IsFullHealth)
                DropHealth(bounds);
            DropAmmo(bounds);
        }
        void DropHealth(Bounds bounds)
        {
            for (int i = 0; i < healthDrops.Count; i++)
            {
                int amountToDrop = Random.Range(4, 8);
                for (int j = 0; j < amountToDrop; j++)
                    InstantiateItem(healthDrops[i], bounds);
            }
        }
        void InstantiateItem(Drop drop, Bounds bounds)
        {
            Vector3 position = bounds.GetRandomPoint();
            Instantiate(drop.item, position, Quaternion.identity, null);
        }
        void DropAmmo(Bounds bounds)
        {
            for (int i = 0; i < ammoDrops.Count; i++)
            {
                Drop ammoDrop = ammoDrops[i];
                if (!handCannon.AmmunitionExists(ammoDrop.codeItemName))
                    continue;

                if (handCannon.IsAmmunitionFullCapacity(ammoDrop.codeItemName))
                    continue;

                int amountToDrop = Random.Range(3, 7);
                for (int j = 0; j < amountToDrop; j++)
                    InstantiateItem(ammoDrops[i], bounds);
            }
        }
        void SetPlayerReferences()
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");

            health = player.GetComponentInParent<PlayerHealth>();
            handCannon = player.GetComponentInParent<HandCannon>();
        }
        void FilterDrops()
        {
            var dropsFromManager = DropManager.instance.DropsAvailables;
            ammoDrops = dropsFromManager.FindAll(item => item.isAmmo);
            healthDrops = dropsFromManager.FindAll(item => !item.isAmmo && item.codeItemName != "bigger_health");
        }
    }
}