using MetroidDX.Events;
using UnityEngine;

namespace MetroidDX.Player
{
    public class HandCannonHeat : MonoBehaviour
    {
        [SerializeField, Range(0, 1)] float heatPoints;
        private void OnEnable()
        {
            GameEvents.instance.OverheatUpdate(heatPoints);
        }
    }
}