using System.Collections;
using System.Collections.Generic;
using MetroidDX.Events;
using MetroidDX.Player.Gun;
using UnityEngine;
namespace MetroidDX.Player.Inventory
{
    public class LimitedAmmo : Ammo
    {
        #region Properties
        public int maxAmmo { get; set; }
        public int actualAmmo { get; set; }
        public bool isFullCapacity { get => maxAmmo == actualAmmo; }
        public bool hasAmmo { get => actualAmmo > 0; }
        #endregion
        public LimitedAmmo(bool selected, int iD, GameObject ammoPrefab,
            int maxAmmo, int actualAmmo) : base(selected, iD, ammoPrefab)
        {
            this.selected = selected;
            this.iD = iD;
            this.ammoPrefab = ammoPrefab;
            this.maxAmmo = maxAmmo;
            this.actualAmmo = actualAmmo;
            GameEvents.instance.UpdateAmmo(this.iD, this.actualAmmo);
            GameEvents.instance.AmmoItemAcquired(this.iD);
        }

        #region Public methods
        public void AddCapacity(int amount)
        {
            maxAmmo += amount;
            actualAmmo += amount;
            GameEvents.instance.UpdateAmmo(this.iD, this.actualAmmo);
        }
        public void ActualAmmoCount(int amount, SpriteRenderer gunSprite)
        {
            actualAmmo += amount;
            if (actualAmmo >= maxAmmo) actualAmmo = maxAmmo;
            else if (actualAmmo <= 0)
            {
                actualAmmo = 0; Select(false);
                gunSprite.enabled = false;
            }
            GameEvents.instance.UpdateAmmo(this.iD, this.actualAmmo);
        }
        public void Select(bool select)
        {
            GameEvents.instance.UpdateAmmoSelection(this.iD, select);
            this.selected = select;
            ammoSelected = iD;
        }
        public void SetFullCapacity()
        {
            this.actualAmmo = maxAmmo;
            GameEvents.instance.UpdateAmmo(this.iD, this.actualAmmo);
        }
        #endregion
    }
}
