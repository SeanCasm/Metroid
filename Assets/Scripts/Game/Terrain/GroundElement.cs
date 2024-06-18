using MetroidDX.Player;
using UnityEngine;
namespace MetroidDX.Game.Scenario
{
    public class GroundElement : MonoBehaviour
    {
        [SerializeField] protected float slowAppliedToPlayer;
        [SerializeField] protected BurnEffect burnEffect;
        protected ISlowable playerISlowable;
        protected SlowData slowData;
        protected JumpController jumpController;
        protected void Start()
        {
            slowData = new(SlowType.Enemy, slowAppliedToPlayer);
        }
    }
}