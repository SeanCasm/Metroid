using System.Collections;
using System.Collections.Generic;
using MetroidDX.Events;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
namespace MetroidDX.Player
{
    public class SkinSwapper : MonoBehaviour
    {
        [Tooltip("Menu player suit in background image")]
        [SerializeField] Image suit;
        [SerializeField] Suit power, gravity, healhty;
        [SerializeField] HealthPassive healthPassive;
        // [SerializeField] Material screwAttack, defaultMaterial;
        private SpriteRenderer spriteRenderer;
        private static CurrentSuit currentSuit = CurrentSuit.Normal;
        public static bool usingGravity { get => currentSuit == CurrentSuit.Gravity; }
        private PlayerController pCont;
        private List<Sprite> suitLeft = new List<Sprite>();
        private List<Sprite> suitRight = new List<Sprite>();
        private void OnEnable()
        {
            GameEvents.instance.onSuitPickUp += SetSuit;
        }
        private void OnDisable()
        {
            GameEvents.instance.onSuitPickUp -= SetSuit;
        }
        void Start()
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            pCont = GetComponent<PlayerController>();
            SetPowerSuit();
        }
        public void SetPowerSuit()
        {
            healthPassive.StartIncreaseHealth(false);
            suit.sprite = power.portait;
            suitLeft = new List<Sprite>(power.suitLeft);
            suitRight = new List<Sprite>(power.suitRight);
            currentSuit = CurrentSuit.Normal;
        }
        public void SetHealthySuit()
        {
            suit.sprite = healhty.portait;
            suitLeft = new List<Sprite>(healhty.suitLeft);
            suitRight = new List<Sprite>(healhty.suitRight);
            currentSuit = CurrentSuit.Healthy;
            healthPassive.StartIncreaseHealth(true);
        }
        public void SetScrewAttack(bool value)
        {
            // if (value) spriteRenderer.material = screwAttack;
            // else spriteRenderer.material = defaultMaterial;
        }
        public void SetSuit(string suitName)
        {
            if (suitName == "gravity")
                SetGravitySuit();
            else
                SetHealthySuit();
        }
        public void SetGravitySuit()
        {
            healthPassive.StartIncreaseHealth(false);
            suit.sprite = gravity.portait;
            suitLeft = new List<Sprite>(gravity.suitLeft);
            suitRight = new List<Sprite>(gravity.suitRight);
            currentSuit = CurrentSuit.Gravity;
        }
        void LateUpdate()
        {
            if (suitRight.Count > 0)
            {
                int index = int.Parse(spriteRenderer.sprite.name);
                spriteRenderer.sprite = pCont.leftLook ? suitLeft[index] : suitRight[index];
            }
        }

    }
    public enum CurrentSuit
    {

        Gravity, Normal, Healthy
    }
}