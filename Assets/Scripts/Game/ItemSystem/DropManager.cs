using System.Collections;
using System.Linq;
using System.Collections.Generic;
using MetroidDX.Enemies;
using MetroidDX.Player.Health;
using MetroidDX.Player;
using UnityEngine;
namespace MetroidDX.Game
{
    public class DropManager : MonoBehaviour
    {
        public static DropManager instance;
        [SerializeField] List<Drop> drops;
        public GameObject reloadAll;
        private Dictionary<string, GameObject> dropsMap = new();
        private PlayerHealth health;
        private HandCannon handCannon;
        private void Awake()
        {
            instance = this;
            dropsMap = drops.ToDictionary(key => key.itemName.ToLower(), val => val.item);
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
            var ammo = handCannon.limitedAmmo;

            if (ammo.ContainsKey(0) && !ammo[0].isFullCapacity && dropProbs.missilePrb > 0)
                probs.Add(new KeyValuePair<string, float>("missile", dropProbs.missilePrb));
            if (ammo.ContainsKey(1) && !ammo[1].isFullCapacity && dropProbs.superPrb > 0)
                probs.Add(new KeyValuePair<string, float>("super", dropProbs.superPrb));
            if (ammo.ContainsKey(2) && !ammo[2].isFullCapacity && dropProbs.bombPrb > 0)
                probs.Add(new KeyValuePair<string, float>("bomb", dropProbs.bombPrb));
            if (ammo.ContainsKey(3) && !ammo[3].isFullCapacity && dropProbs.stickyPrb > 0)
                probs.Add(new KeyValuePair<string, float>("sticky", dropProbs.stickyPrb));


            if (!health.isFullHealth)
            {
                probs.Add(new KeyValuePair<string, float>("health", dropProbs.healthPrb));
                probs.Add(new KeyValuePair<string, float>("bighealth", dropProbs.bigHealthPrb));
                probs.Add(new KeyValuePair<string, float>("refull", dropProbs.refull));
            }


            probs = probs.OrderBy(x => x.Value).ToList();

            return probs;
        }
    }
}