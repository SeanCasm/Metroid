using MetroidDX.Events;
using UnityEngine;
namespace MetroidDX.Player
{
    [System.Serializable]
    public class Ammunition : Ammo
    {
        #region Properties
        public int maxAmmo;
        public int actualAmmo;
        public bool IsFullCapacity { get => maxAmmo == actualAmmo; }
        public bool HasAmmunition { get => actualAmmo > 0; }
        #endregion
        /// <summary>
        /// 
        /// </summary>
        /// <param name="selected"></param>
        /// <param name="name"></param>
        /// <param name="actualAmmo"></param>
        /// <returns></returns>
        public Ammunition(bool selected, string name, int actualAmmo) : base(selected, name)
        {
            this.actualAmmo = actualAmmo;
            this.maxAmmo = actualAmmo;
        }
        #region Public methods
        public void AddCapacity(int amount)
        {
            maxAmmo += amount;
            actualAmmo += amount;
            GameEvents.instance.UpdateAmmo(itemName, actualAmmo, maxAmmo);
        }
        public void Add(int amount)
        {
            actualAmmo += amount;
            if (actualAmmo >= maxAmmo)
                actualAmmo = maxAmmo;
            GameEvents.instance.UpdateAmmo(itemName, actualAmmo, maxAmmo);
        }
        public bool Take(int amount)
        {
            actualAmmo -= amount;
            GameEvents.instance.UpdateAmmo(itemName, actualAmmo, maxAmmo);

            if (actualAmmo <= 0)
            {
                actualAmmo = 0;
                Select(false);
                return false;
            }
            return true;
        }
        public bool Replace(int amount)
        {
            actualAmmo = amount;
            GameEvents.instance.UpdateAmmo(itemName, actualAmmo, maxAmmo);

            if (actualAmmo <= 0)
            {
                actualAmmo = 0;
                Select(false);
                return false;
            }
            return true;
        }
        public string Select(bool select)
        {
            GameEvents.instance.UpdateAmmoSelection(itemName, select);
            IsSelected = select;
            return itemName;
        }
        public void SetFullCapacity()
        {
            actualAmmo = maxAmmo;
            GameEvents.instance.UpdateAmmo(itemName, actualAmmo, maxAmmo);
        }
        #endregion
    }
}
