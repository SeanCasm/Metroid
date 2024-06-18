namespace MetroidDX.Game.Scenario.Items
{
    public class Item : Collectable
    {
        #region Properties
        public ItemType itemType;

        #endregion
        #region Unity Methods
        private void Start()
        {
            bool registered = CollectorManager.instance.ItemAlreadyCollected(itemInfo.CodeItemName);
            base.DestroyRegisteredItem(registered);
        }

        #endregion
    }
}
public enum ItemType
{
    Special, Gravity, Alpha, Beam, Varia
}
