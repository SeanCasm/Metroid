using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MetroidDX.Player.Weapon;
using System;
using UnityEngine.InputSystem;
using UnityEngine.Events;
using UnityEngine.InputSystem.Interactions;
using MetroidDX.Data;
using MetroidDX.GameInput;
using MetroidDX.Events;
using MetroidDX.Game.UI;
using MetroidDX.Game;

namespace MetroidDX.Player
{

    public class HandCannon : MonoBehaviour, IFullable, IDataLoader
    {
        [SerializeField] Transform firePoint;
        [SerializeField] Beams beams;
        [SerializeField] Pool pool;
        [SerializeField] ChargePrefabConfig charge;
        [SerializeField] PlayerController pCont;
        [SerializeField] JumpController jumpController;
        [SerializeField] PlayerInventory inventory;
        [SerializeField] float timeRunAiming;
        [SerializeField] UnityEvent<int, int> missileSupplyTextChange;
        [SerializeField] UnityEvent<int, int> superSupplyTextChange;
        private Action OnStand;
        private LimitedAmmo ammo;
        private int countableID;
        public GameObject beamToShoot { get; set; }
        public ShootMode fireType { get; set; } = ShootMode.None;
        public Action Fire { get; set; }
        private int pressCount = -1;
        private int shoot = Animator.StringToHash("Shoot");
        public bool PreparedToShoot { get; private set; }
        private bool canShootBeams = true;
        public bool BlockedShootpoint { get; set; }
        private Coroutine fillingCoroutine;
        //0: missiles, 1: super missiles, 2: super bombs, 3: bouncing bomb
        public Dictionary<int, LimitedAmmo> limitedAmmo { get; set; } = new();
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
        public (int, bool) AnimStates()
        {
            return (shoot, PreparedToShoot);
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

                    if (!pCont.IsMorphballed)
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
        public void InvokeOnStand() => OnStand?.Invoke();
        public void TakeFromCrystalFlash(int id) => limitedAmmo[id].Take(1);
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
        public void Charge(bool value)
        {
            charge.gameObject.SetActive(value);
            ChargeConfig c = beamToShoot.GetComponent<Beam>().ChargeConfig;
            charge.Init(c);
        }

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
        private IEnumerator CheckIfJumped()
        {
            yield return new WaitUntil(() => jumpController.JumpType != JumpType.None);
            PreparedToShoot = false;
        }
        private IEnumerator CancelFire()
        {
            StartCoroutine(nameof(CheckIfJumped));
            yield return new WaitForSeconds(timeRunAiming);
            PreparedToShoot = false;
        }
        private void ChargedShoot()
        {
            pool.ActiveNextChargedPoolObject();
            int id = beamToShoot.GetComponent<Weapon.Weapon>().ID;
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
                    Instantiate(ammo.ammoPrefab, firePoint.position, Quaternion.identity);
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
        public void TryResetAfterPlayerHurt()
        {
            if (!OverHeatBar.overHeated)
                HandCannonInput.instance.SetFire(true);
        }
        public void LoadDefaultData(BaseData baseData)
        {
            baseData.SetHandCannon(this);
        }
        public void LoadData(PersistentData data)
        {
            limitedAmmo.Clear();
            foreach (KeyValuePair<int, (int, int)> item in data.ammunition)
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
        public void CancelOnShinespark()
        {
            fireType = ShootMode.None;
            CancelInvoke(nameof(Charged));
            Charge(false);
            PreparedToShoot = false;
        }
        public void SetNormalShoot() => Fire = NormalShoot;
        public void SetChargedShoot() => Fire = ChargedShoot;
        public void SetLimitedShoot() => Fire = LimitedShoot;
        public void OnFireStart(InputAction.CallbackContext context)
        {
            if (BlockedShootpoint && !pCont.IsMorphballed)
                return;
            if (context.interaction is PressInteraction)
                FireStarted();

            void FireStarted()
            {
                PreparedToShoot = true;
                fireType = ShootMode.Normal;
                if (!pCont.IsMorphballed)
                    Fire();
                else
                    SetBomb();
            }
        }
        void FireCanceled()
        {
            fireType = ShootMode.None;
            StopCoroutine(nameof(CancelFire));
            StartCoroutine(nameof(CancelFire));
            CancelInvoke(nameof(Charged));
            Charge(false);
        }

        public void OnFireCancel(InputAction.CallbackContext context)
        {
            if (context.interaction is PressInteraction)
                FireCanceled();
            if (context.interaction is HoldInteraction)
                FireHoldCanceled();

            void FireHoldCanceled()
            {
                if (fireType == ShootMode.Charged)
                {
                    SetChargedShoot();
                    Fire();
                    SetNormalShoot();
                }
                FireCanceled();
            }
        }
        public void OnFirePerform(InputAction.CallbackContext context)
        {
            if (BlockedShootpoint && !pCont.IsMorphballed)
                return;
            if (context.interaction is HoldInteraction)
                FirePerformed();

            void FirePerformed()
            {
                PreparedToShoot = true;
                if (inventory.ItemIsSelected(0) && canShootBeams)
                {
                    StopCoroutine(nameof(CancelFire));
                    fireType = ShootMode.Charging;
                    Charge(true);
                    Invoke(nameof(Charged), 1.5f);
                }
            }
        }
        public void OnTabStart(InputAction.CallbackContext context)
        {
            if (context.interaction is PressInteraction)
                AmmoSelection();
        }
        public void OnTabPerform(InputAction.CallbackContext context)
        {
            if (context.interaction is HoldInteraction)
                DisableSelection(true);
        }
        public void AddReserve(int id, int amount)
        {
            if (limitedAmmo.ContainsKey(id))
            {
                limitedAmmo[id].AddReserveCapacity(amount);
                UnityEvent<int, int> supplyUpdate = id == 0 ? missileSupplyTextChange : superSupplyTextChange;
                supplyUpdate?.Invoke(amount, amount);
            }
        }
        /// <summary>
        /// Fiils the missiles ammo count from UI
        /// </summary>
        public void FillMissiles()
        {
            if (fillingCoroutine == null && !limitedAmmo[0].isFullCapacity)
                fillingCoroutine = StartCoroutine(nameof(StartFillingReserves), limitedAmmo[0]);
            else if (fillingCoroutine != null)
            {
                StopCoroutine(fillingCoroutine);
                fillingCoroutine = null;
            }
        }
        /// <summary>
        /// Fills the super missiles ammo count from UI
        /// </summary>
        public void FillSupers()
        {
            if (fillingCoroutine == null && !limitedAmmo[1].isFullCapacity)
                fillingCoroutine = StartCoroutine(nameof(StartFillingReserves), limitedAmmo[1]);
            else if (fillingCoroutine != null)
            {
                StopCoroutine(fillingCoroutine);
                fillingCoroutine = null;
            }
        }
        private IEnumerator StartFillingReserves(LimitedAmmo ammo)
        {
            UnityEvent<int, int> supplyUpdate = ammo.iD == 0 ? missileSupplyTextChange : superSupplyTextChange;
            while (!ammo.isFullCapacity && ammo.actualReserve > 0)
            {
                ammo.Add(1);
                ammo.actualReserve--;
                supplyUpdate?.Invoke(ammo.actualReserve, ammo.maxReserve);
                yield return new WaitForSecondsRealtime(.05f);
            }
            fillingCoroutine = null;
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