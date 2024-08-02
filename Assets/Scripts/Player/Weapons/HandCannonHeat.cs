using MetroidDX.Events;
using UnityEngine;

namespace MetroidDX.Player
{
    public class HandCannonHeat : MonoBehaviour
    {
        [SerializeField] float heatPoints;
        private void OnEnable()
        {
            GameEvents.instance.OverheatUpdate(heatPoints);
        }
    }
}