using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
namespace MetroidDX.Player
{
    public class SkinSwapper : MonoBehaviour
    {
        [Tooltip("Player suit background image on item menu")]
        [SerializeField] Image suit;
        [SerializeField] Suit power, gravity, alpha, varia;
        [SerializeField] AlphaSuit alphaSuit;
        private SpriteRenderer spriteRenderer;
        private PlayerController pCont;
        private List<Sprite> suitLeft = new List<Sprite>();
        private List<Sprite> suitRight = new List<Sprite>();
        private List<Suit> suitsSelected = new();
        private Suit currentSuit;
        public event Action<bool> OnVariaSelected;
        public event Action<bool, Collider2D> OnGravitySelected;
        public bool isUsingVaria => UsingSomeSuit("Varia");
        public bool isUsingGravity => UsingSomeSuit("Gravity");
        public bool isUsingAlpha => UsingSomeSuit("Alpha");
        void Start()
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            pCont = GetComponent<PlayerController>();
            suitsSelected.Add(power);
            suitsSelected.Add(gravity);
            suitsSelected.Add(alpha);
            suitsSelected.Add(varia);
            suitsSelected = suitsSelected.OrderBy(x => x.priority).ToList();
            SetPowerSuit();

        }
        private bool UsingSomeSuit(string suitName)
        {
            return suitsSelected.Find(x => x.suitName == suitName && x.equipped) != null;
        }
        public void SetPowerSuit()
        {
            SetCurrentSuit(power);
        }
        public void SetAlphaSuit(bool equip)
        {
            alpha.equipped = equip;
            alphaSuit.isActive = equip;
            SetCurrentSuit(alpha);
        }
        public void SetVariaSuit(bool equip)
        {
            varia.equipped = equip;
            OnVariaSelected?.Invoke(equip);
            SetCurrentSuit(varia);
        }
        public void SetGravitySuit(bool equip)
        {
            gravity.equipped = equip;
            OnGravitySelected?.Invoke(equip, pCont.capsule);
            SetCurrentSuit(gravity);
        }
        private void SetCurrentSuit(Suit newSuit)
        {
            if (this.currentSuit == null)
            {
                SelectSkin();
            }
            else
            if (this.currentSuit.priority > newSuit.priority)
            {
                SelectSkin();
            }
            else if (!newSuit.equipped)
            {
                newSuit = suitsSelected.First(x => x.priority > newSuit.priority && x.equipped);
                SelectSkin();
            }
            void SelectSkin()
            {
                this.currentSuit = newSuit;
                suit.sprite = newSuit.portait;
                suitLeft = new List<Sprite>(newSuit.suitLeft);
                suitRight = new List<Sprite>(newSuit.suitRight);
            }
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