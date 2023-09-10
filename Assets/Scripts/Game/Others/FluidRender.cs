using UnityEngine;
using UnityEngine.Tilemaps;
using MetroidDX.Events;
namespace MetroidDX.Game.Scenario
{
    public class FluidRender : MonoBehaviour
    {
        protected void OnEnable()
        {
            GameEvents.instance.OnfluidRender += RoomInstantiationBegin;
        }
        protected void OnDisable()
        {
            GameEvents.instance.OnfluidRender -= RoomInstantiationBegin;
        }
        private void RoomInstantiationBegin(bool active)
        {
            GetComponent<TilemapRenderer>().enabled = active;
        }
    }
}