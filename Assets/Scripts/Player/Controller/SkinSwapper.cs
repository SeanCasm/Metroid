using System.Collections;
using System.Collections.Generic;
using MetroidDX.Events;
using UnityEngine;
using UnityEngine.UI;
namespace MetroidDX.Player
{
    public class SkinSwapper : MonoBehaviour
    {
        [Tooltip("Menu player suit in background image")]
        [SerializeField] Image suit;
        [SerializeField] Suit power, gravity;
        // [SerializeField] Material screwAttack, defaultMaterial;
        private SpriteRenderer spriteRenderer;
        private bool gravityEquiped;
        private PlayerController pCont;
        public bool Gravity { get => gravityEquiped; }
        private List<Sprite> suitLeft = new List<Sprite>();
        private List<Sprite> suitRight = new List<Sprite>();
        private void OnEnable()
        {
            GameEvents.instance.onGravityPickUp += SetGravitySuit;
        }
        private void OnDisable()
        {
            GameEvents.instance.onGravityPickUp -= SetGravitySuit;
        }
        void Start()
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            pCont = GetComponent<PlayerController>();
            SetPowerSuit();
        }
        public void SetPowerSuit()
        {
            suit.sprite = power.portait;
            suitLeft = new List<Sprite>(power.suitLeft);
            suitRight = new List<Sprite>(power.suitRight);
            gravityEquiped = false;
        }
        public void SetScrewAttack(bool value)
        {
            // if (value) spriteRenderer.material = screwAttack;
            // else spriteRenderer.material = defaultMaterial;
        }
        public void SetGravitySuit()
        {
            suit.sprite = gravity.portait;
            suitLeft = new List<Sprite>(gravity.suitLeft);
            suitRight = new List<Sprite>(gravity.suitRight);
            gravityEquiped = true;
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
}