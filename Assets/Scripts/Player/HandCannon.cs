using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MetroidDX.Player.Weapon;
using System;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Interactions;
using MetroidDX.Data;
using MetroidDX.GameInput;
using MetroidDX.Events;
using MetroidDX.Game.UI;
using MetroidDX.Game;
using System.Linq;
using MetroidDX.Scriptables;
using System.Runtime.InteropServices.WindowsRuntime;

namespace MetroidDX.Player
{

    public class HandCannon : MonoBehaviour, IFullable, IDataLoader, ISelectableWeapon
    {
        [SerializeField] Transform firePoint;
        [SerializeField] Pool pool;
        [SerializeField] ItemManager itemManager;
        [SerializeField] ChargePrefabConfig charge;
        [SerializeField] PlayerController pCont;
        [SerializeField] JumpController jumpController;
        [SerializeField] PlayerInventory inventory;
        [SerializeField] float timeRunAiming;
        [SerializeField] AudioSource audioSource;
        int ammunitionIndex = -1;
        private Ammunition ammunitionSelected = null;
        private string selectedBeamName = "small_beam";
        private bool spazerActivated = false;
        private Action fire;
        public ShootMode FireMode { get; set; } = ShootMode.None;
        public bool PreparedToShoot { get; private set; }
        public Dictionary<string, Ammunition> LimitedAmmo { get; private set; } = new();
        private void OnEnable()
        {
            HandCannonInput.instance.EnableAndSetCallbacks(this);
        }
        public void DisableAmmunitionSelectedAndSelectBeam(string newBeam)
        {
            DeselectCurrentAmmunition();
            SelectBeam(newBeam);
        }
        public void UpdateSpazerMode(bool isSelected)
        {
            spazerActivated = isSelected;
            bool isIceBeamSelected = itemManager.HasItemSelected("ice_beam");
            if (!spazerActivated)
            {
                if (isIceBeamSelected)
                    DisableAmmunitionSelectedAndSelectBeam("ice_beam");
                else
                    DisableAmmunitionSelectedAndSelectBeam("small_beam");
            }
            else
            {
                if (isIceBeamSelected)
                    DisableAmmunitionSelectedAndSelectBeam("ice_spazer_beam");
            }
        }
        public bool IsAmmunitionFullCapacity(string ammunitionName)
        {
            return LimitedAmmo[ammunitionName].IsFullCapacity;
        }
        public bool AmmunitionIsLocked(string ammunitionName) => LimitedAmmo[ammunitionName].IsLocked;
        public bool AmmunitionExists(string ammunitionName) => LimitedAmmo.ContainsKey(ammunitionName);
        bool AmmunitionAvailableForSelection(Ammunition ammunition)
        {
            if (ammunition == null)
                return false;

            if (ammunition.IsLocked)
                return false;

            if (ammunition.HasAmmunition && !ammunition.IsSelected)
                return true;

            return false;
        }
        private void SelectAmmunition()
        {
            audioSource.Play();
            Ammunition prevSelected = this.ammunitionSelected;

            Ammunition[] ammunition = LimitedAmmo.Values.ToArray();
            if (prevSelected == null)
                ammunitionIndex = Array.FindIndex(ammunition, 0, ammunition.Length, AmmunitionAvailableForSelection);
            else
            {
                int length = ammunition.Length;
                ammunitionIndex = Array.FindIndex(ammunition, ammunitionIndex, length - ammunitionIndex, AmmunitionAvailableForSelection);
            }
            if (ammunitionIndex != -1)
            {
                prevSelected?.Select(false);

                ammunitionSelected = ammunition[ammunitionIndex];
                ammunitionSelected.Select(true);

                HandleNonSuperBomb(ammunitionSelected.itemName);
            }
            else
            {
                DeselectCurrentAmmunition();
                SelectBeam(selectedBeamName);
            }
        }

        private void HandleNonSuperBomb(string ammunitionName)
        {
            if (ammunitionName != "power_bomb")
            {
                SetLimitedShoot();
                GameObject beam = itemManager.GetAmmunitionPrefab(ammunitionName);
                pool.InitializeBeamPool(beam);
            }
        }

