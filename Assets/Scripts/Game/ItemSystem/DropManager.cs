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
        private Dictionary<string, GameObject> dropsMap = new Dictionary<string, GameObject>();
        private void Awake()
        {
            instance = this;
            dropsMap = drops.ToDictionary(key => key.itemName.ToLower(), val => val.item);
        }
        public void TryToDrop(Vector2 position, DropProbs dropProbs)
        {

            GameObject player = GameObject.FindGameObjectWithTag("Player");
            PlayerHealth health = player.GetComponentInParent<PlayerHealth>();
            HandCannon inventory = player.GetComponentInParent<HandCannon>();
            List<KeyValuePair<string, float>> probs = CreateProbs(dropProbs, inventory, health);
            if (probs.Count == 0)
                return;

            float randomValue = Random.Range(0f, 1f);
            if (randomValue <= probs[0].Value)
                Instantiate(dropsMap[probs[0].Key], position, Quaternion.identity);
            else
            {
                for (int i = 1; i < probs.Count; i++)
                {
                    if (randomValue > probs[i - 1].Value && randomValue <= probs[i].Value)
                    {
                        Instantiate(dropsMap[probs[i].Key], position, Quaternion.identity);
                    }
                }
            }
        }
        private List<KeyValuePair<string, float>> CreateProbs(DropProbs dropProbs, HandCannon handCannon, PlayerHealth health)
        {
            List<KeyValuePair<string, float>> probs = new List<KeyValuePair<string, float>>();

            if (handCannon.limitedAmmo.ContainsKey(0) && !handCannon.limitedAmmo[0].isFullCapacity && dropProbs.missilePrb > 0)
                probs.Add(new KeyValuePair<string, float>("missile", dropProbs.missilePrb));
            if (handCannon.limitedAmmo.ContainsKey(1) && !handCannon.limitedAmmo[1].isFullCapacity && dropProbs.superPrb > 0)
                probs.Add(new KeyValuePair<string, float>("super", dropProbs.superPrb));
            if (handCannon.limitedAmmo.ContainsKey(2) && !handCannon.limitedAmmo[2].isFullCapacity && dropProbs.bombPrb > 0)
                probs.Add(new KeyValuePair<string, float>("bomb", dropProbs.bombPrb));
            if (handCannon.limitedAmmo.ContainsKey(3) && !handCannon.limitedAmmo[3].isFullCapacity && dropProbs.stickyPrb > 0)
                probs.Add(new KeyValuePair<string, float>("sticky", dropProbs.stickyPrb));


            if (!health.isFullHealth)
                probs.Add(new KeyValuePair<string, float>("health", dropProbs.healthPrb));
            if (!health.isFullHealth)
                probs.Add(new KeyValuePair<string, float>("bighealth", dropProbs.bigHealthPrb));
            if (!health.isFullHealth)
                probs.Add(new KeyValuePair<string, float>("refull", dropProbs.refull));


            probs = probs.OrderBy(x => x.Value).ToList();

            return probs;
        }
    }
}