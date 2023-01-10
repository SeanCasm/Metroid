using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MetroidDX.Player.Weapon;
using System;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Interactions;
using MetroidDX.Data;
using MetroidDX.Player.Inventory;
using MetroidDX.GameInput;
using MetroidDX.Events;
using MetroidDX.Game.UI;

namespace MetroidDX.Player.Gun
{

    public class HandCannon : MonoBehaviour, IFulleable, IDataLoader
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
        public void DisableAndSetBeam()
        {
            pressCount = -1;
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
                pressCount = i;
                if (!limitedAmmo.ContainsKey(i) || !limitedAmmo[i].hasAmmo)
                    continue;
                else
                {
                    limitedAmmo[i].Select(true);
                    countableID = i;
                    if (limitedAmmo[i].iD != 2)
                    { //super bomb
                        SetLimitedShoot();
                        canShootBeams = false;
                        pool.SetBeamToPool(limitedAmmo[i].ammoPrefab);
                    }

                    if (pCont.groundState != GroundState.Morphball)
                    {
                        OnStand = BombSelectionOnStand;
                        OnStand.Invoke();
                    }
                    return;
                }
            }
            pressCount = -1;
            DisableSelection();
        }
        public void TakeFromCrystalFlash(int id) => limitedAmmo[id].Take(1);
        public bool HasAmmo(int id) => limitedAmmo[id].hasAmmo;
        public int AmmoRemaining(int id) => limitedAmmo[id].remainingToMax;
        public void UpdateMissiles(int amount) => limitedAmmo[0].Add(amount);
        public void UpdateSupers(int amount) => limitedAmmo[1].Add(amount);
        public void UpdateSuperBombs(int amount) => limitedAmmo[2].Add(amount);
        public void UpdateStickyBombs(int amount) => limitedAmmo[3].Add(amount);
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
                ammoPos.Take(1);
                // if (ammoPos.actualAmmo <= 0) SetBeam();
                if (ammoPos.actualAmmo <= 0) DisableAndSetBeam();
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
                    limitedAmmo.TryGetValue(0, out LimitedAmmo lAmmo);
                    limitedAmmo.TryGetValue(0, out LimitedAmmo lAmmoSuperM);
                    limitedAmmo.TryGetValue(0, out LimitedAmmo lAmmoSuperB);
                    if (lAmmo?.actualAmmo >= 15 &&
                        lAmmoSuperM?.actualAmmo >= 10 &&
                        lAmmoSuperB?.actualAmmo >= 3)
                    {
                        PlayerEvents.current.CrystalFlash();
                    }
                    ammo.Take(1);
                }
            }
            if ((ammo == null || !ammo.selected) && inventory.ItemIsSelected(6))
            {
                pool.EnableNextBombPoolObject();
            }
        }
        public void TryResetBeforePlayerHurt()
        {
            if (!OverHeatBar.overHeated)
                HandCannonInput.instance.SetFire(true);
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
                Ammo.ammoSelected = inventory.ItemIsSelected(1) ? 5 : 7;
            else
            {
                if (!inventory.ItemIsSelected(1))//ice beam
                    Ammo.ammoSelected = inventory.ItemIsSelected(10) ? 6 : 3;
                else Ammo.ammoSelected = 4;//ice
            }

            if (inventory.ItemIsSelected(0))
                pool.SetChargedBeamToPool(beams.GetAmmoPrefab(-Ammo.ammoSelected));

            GameObject gObj = beams.GetAmmoPrefab(Ammo.ammoSelected);
            pool.SetBeamToPool(gObj);
            beamToShoot = gObj;
        }
        public void DisableSelection(bool fromHold = false)
        {
            foreach (KeyValuePair<int, LimitedAmmo> element in limitedAmmo)
                element.Value.Select(false);

            if (fromHold) pressCount = -1;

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

        public void OnFireStart(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                if (context.interaction is PressInteraction)
                    FireStarted();
            }
            else if (context.performed)
            {
                if (context.interaction is HoldInteraction)
                    FirePerformed();
            }
            else if (context.canceled)
            {
                if (context.interaction is PressInteraction)
                    FireCanceled();
                if (context.interaction is HoldInteraction)
                    FireHoldCanceled();
            }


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
                    Invoke(nameof(Charged), 1.5f);
                }
            }
            void FireHoldCanceled()
            {
                if (fireType == ShootMode.Charged)
                {
                    SetChargedShoot();
                    Fire();
                    SetNormalShoot();
                    Invoke(nameof(CancelFire), timeRunAiming);
                }
                FireCanceled();
            }
            void FireCanceled()
            {
                if (!pCont.isMoving)
                    CancelFire();
                CancelInvoke(nameof(Charged));
                Charge(false);
            }
        }
        public void OnFireCancel(InputAction.CallbackContext context)
        {
            if (context.canceled)
            {
                if (context.interaction is PressInteraction)
                    FireCanceled();
                if (context.interaction is HoldInteraction)
                    FireHoldCanceled();
            }
            void FireHoldCanceled()
            {
                if (fireType == ShootMode.Charged)
                {
                    SetChargedShoot();
                    Fire();
                    SetNormalShoot();
                    Invoke(nameof(CancelFire), timeRunAiming);
                }
                FireCanceled();
            }
            void FireCanceled()
            {
                if (!pCont.isMoving)
                    CancelFire();
                CancelInvoke(nameof(Charged));
                Charge(false);
            }
        }
        public void OnFirePerform(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                if (context.interaction is HoldInteraction)
                    FirePerformed();
            }

            void FirePerformed()
            {
                if (inventory.ItemIsSelected(0) && canShootBeams)
                {
                    fireType = ShootMode.Charging;
                    Charge(true);
                    Invoke(nameof(Charged), 1.5f);
                }
            }
        }
        public void OnTabStart(InputAction.CallbackContext context)
        {
            if (context.started && context.interaction is PressInteraction)
                AmmoSelection();
        }
        public void OnTabPerform(InputAction.CallbackContext context)
        {
            if (context.performed && context.interaction is HoldInteraction)
                DisableSelection(true);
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