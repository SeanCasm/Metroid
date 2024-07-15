using System;
using System.Collections.Generic;
using System.Linq;
using MetroidDX.Events;
using MetroidDX.Scriptables;
using UnityEngine;
using UnityEngine.UI;
namespace MetroidDX.Player
{
    public class SkinSwapper : MonoBehaviour
    {
        [Tooltip("Player suit background image on item menu")]
        [SerializeField] Image suit;
        [SerializeField] Suit power, gravity, alpha, varia;
        private SpriteRenderer spriteRenderer;
        private PlayerController pCont;
        private List<Sprite> suitLeft = new();
        private List<Sprite> suitRight = new();
        private List<Suit> suitsSelected = new();
        public Suit CurrentSuit { get; private set; }
        ISlowable[] slowableComponents;
        public bool IsUsingVaria => UsingSomeSuit("Varia");
        public bool IsUsingGravity => UsingSomeSuit("Gravity");
        public bool IsUsingAlpha => UsingSomeSuit("Alpha");
        void Start()
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            pCont = GetComponent<PlayerController>();
            slowableComponents = GetComponents<ISlowable>();
            suitsSelected.Add(power);
            suitsSelected.Add(gravity);
            suitsSelected.Add(alpha);
            suitsSelected.Add(varia);
            suitsSelected = suitsSelected.OrderBy(x => x.priority).ToList();
            SetDefaultSuit();
        }
        private bool UsingSomeSuit(string suitName) =>
         suitsSelected.Find(x => x.suitName == suitName && x.equipped);
        public void SetHyperSuit(bool equip)
        {
            alpha.equipped = equip;
            if (equip)
                EquipSuit(alpha);
            else
                RemoveAndReplaceSuit(alpha);
        }
        public float CurrentDefense => CurrentSuit.defense;
        public float CurrentReserveFillingRate => CurrentSuit.reserveFillRate;
        public float CurrentInvulnerableTime => CurrentSuit.invulnerableTime;
        public void SetVariaSuit(bool equip)
        {
            varia.equipped = equip;
            PlayerEvents.current.VariaSelected(equip);
            if (equip)
            {
                EquipSuit(varia);
            }
            else
                RemoveAndReplaceSuit(varia);
        }
        public void SetGravitySuit(bool equip)
        {
            gravity.equipped = equip;
            PlayerEvents.current.GravitySelected(equip, slowableComponents);
            if (equip)
                EquipSuit(gravity);
            else
                RemoveAndReplaceSuit(gravity);
        }
        void SetDefaultSuit()
        {
            power.equipped = true;
            CurrentSuit = power;
            suit.sprite = CurrentSuit.portait;
            suitLeft = new(power.suitLeft);
            suitRight = new(power.suitRight);
        }
        private void RemoveAndReplaceSuit(Suit suit)
        {
            if (suit.priority < CurrentSuit.priority)
            {
                suit.equipped = false;
                return;
            }

            Suit newSuit = suitsSelected
                            .FindAll(suit => suit.priority != CurrentSuit.priority && suit.equipped)
                            .Max();
            CurrentSuit.equipped = false;
            SetSuit(newSuit);
        }
        private void EquipSuit(Suit newSuit)
        {
            if (newSuit.priority > CurrentSuit.priority)
                SetSuit(newSuit);
        }
        void SetSuit(Suit newSuit)
        {
            CurrentSuit = newSuit;
            suit.sprite = newSuit.portait;
            suitLeft = new(newSuit.suitLeft);
            suitRight = new(newSuit.suitRight);
        }
        void LateUpdate()
        {
            if (suitRight.Count > 0)
            {
                int index = int.Parse(spriteRenderer.sprite.name);
                spriteRenderer.sprite = pCont.LeftLook ? suitLeft[index] : suitRight[index];
            }
        }
        private void OnDestroy()
        {
            power.equipped = true;
            varia.equipped = false;
            gravity.equipped = false;
            alpha.equipped = false;
        }
    }
}