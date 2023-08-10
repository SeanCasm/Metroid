using System.Collections;
using System.Collections.Generic;
using MetroidDX.Events;
using UnityEngine;
namespace MetroidDX.Player
{
    public class LimitedAmmo : Ammo
    {
        #region Properties
        public int maxAmmo { get; set; }
        public int actualAmmo { get; private set; }
        public bool isFullCapacity { get => maxAmmo == actualAmmo; }
        public bool hasAmmo { get => actualAmmo > 0; }
        public int remainingToMax => maxAmmo - actualAmmo;
        public int actualReserve { get; set; }
        public int maxReserve { get; set; }
        #endregion
        public LimitedAmmo(bool selected, int iD, GameObject ammoPrefab,
            int maxAmmo, int actualAmmo) : base(selected, iD, ammoPrefab)
        {
            this.selected = selected;
            this.iD = iD;
            this.ammoPrefab = ammoPrefab;
            this.maxAmmo = maxAmmo;
            this.actualAmmo = actualAmmo;
            GameEvents.instance.UpdateAmmo(this.iD, this.actualAmmo, this.maxAmmo);
            GameEvents.instance.AmmoItemAcquired(this.iD);
        }

        #region Public methods
        public void AddReserveCapacity(int amount)
        {
            this.maxReserve += amount;
        }
        public void AddReserve(int amount)
        {
            if (this.actualAmmo + amount <= this.maxReserve)
                this.actualAmmo += amount;
        }
        public void AddCapacity(int amount)
        {
            maxAmmo += amount;
            this.actualAmmo += amount;
            GameEvents.instance.UpdateAmmo(this.iD, this.actualAmmo, this.maxAmmo);
        }
        public void Add(int amount)
        {
            actualAmmo += amount;
            if (actualAmmo >= maxAmmo)
                actualAmmo = maxAmmo;
            GameEvents.instance.UpdateAmmo(this.iD, this.actualAmmo, this.maxAmmo);
        }
        public void Take(int amount)
        {
            actualAmmo -= amount;
            if (actualAmmo <= 0)
            {
                actualAmmo = 0;
                Select(false);
            }
            GameEvents.instance.UpdateAmmo(this.iD, this.actualAmmo, this.maxAmmo);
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
            GameEvents.instance.UpdateAmmo(this.iD, this.actualAmmo, this.maxAmmo);
        }
        #endregion
    }
}
