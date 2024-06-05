using MetroidDX.Game.UI;
using UnityEngine;

namespace MetroidDX.Player
{
    public class HandCannonHeat : MonoBehaviour
    {
        [SerializeField] float heatPoints;
        private void OnEnable()
        {
            ApplyHotPoints();
        }
        private void ApplyHotPoints()
        {
            if (heatPoints > 0)
                OverHeatBar.onFire?.Invoke(heatPoints);
        }
    }
}