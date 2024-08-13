using System.Collections;
using MetroidDX.Events;
using MetroidDX.GameInput;
using UnityEngine;
using UnityEngine.UI;
namespace MetroidDX.Game.UI
{
    public class OverHeatBar : MonoBehaviour
    {
        [SerializeField] HandCannonInput handCannonInput;
        private Image heatBar;
        public bool IsOverheated { get; private set; }
        bool recentlyShooting;
        float decreaseFactor = 1;
        void Awake()
        {
            heatBar = GetComponent<Image>();
        }
        private void OnEnable()
        {
            GameEvents.instance.OverheatIndicatorUpdate += AddHeatPoints;
        }
        private void OnDisable()
        {
            GameEvents.instance.OverheatIndicatorUpdate -= AddHeatPoints;
        }
        IEnumerator DecreaseHeat()
        {
            yield return new WaitForSeconds(.5f);
            float decreaseRate = 0.25f / decreaseFactor;
            while (heatBar.fillAmount > 0)
            {
                heatBar.fillAmount -= decreaseRate * Time.deltaTime;

                if (heatBar.fillAmount <= 0.01f)
                {
                    heatBar.fillAmount = 0;
                    break;
                }
                yield return null;
                if (recentlyShooting)
                {
                    yield return new WaitForSeconds(.5f);
                    recentlyShooting = false;
                }
            }
            decreaseFactor = 1;
            if (IsOverheated)
                handCannonInput.SetFire(true);
            IsOverheated = false;
        }

        public void AddHeatPoints(float heatPointsAmount)
        {
            if (IsOverheated)
            {
                decreaseFactor = .75f;
                return;
            }
            recentlyShooting = true;
            if (heatBar.fillAmount == 0)
                StartCoroutine(DecreaseHeat());

            heatBar.fillAmount += heatPointsAmount;

            if (heatBar.fillAmount >= 1 && !IsOverheated)
            {
                handCannonInput.SetFire(false);
                IsOverheated = true;
            }
        }
    }
}