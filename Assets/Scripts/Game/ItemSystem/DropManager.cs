using System.Collections;
using System.Linq;
using System.Collections.Generic;
using MetroidDX.Enemies;
using MetroidDX.Player;
using UnityEngine;
using MetroidDX.Scriptables;
namespace MetroidDX.Game
{
    public class DropManager : MonoBehaviour
    {
        public static DropManager instance;
        [SerializeField] List<Drop> drops;
        private Dictionary<string, GameObject> dropsMap = new();
        private PlayerHealth health;
        private HandCannon handCannon;
        public List<Drop> DropsAvailables => drops;
        private void Awake()
        {
            instance = this;
            dropsMap = drops.ToDictionary(key => key.codeItemName.ToLower(), val => val.item);
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            health = player.GetComponentInParent<PlayerHealth>();
            handCannon = player.GetComponentInParent<HandCannon>();
        }
        public void TryToDrop(Vector2 position, DropProbs dropProbs)
        {
            List<KeyValuePair<string, float>> probs = CreateProbs(dropProbs);
            if (probs.Count == 0)
                return;
            StartCoroutine(Drop(position, probs));
        }
        private IEnumerator Drop(Vector2 position, List<KeyValuePair<string, float>> probs)
        {
            yield return new WaitForSeconds(.1f);
            float probTotal = 0;
            probs.ForEach(p => probTotal += p.Value);

            float randomValue = Random.Range(0f, probTotal);

            probTotal = 0;
            for (int i = 0; i < probs.Count; i++)
            {
                probTotal += probs[i].Value;
                if (randomValue <= probTotal)
                {
                    Instantiate(dropsMap[probs[i].Key], position, Quaternion.identity);
                    break;
                }
            }
        }
        private List<KeyValuePair<string, float>> CreateProbs(DropProbs dropProbs)
        {
            List<KeyValuePair<string, float>> probs = new();
            var ammo = handCannon.LimitedAmmo;

            bool missilesAvailable = handCannon.AmmunitionExists("missile") && !handCannon.IsAmmunitionFullCapacity("missile");
            bool supersAvailable = handCannon.AmmunitionExists("super_missile") && !handCannon.IsAmmunitionFullCapacity("super_missile");
            bool powerBombAvailables = handCannon.AmmunitionExists("power_bomb") && !handCannon.IsAmmunitionFullCapacity("power_bomb");
            bool stickyAvailable = handCannon.AmmunitionExists("sticky_bomb") && !handCannon.IsAmmunitionFullCapacity("sticky_bomb");

            if (missilesAvailable && dropProbs.missilePrb > 0)
                probs.Add(new KeyValuePair<string, float>("missile", dropProbs.missilePrb));
            if (supersAvailable && dropProbs.superPrb > 0)
                probs.Add(new KeyValuePair<string, float>("super_missile", dropProbs.superPrb));
            if (powerBombAvailables && dropProbs.bombPrb > 0)
                probs.Add(new KeyValuePair<string, float>("power_bomb", dropProbs.bombPrb));
            if (stickyAvailable && dropProbs.stickyPrb > 0)
                probs.Add(new KeyValuePair<string, float>("sticky_bomb", dropProbs.stickyPrb));


            if (!health.stats.HasMaxHealth())
            {
                probs.Add(new KeyValuePair<string, float>("health", dropProbs.healthPrb));
                probs.Add(new KeyValuePair<string, float>("big_health", dropProbs.bigHealthPrb));
                probs.Add(new KeyValuePair<string, float>("bigger_health", dropProbs.refull));
            }


            probs = probs.OrderBy(x => x.Value).ToList();

            return probs;
        }
    }
}