using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MetroidDX.Player.Weapon;
using System;
using UnityEngine.InputSystem;
using MetroidDX.Data;
using MetroidDX.Player.Inventory;
using static Metroid;
using MetroidDX.Events;
using MetroidDX.GameInput;

namespace MetroidDX.Player.Gun
{

    public class HandCannon : MonoBehaviour, IFulleable, IGunActions, IDataLoader
    {
        [SerializeField] Transform firePoint;
        [SerializeField] Beams beams;
        [SerializeField] Pool pool;
        [SerializeField] BaseData baseData;
        [SerializeField] GameObject charge;
        [SerializeField] PlayerController pCont;
        [SerializeField] JumpController jumpController;
        [SerializeField] PlayerInventory inventory;
        [SerializeField] float timeRunAiming;
        public bool canShootBeams { get; set; } = true;
        public Action OnStand;
        private LimitedAmmo ammo;
        private int countableID;
        public GameObject beamToShoot { get; set; }
        public ShootMode fireType { get; set; } = ShootMode.None;
        public Action Fire { get; set; }
        private int pressCount = -1;

        //0: missiles, 1: super missiles, 2: super bombs, 3: bouncing bomb
        public Dictionary<int, LimitedAmmo> limitedAmmo { get; set; } = new Dictionary<int, LimitedAmmo>();
        void Start()
        {
            SetBeam();
        }
        private void OnEnable()
        {
            HandCannonInput.instance.EnableAndSetCallbacks(this);
        }
        public void DisableAndSetBeam(int id)
        {
            DisableSelection();
            SetBeam();
        }
        public bool CheckLimitedAmmo(int id) => limitedAmmo.ContainsKey(id);
        private void AmmoSelection()
        {
            DisableSelection();
            pressCount++;
            if (pressCount >= limitedAmmo.Count)
            {
                DisableSelection();
                pressCount = -1;
                return;
            }

            // 4 = total kinds of ammo
            for (int i = pressCount; i < 4; i++)
            {
                if (!limitedAmmo.ContainsKey(i) || !limitedAmmo[i].hasAmmo)
                    continue;

                limitedAmmo[i].Select(true);
                countableID = i;

                if (limitedAmmo[i].iD != 2)
                { //super bomb
                    SetLimitedShoot();
                    canShootBeams = false;
                    pool.SetBeamToPool(limitedAmmo[i].ammoPrefab);
                    return;
                }

                if (pCont.groundState != GroundState.Morphball)
                {
                    OnStand = BombSelectionOnStand;
                    OnStand.Invoke();
                }
            }
        }
        public int AmmoRemaining(int id) => limitedAmmo[id].remaining;
        public void UpdateMissiles(int amount) => limitedAmmo[0].ActualAmmoCount(amount);
        public void UpdateSupers(int amount) => limitedAmmo[1].ActualAmmoCount(amount);
        public void UpdateSuperBombs(int amount) => limitedAmmo[2].ActualAmmoCount(amount);
        public void UpdateStickyBombs(int amount) => limitedAmmo[3].ActualAmmoCount(amount);
        public void SetBombToPool(GameObject bomb) => pool.SetBombToPool(bomb);
        public void AddCapacityTo(int id, int amount) => limitedAmmo[id].AddCapacity(amount);
        public void AddNewLimitedAmmo(int id, int ammo)
        {
            limitedAmmo.Add(id, new LimitedAmmo(false, id, beams.limitedAmmo[id], ammo, ammo));
        }
        public void Charge(bool value) => charge.SetActive(value);

        private void NormalShoot()
        {
            if (canShootBeams)
                pool.ActiveNextPoolObject();
        }

        private void BombSelectionOnStand()
        {
            canShootBeams = true;
            if (countableID == 2)
            {
                SetNormalShoot();
                pool.SetBeamToPool(beamToShoot);
            }
        }
        void Charged() => fireType = ShootMode.Charged;

