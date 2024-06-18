using UnityEngine;
namespace MetroidDX.Game.Scenario.Items
{
    public class Reserve : Collectable
    {
        #region Properties
        [SerializeField] ReserveType reserveType;
        [SerializeField] int amount;
        public int Amount { get => amount; }
        #endregion
        public int PositionHashCode => transform.position.GetHashCode();
        public ReserveType ItemType => reserveType;
        private void Start()
        {
            bool registered = CollectorManager.instance.ReserveAlreadyCollected(PositionHashCode);
            base.DestroyRegisteredItem(registered);
        }
    }
}
public enum ReserveType
{
    Ammunition,
    Energy,
    Special,
    ReserveTank,
}