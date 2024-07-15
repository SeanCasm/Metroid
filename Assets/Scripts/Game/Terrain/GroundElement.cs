using UnityEngine;
namespace MetroidDX.Game.Scenario
{
    public class GroundElement : MonoBehaviour
    {
        [SerializeField] protected SlowData slowData;
        protected ISlowable[] playerISlowable;
    }
}