        //Reference to ItemInfo
        public bool MissilesReserveIsFulled()
        {
            return LimitedAmmo["missile"].IsFullCapacity;
        }
        public void TakeMissilesFromCrystalFlash()
        {
            LimitedAmmo["missile"].Take(1);
        }
        public void TakeSuperMissilesFromCrystalFlash()
        {
            LimitedAmmo["super_missile"].Take(1);
        }
        public void TakePowerBombsFromCrystalFlash()
        {
            LimitedAmmo["power_bomb"].Take(1);
        }
        public void UpdateMissiles(int amount)
        {
            LimitedAmmo["missile"].Add(amount);
        }
        public void UpdateSupers(int amount)
        {
            LimitedAmmo["super_missile"].Add(amount);
        }
        public void UpdateSuperBombs(int amount)
        {
            LimitedAmmo["power_bomb"].Add(amount);
        }
        public void UpdateStickyBombs(int amount)
        {
            LimitedAmmo["sticky_bomb"].Add(amount);
        }
        public void AddCapacityTo(string ammunitionName, int amount) => LimitedAmmo[ammunitionName].AddCapacity(amount);
        public void AddNewAmmunition(string ammunitionName, int ammo)
        {
            LimitedAmmo[ammunitionName] = new(false, ammunitionName, ammo);
            GameEvents.instance.UpdateAmmo(ammunitionName, ammo, ammo);
        }
        public void Charge(bool value)
        {
            charge.gameObject.SetActive(value);
            ChargeConfig c = itemManager.GetBeamPrefab(selectedBeamName).GetComponent<Beam>().ChargeConfig;
            charge.Init(c);
        }
        public void SetBombToPool()
        {
            if (pool.IsBombPoolInitialized)
                return;
            GameObject prefab = itemManager.GetBeamPrefab("bomb");
            pool.InitializeBombPool(prefab);
        }
        private void LoadAmmunition(Ammunition limitedAmmo)
        {
            string itemName = limitedAmmo.itemName;
            bool isLocked = limitedAmmo.IsLocked;
            itemManager.CollectReserve(itemName, limitedAmmo.IsSelected, isLocked);

            LimitedAmmo[itemName] = limitedAmmo;

            if (!isLocked)
                GameEvents.instance.UpdateAmmo(itemName, limitedAmmo.actualAmmo, limitedAmmo.maxAmmo);
        }
        private void NormalShoot()
        {
            pool.ActiveNextPoolObject();
        }
        void Charged() => FireMode = ShootMode.Charged;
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
            SelectBeam(selectedBeamName);
        }
        private void LimitedShoot()
        {
            pool.ActiveNextPoolObject();
            bool hasAmmunition = ammunitionSelected.Take(1);
            if (!hasAmmunition) DisableAmmunitionSelectedAndSelectBeam(selectedBeamName);
        }
        private void SetBomb()
        {
            bool powerBombSelected = TrySelectPowerBombsInsteadRegularBombs();

            if (!powerBombSelected)
                TrySelectBombs();
        }
        private void InitializeAmmunition()
        {
            LimitedAmmo.Add("missile", new Ammunition(false, "missile"));
            LimitedAmmo.Add("super_missile", new Ammunition(false, "super_missile"));
            LimitedAmmo.Add("power_bomb", new Ammunition(false, "power_bomb"));
            LimitedAmmo.Add("sticky_bomb", new Ammunition(false, "sticky_bomb"));
        }
        void TrySelectBombs()
        {
            if (inventory.ItemIsSelected("bomb"))
                pool.EnableNextBombPoolObject();
        }
        bool TrySelectPowerBombsInsteadRegularBombs()
        {
            if (!AmmunitionExists("power_bomb"))
                return false;

            ammunitionSelected = LimitedAmmo["power_bomb"];

            if (!ammunitionSelected.IsSelected)
                return false;

            GameObject beam = itemManager.GetAmmunitionPrefab(selectedBeamName);
            Instantiate(beam, firePoint.position, Quaternion.identity);
            LimitedAmmo.TryGetValue("missile", out Ammunition lAmmo);
            LimitedAmmo.TryGetValue("super_missile", out Ammunition lAmmoSuperM);
            LimitedAmmo.TryGetValue("power_bomb", out Ammunition lAmmoSuperB);
            if (lAmmo?.actualAmmo >= 15 &&
                lAmmoSuperM?.actualAmmo >= 10 &&
                lAmmoSuperB?.actualAmmo >= 3)
            {
                PlayerEvents.current.CrystalFlash();
            }
            ammunitionSelected.Take(1);
            return true;
        }
        public void DisableInputWhilePlayerHurt()
        {
            HandCannonInput.instance.SetFire(false);
        }
        public void TryResetAfterPlayerHurt()
        {
            if (!OverHeatBar.IsOverheated)
                HandCannonInput.instance.SetFire(true);
        }
        public void LoadDefaultData(BaseData baseData)
        {
            SelectBeam("small_beam");
            InitializeAmmunition();

            if (baseData.ContainsMissiles())
                AddNewAmmunition("missile", baseData.missiles);

            if (baseData.ContainsSupers())
                AddNewAmmunition("super_missile", baseData.superMissiles);

            if (baseData.ContainsPowerBombs())
                AddNewAmmunition("power_bomb", baseData.powerBombs);

            if (baseData.ContainsStickyBombs())
                AddNewAmmunition("sticky_bomb", baseData.stickyBombs);
        }
        public void SelectBeam(string beamName)
        {
            selectedBeamName = beamName;
            SetNormalShoot();
            GameObject gObj = itemManager.GetBeamPrefab(beamName);
            pool.InitializeBeamPool(gObj);
        }
        void DeselectCurrentAmmunition()
        {
            ammunitionSelected?.Select(false);
            ammunitionSelected = null;
        }