        void CancelFire()
        {
            fireType = ShootMode.None;
        }
        private void ChargedShoot()
        {
            pool.ActiveNextChargedPoolObject();
            int id = beamToShoot.GetComponent<MetroidDX.Player.Weapon.Weapon>().ID;
            beamToShoot = beams.GetAmmoPrefab(id * -1);
            //back to normal beam
            beamToShoot = beams.GetAmmoPrefab(id);
        }
        private void LimitedShoot()
        {
            if (countableID == 2) countableID = -999;
            if (CheckLimitedAmmo(countableID))
            {
                LimitedAmmo ammoPos = limitedAmmo[countableID];
                pool.ActiveNextPoolObject();
                ammoPos.ActualAmmoCount(-1);
                if (ammoPos.actualAmmo <= 0) SetBeam();
            }
        }
        private void SetBomb()
        {
            ammo = null;
            if (CheckLimitedAmmo(2)) ammo = limitedAmmo[2];
            if (ammo != null)
            {
                if (ammo.hasAmmo && ammo.selected)
                {
                    GameObject mb = Instantiate(ammo.ammoPrefab, firePoint.position, Quaternion.identity) as GameObject;
                    ammo.ActualAmmoCount(-1);
                }
            }
            if ((ammo == null || !ammo.selected) && inventory.ItemIsSelected(6))
            {
                pool.EnableNextBombPoolObject();
            }
        }
        public void SelectAmmoFromAndroid(int id)
        {
            DisableSelection();
            LimitedAmmo lAmmo = limitedAmmo[id];
            lAmmo.Select(!lAmmo.selected);

            canShootBeams = lAmmo.selected;
            if (lAmmo.selected)
            {
                countableID = id;
                pool.SetBeamToPool(lAmmo.ammoPrefab);
                if (lAmmo.iD != 2)
                {
                    SetLimitedShoot();
                }
            }
        }
        public void LoadData(GameData data)
        {
            limitedAmmo.Clear();
            foreach (KeyValuePair<int, (int, int)> item in data.ammoMunition)
            {
                limitedAmmo.Add(
                    item.Key,
                    new LimitedAmmo(false, item.Key, beams.limitedAmmo[item.Key], item.Value.Item1, item.Value.Item2)
                );
            }

        }
        public void SetBeam()
        {
            SetNormalShoot();
            canShootBeams = true;
            if (inventory.ItemIsSelected(2))//spazer beam
            {
                Ammo.ammoSelected = inventory.ItemIsSelected(1) ? 5 : 7;
            }
            else
            {
                if (!inventory.ItemIsSelected(1))//ice beam
                {
                    Ammo.ammoSelected = inventory.ItemIsSelected(10) ? 6 : 3;
                }
                else Ammo.ammoSelected = 4;//ice
            }
            if (inventory.ItemIsSelected(0)) pool.SetChargedBeamToPool(beams.GetAmmoPrefab(-Ammo.ammoSelected));
            var gObj = beams.GetAmmoPrefab(Ammo.ammoSelected);
            pool.SetBeamToPool(gObj);
            beamToShoot = gObj;
        }
        public void DisableSelection()
        {
            foreach (KeyValuePair<int, LimitedAmmo> element in limitedAmmo)
                element.Value.Select(false);

            SetBeam();
        }
        /*
            Called in UnityEvent from PlayerController.cs
        */
        public void PlayerOnMorphball()
        {
            Charge(false);
            fireType = ShootMode.None;
        }
        public void SetFullCapacity()
        {
            foreach (KeyValuePair<int, LimitedAmmo> item in limitedAmmo)
            {
                item.Value.SetFullCapacity();
            }
        }
        public void SetNormalShoot() => Fire = NormalShoot;
        public void SetChargedShoot() => Fire = ChargedShoot;
        public void SetLimitedShoot() => Fire = LimitedShoot;

        public void OnFire(InputAction.CallbackContext context)
        {
            if (context.started)
                FireStarted();
            else if (context.performed)
                FirePerformed();
            else if (context.canceled)
                FireCanceled();


            void FireStarted()
            {
                fireType = ShootMode.Normal;
                if (pCont.isMoving)
                    CancelInvoke(nameof(CancelFire));
                Invoke(nameof(CancelFire), timeRunAiming);

                jumpController.TryShootOnAir();

                if (pCont.groundState != GroundState.Morphball)
                    Fire();
                else
                    SetBomb();
            }
            void FirePerformed()
            {
                if (inventory.ItemIsSelected(0) && canShootBeams)
                {
                    fireType = ShootMode.Charging;
                    Charge(true);
                    Invoke(nameof(Charged), 1.8f);
                }
            }

            void FireCanceled()
            {
                if (fireType == ShootMode.Charged)
                {
                    SetChargedShoot();
                    Fire();
                    SetNormalShoot();
                }
                CancelFire();
                CancelInvoke(nameof(Charged));
                Charge(false);
            }
        }
        public void OnCancelSelection(InputAction.CallbackContext context)
        {
            if (context.started)
                DisableSelection();
        }
        public void OnTab(InputAction.CallbackContext context)
        {
            if (context.started)
                AmmoSelection();
        }

        public void LoadDefaultData()
        {
            baseData.SetHandCannon(this);
        }
    }
}
public enum ShootMode
{
    Normal, Charging, Charged, None
}
public enum AngleAim
{
    Up, Down, Both, None
}