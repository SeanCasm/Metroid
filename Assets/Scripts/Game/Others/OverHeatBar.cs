using System;
using System.Collections;
using System.Collections.Generic;
using MetroidDX.GameInput;
using UnityEngine;
namespace MetroidDX.Game.UI
{
    public class OverHeatBar : MonoBehaviour
    {
        [SerializeField] GameObject overHeat;
        [SerializeField] float resizeHorBarOverTime, maxBarSize;
        private RectTransform progressHotBar;
        public static Func<float, bool> onFire;
        private float minHotProgress;
        public static bool overHeated { get; private set; }
        IEnumerator coroutine;

        #region Unity methods
        void Awake()
        {
            progressHotBar = GetComponent<RectTransform>();
            minHotProgress = progressHotBar.sizeDelta.x;
            coroutine = UnHotBar();
        }
        private void OnEnable() => onFire += SetHot;
        private void OnDisable() => onFire -= SetHot;
        IEnumerator UnHotBar()
        {
            yield return new WaitForSeconds(1f);
            while (progressHotBar.sizeDelta.x > minHotProgress)
            {
                yield return new WaitForSeconds(0.1f);
                progressHotBar.sizeDelta = new Vector2(progressHotBar.sizeDelta.x - resizeHorBarOverTime, progressHotBar.sizeDelta.y);
            }
            progressHotBar.sizeDelta = new Vector2(minHotProgress, progressHotBar.sizeDelta.y);
            HandCannonInput.instance.SetFire(true);
            overHeated = false;
            overHeat.SetActive(false);
        }
        #endregion

        /// <summary>
        /// Adds hot points to hot progress bar.
        /// </summary>
        /// <param name="hotPointsAmount">total hot points to add to the hot progress bar</param>
        public bool SetHot(float hotPointsAmount)
        {
            if (!overHeated)
            {
                progressHotBar.sizeDelta = new Vector2(progressHotBar.sizeDelta.x + hotPointsAmount, progressHotBar.sizeDelta.y);
                StopCoroutine(coroutine);
                coroutine = UnHotBar();
                StartCoroutine(coroutine);
                if (progressHotBar.sizeDelta.x >= maxBarSize)
                {
                    HandCannonInput.instance.SetFire(false);
                    progressHotBar.sizeDelta = new Vector2(maxBarSize, progressHotBar.sizeDelta.y);
                    overHeat.SetActive(true);
                    StartCoroutine(coroutine);
                    return overHeated = true;
                }
            }
            return false;
        }

        public void ResetHeatBar() => progressHotBar.sizeDelta = new Vector2(0, progressHotBar.sizeDelta.y);
    }
}