        /*
            Called in UnityEvent from PlayerController.cs
        */
        public void PlayerOnMorphball()
        {
            Charge(false);
            FireMode = ShootMode.None;
        }
        public void SetFullCapacity()
        {
            foreach (var item in LimitedAmmo)
                item.Value.SetFullCapacity();
        }
        public void CancelOnShinespark()
        {
            FireMode = ShootMode.None;
            CancelInvoke(nameof(Charged));
            Charge(false);
            PreparedToShoot = false;
        }
        public void ShootStickyBombWhileMorphJump(InputAction.CallbackContext context)
        {
            if (!AmmunitionExists("sticky_bomb"))
                return;
            if (!pCont.IsMorphballed)
                return;

            if (LimitedAmmo["sticky_bomb"].IsSelected)
            {
                firePoint.Rotate(new(0, 0, 270));
                fire();
                firePoint.Rotate(Vector2.zero);
            }
        }
        public void SetNormalShoot() => fire = NormalShoot;
        public void SetChargedShoot() => fire = ChargedShoot;
        public void SetLimitedShoot() => fire = LimitedShoot;
        public void OnFireStart(InputAction.CallbackContext context)
        {
            if (context.interaction is PressInteraction)
            {
                PreparedToShoot = true;
                FireMode = ShootMode.Normal;
                if (!pCont.IsMorphballed)
                    fire?.Invoke();
                else
                    SetBomb();
            }
        }
        void FireCanceled()
        {
            FireMode = ShootMode.None;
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
            {
                if (FireMode == ShootMode.Charged)
                {
                    SetChargedShoot();
                    fire();
                    SetNormalShoot();
                }
                FireCanceled();
            }
        }
        public void OnFirePerform(InputAction.CallbackContext context)
        {
            if (context.interaction is HoldInteraction)
                FirePerformed();

            void FirePerformed()
            {
                PreparedToShoot = true;
                bool canShootBeams = !pCont.IsMorphballed;
                if (inventory.ItemIsSelected("charge_beam") && canShootBeams)
                {
                    StopCoroutine(nameof(CancelFire));
                    FireMode = ShootMode.Charging;
                    Charge(true);
                    Invoke(nameof(Charged), 1.5f);
                }
            }
        }
        public void OnTabStart(InputAction.CallbackContext context)
        {
            if (context.interaction is PressInteraction)
                SelectAmmunition();
        }
        public void OnTabPerform(InputAction.CallbackContext context)
        {
            if (context.interaction is HoldInteraction)
            {
                DeselectCurrentAmmunition();
                SelectBeam(selectedBeamName);
            }
        }

        public GameObject GetSelectedBeam()
        {
            return itemManager.GetBeamPrefab(selectedBeamName);
        }


        public void LoadFromSaveFileData(PersistentData data)
        {
            LimitedAmmo.Clear();
            InitializeAmmunition();
            foreach (var item in data.ammunition)
                LoadAmmunition(item.Value);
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