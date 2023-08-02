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
            List<LimitedAmmo> ammo = GetNotFulledAmmo(inventory);


            float randomValue = Random.Range(0f, 1f);
            ///TODO: exclude not adquired ammo
            if (randomValue <= probs[0].Value)
                Instantiate(dropsMap[probs[0].Key], position, Quaternion.identity);

        }
        private List<KeyValuePair<string, float>> CreateProbs(DropProbs dropProbs, HandCannon handCannon, PlayerHealth health)
        {
            List<KeyValuePair<string, float>> probs = new List<KeyValuePair<string, float>>();

            if (handCannon.limitedAmmo.ContainsKey(0) && handCannon.limitedAmmo[0].hasAmmo)
                probs.Add(new KeyValuePair<string, float>("missile", dropProbs.missilePrb));
            if (handCannon.limitedAmmo.ContainsKey(1) && handCannon.limitedAmmo[1].hasAmmo)
                probs.Add(new KeyValuePair<string, float>("super", dropProbs.superPrb));
            if (handCannon.limitedAmmo.ContainsKey(2) && handCannon.limitedAmmo[2].hasAmmo)
                probs.Add(new KeyValuePair<string, float>("bomb", dropProbs.bombPrb));
            if (handCannon.limitedAmmo.ContainsKey(3) && handCannon.limitedAmmo[3].hasAmmo)
                probs.Add(new KeyValuePair<string, float>("sticky", dropProbs.stickyPrb));


            if (!health.isFullHealth)
                probs.Add(new KeyValuePair<string, float>("health", dropProbs.healthPrb));
            if (!health.isFullHealth)
                probs.Add(new KeyValuePair<string, float>("bigHealth", dropProbs.bigHealthPrb));
            if (!health.isFullHealth)
                probs.Add(new KeyValuePair<string, float>("bigHealth", dropProbs.refull));


            probs = probs.OrderBy(x => x.Value).ToList();

            return probs;
        }
        private List<LimitedAmmo> GetNotFulledAmmo(HandCannon playerI)
        {
            List<LimitedAmmo> ammoDrop = new List<LimitedAmmo>();
            foreach (var item in playerI.limitedAmmo)
            {
                if (!item.Value.isFullCapacity)
                    ammoDrop.Add(item.Value);
            }
            return ammoDrop;
        }
    }
}