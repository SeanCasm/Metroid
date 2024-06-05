using MetroidDX.Player;
using UnityEngine;
namespace MetroidDX.Game.Scenario
{
    public class GroundElement : MonoBehaviour
    {
        [SerializeField] protected float slowAppliedToPlayer;
        protected ISlowable playerISlowable;
        protected SlowData slowData;
        protected JumpController jumpController;
        protected void Start()
        {
            slowData = new(SlowType.Enemy, slowAppliedToPlayer);
        }
    }
}