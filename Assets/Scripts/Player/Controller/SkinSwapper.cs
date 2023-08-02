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
        [SerializeField] Suit power, gravity, alpha, varia;
        [SerializeField] HealthPassive healthPassive;
        private SpriteRenderer spriteRenderer;
        private PlayerController pCont;
        private List<Sprite> suitLeft = new List<Sprite>();
        private List<Sprite> suitRight = new List<Sprite>();
        private Dictionary<int, CurrentSuit> suitsSelected = new Dictionary<int, CurrentSuit>();
        public bool isUsingGravity => suitsSelected.ContainsKey(2);
        void Start()
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            pCont = GetComponent<PlayerController>();
            SetPowerSuit();
            suitsSelected.Add(0, CurrentSuit.Power);
        }
        public void SetPowerSuit()
        {
            suitLeft = new List<Sprite>(power.suitLeft);
            suitRight = new List<Sprite>(power.suitRight);
            suit.sprite = power.portait;
        }
        public void SetAlphaSuit(bool equip)
        {
            suit.sprite = alpha.portait;
            suitLeft = new List<Sprite>(alpha.suitLeft);
            suitRight = new List<Sprite>(alpha.suitRight);
            healthPassive.StartIncreaseHealth(equip);
            if (equip && suitsSelected.ContainsKey(3))
                suitsSelected.Add(3, CurrentSuit.Alpha);
            else if (!equip && suitsSelected.ContainsKey(3))
                suitsSelected.Remove(3);
        }
        public void SetVariaSuit(bool equip)
        {
            suit.sprite = varia.portait;
            suitLeft = new List<Sprite>(varia.suitLeft);
            suitRight = new List<Sprite>(varia.suitRight);
            if (equip && suitsSelected.ContainsKey(1))
                suitsSelected.Add(1, CurrentSuit.Varia);
            else if (!equip && suitsSelected.ContainsKey(1))
                suitsSelected.Remove(1);
        }
        public void SetScrewAttack(bool value)
        {
            // if (value) spriteRenderer.material = screwAttack;
            // else spriteRenderer.material = defaultMaterial;
        }
        public void SetGravitySuit(bool equip)
        {
            suit.sprite = gravity.portait;
            suitLeft = new List<Sprite>(gravity.suitLeft);
            suitRight = new List<Sprite>(gravity.suitRight);
            if (equip && suitsSelected.ContainsKey(2))
                suitsSelected.Add(2, CurrentSuit.Gravity);
            else if (!equip && suitsSelected.ContainsKey(2))
                suitsSelected.Remove(2);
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
        Power = 1,
        Varia = 2,
        Gravity = 4,
        Alpha = 8
    }
}