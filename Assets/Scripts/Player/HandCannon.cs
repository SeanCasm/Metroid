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
using MetroidDX.Scriptables;
using UnityEngine.Events;

namespace MetroidDX.Player
{

    public class HandCannon : MonoBehaviour, IFullable, IDataLoader, ISelectableWeapon
    {
        [SerializeField] Transform firePoint;
        [SerializeField] Pool pool;
        [SerializeField] ItemManager itemManager;
        [SerializeField] OverHeatBar overheatIndicator;
        [SerializeField] ChargePrefabConfig charge;
        [SerializeField] PlayerController pCont;
        [SerializeField] JumpController jumpController;
        [SerializeField] PlayerInventory inventory;
        [SerializeField] float timeRunAiming;
        [SerializeField] AudioSource audioSource;
        [SerializeField] HandCannonInput cannonInput;
        [SerializeField] UnityEvent onMorphStackSelected, onRegularStackSelected;
        private Ammunition ammunitionSelected = null;
        public string SelectedBeamName { get; private set; } = "small_beam";
        private Action fire;
        Action currentStackSelection;
        public static bool HasAquaPiercer = false;
        bool isChargedAvailable;
        public ShootMode FireMode { get; set; } = ShootMode.None;
        public bool PreparedToShoot { get; private set; }
        int ammunitionIndex = -1;
        public int InitialAmmunitionsSelected { get; set; }
        private string[] ammunitionKeysStack, morphAmmunitionKeysStack;
        public Dictionary<string, Ammunition> LimitedAmmo { get; private set; } = new();
        private void OnDestroy()
        {
            cannonInput.UnsubscribeInputActions();
        }
        void DisableAmmunitionSelectedAndSelectBeam(string newBeam)
        {
            UnselectCurrentAmmunition();
            SelectBeam(newBeam);
        }
        /*
            Called in UnityEvent from PlayerController.cs
        */
        public void PlayerOnMorphball()
        {
            Charge(false);
            FireMode = ShootMode.None;
        }
        public void ApplyAquaPiercer(bool removeEffect)
        {
            HasAquaPiercer = removeEffect;
        }
        public void SetFullCapacity()
        {
            foreach (var item in LimitedAmmo)
                item.Value.SetFullCapacity();
        }
        public void CancelOnShinespark()
        {
            cannonInput.SetFire(false);
            FireMode = ShootMode.None;
            CancelInvoke(nameof(SetBeamCharge));
            Charge(false);
            PreparedToShoot = false;
        }
        public bool IsAmmunitionFullCapacity(string ammunitionName)
        {
            return LimitedAmmo[ammunitionName].IsFullCapacity;
        }
        private void SetNormalShoot() => fire = NormalShoot;
        private void SetChargedShoot() => fire = ChargedShoot;
        private void SetLimitedShoot() => fire = LimitedShoot;
        private void SetBeamCharge() => FireMode = ShootMode.Charged;
        public bool AmmunitionExists(string ammunitionName) => LimitedAmmo.ContainsKey(ammunitionName);
        public void EnableCharge(bool isSelected)
        {
            isChargedAvailable = isSelected;
        }
        bool AmmunitionAvailableForSelection(string ammunitionKey)
        {
            if (!LimitedAmmo.ContainsKey(ammunitionKey))
                return false;
            if (LimitedAmmo[ammunitionKey].HasAmmunition && !LimitedAmmo[ammunitionKey].IsSelected)
                return true;
            return false;
        }
        private void SelectRegularAmmunition()
        {

            Ammunition prevSelected = this.ammunitionSelected;
            if (prevSelected == null)
            {

                ammunitionIndex = 0;
                ammunitionIndex = Array.FindIndex(ammunitionKeysStack, 0, ammunitionKeysStack.Length, AmmunitionAvailableForSelection);
            }
            else
            {
                int length = ammunitionKeysStack.Length;
                ammunitionIndex = Array.FindIndex(ammunitionKeysStack, ammunitionIndex, length - ammunitionIndex, AmmunitionAvailableForSelection);
            }
            if (ammunitionIndex != -1)
            {
                audioSource.Play();

                prevSelected?.Select(false);

                ammunitionSelected = LimitedAmmo[ammunitionKeysStack[ammunitionIndex]];
                ammunitionSelected.Select(true);
                SetLimitedShoot();
                GameObject ammunition = itemManager.GetAmmunitionPrefab(ammunitionSelected.itemName);
                pool.InitializeBeamPool(ammunition);
            }
            else
            {
                ammunitionIndex = 0;
                UnselectCurrentAmmunition();
                SelectBeam(SelectedBeamName);
            }
        }
        private void SelectMorphAmmunition()
        {
            int index = 0;
            audioSource.Play();
            Ammunition prevSelected = this.ammunitionSelected;

            if (prevSelected == null)
                index = Array.FindIndex(morphAmmunitionKeysStack, 0, morphAmmunitionKeysStack.Length, AmmunitionAvailableForSelection);
            else
            {
                int length = morphAmmunitionKeysStack.Length;
                index = Array.FindIndex(morphAmmunitionKeysStack, index, length - index, AmmunitionAvailableForSelection);
            }
            if (index != -1)
            {
                prevSelected?.Select(false);
                ammunitionSelected = LimitedAmmo[morphAmmunitionKeysStack[index]];
                ammunitionSelected.Select(true);
            }
            else
            {
                UnselectCurrentAmmunition();
            }
        }
        void AddCapacityTo(string ammunitionName, int amount)
        {
            LimitedAmmo[ammunitionName].AddCapacity(amount);
        }
        void AddNewAmmunition(string ammunitionName, int ammo)
        {
            if (!LimitedAmmo.ContainsKey(ammunitionName))
            {
                InitialAmmunitionsSelected++;
                itemManager.CollectItemFirstTime(ammunitionName, false);
                var missiles = new Ammunition(false, ammunitionName, ammo);
                LimitedAmmo.Add(ammunitionName, missiles);
                GameEvents.instance.UpdateAmmo(ammunitionName, ammo, ammo);
            }
        }
        public bool MissilesReserveIsFulled() => LimitedAmmo["missile"].IsFullCapacity;
        public void TakeMissilesFromCrystalFlash() => LimitedAmmo["missile"].Take(20);
        public void TakeSuperMissilesFromCrystalFlash() => LimitedAmmo["super_missile"].Take(15);
        public void UpdateMissiles(int amount) => LimitedAmmo["missile"].Add(amount);
        public void UpdateSupers(int amount) => LimitedAmmo["super_missile"].Add(amount);
        public void UpdateSuperBombs(int amount) => LimitedAmmo["power_bomb"].Add(amount);
        public void UpdateStickyBombs(int amount) => LimitedAmmo["sticky_bomb"].Add(amount);
        public int GetPowerBombs() => LimitedAmmo["power_bomb"].actualAmmo;
        public void SetNewPowerbombsAmount(int amount) => LimitedAmmo["power_bomb"].Replace(amount);
        public void AmmunnitionPickupHandler(string itemName, int amount)
        {
            if (!AmmunitionExists(itemName))
                AddNewAmmunition(itemName, amount);
            else
                AddCapacityTo(itemName, amount);
        }
        public void Charge(bool value)
        {
            charge.gameObject.SetActive(value);
            ChargeConfig c = itemManager.GetBeamPrefab(SelectedBeamName).GetComponent<Beam>().ChargeConfig;
            charge.Init(c);
        }
        public void SetBombToPool(bool isSelected)
        {
            if (isSelected)
            {
                GameObject prefab = itemManager.GetBeamPrefab("bomb");
                pool.InitializeBombPool(prefab);
            }
            else
            {
                pool.ClearBombs();
            }

        }
        private void LoadAmmunition(Ammunition limitedAmmo)
        {
            string itemName = limitedAmmo.itemName;
            limitedAmmo.Select(false);
            itemManager.CollectItemFirstTime(itemName, false);
            LimitedAmmo.Add(itemName, limitedAmmo);
            GameEvents.instance.UpdateAmmo(itemName, limitedAmmo.actualAmmo, limitedAmmo.maxAmmo);
        }
        private void NormalShoot()
        {
            pool.EnableNextPoolObject();
        }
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
            var chargedBeam = itemManager.GetBeamPrefab(SelectedBeamName, true);
            pool.EnableChargedBeam(chargedBeam);
        }
        private void LimitedShoot()
        {
            pool.EnableNextPoolObject();
            bool hasAmmunition = ammunitionSelected.Take(1);
            if (!hasAmmunition) DisableAmmunitionSelectedAndSelectBeam(SelectedBeamName);
        }
        private void SetBomb()
        {
            bool powerBombSelected = TrySelectPowerBombsInsteadRegularBombs();

            if (!powerBombSelected)
                TrySelectBombs();
        }
        void TrySelectBombs()
        {
            if (inventory.HasItemSelected("bomb"))
                pool.EnableNextBombPoolObject();
        }
        bool TrySelectPowerBombsInsteadRegularBombs()
        {
            if (!AmmunitionExists("power_bomb"))
                return false;

            ammunitionSelected = LimitedAmmo["power_bomb"];

            if (!ammunitionSelected.IsSelected)
                return false;

            GameObject powerBomb = itemManager.GetAmmunitionPrefab("power_bomb");
            Instantiate(powerBomb, firePoint.position, Quaternion.identity);
            LimitedAmmo.TryGetValue("missile", out Ammunition lAmmo);
            LimitedAmmo.TryGetValue("super_missile", out Ammunition lAmmoSuperM);
            LimitedAmmo.TryGetValue("power_bomb", out Ammunition lAmmoSuperB);
            if (lAmmo?.actualAmmo >= 20 &&
                lAmmoSuperM?.actualAmmo >= 15 &&
                lAmmoSuperB?.actualAmmo >= 5)
            {
                PlayerEvents.current.CrystalFlash();
            }
            ammunitionSelected.Take(1);
            return true;
        }
        public void HandleBeamSelection(string beamName, bool isSelected)
        {
            switch (beamName)
            {
                case "ice_beam":
                    bool isSpazerSelected = itemManager.HasItemSelected("spazer_beam");
                    if (isSelected)
                    {
                        if (isSpazerSelected)
                            DisableAmmunitionSelectedAndSelectBeam("ice_spazer_beam");
                        else
                            DisableAmmunitionSelectedAndSelectBeam("ice_beam");
                    }
                    else
                    {
                        if (isSpazerSelected)
                            DisableAmmunitionSelectedAndSelectBeam("spazer_beam");
                        else
                            DisableAmmunitionSelectedAndSelectBeam("small_beam");
                    }
                    break;
                case "spazer_beam":
                    bool isIceSelected = itemManager.HasItemSelected("ice_beam");
                    if (isSelected)
                    {
                        if (isIceSelected)
                            DisableAmmunitionSelectedAndSelectBeam("ice_spazer_beam");
                        else
                            DisableAmmunitionSelectedAndSelectBeam("spazer_beam");
                    }
                    else
                    {
                        if (isIceSelected)
                            DisableAmmunitionSelectedAndSelectBeam("ice_beam");
                        else
                            DisableAmmunitionSelectedAndSelectBeam("small_beam");
                    }
                    break;
                case "plasma_beam":
                    if (isSelected)
                        DisableAmmunitionSelectedAndSelectBeam("plasma_beam");
                    else
                        DisableAmmunitionSelectedAndSelectBeam("small_beam");
                    break;
            }
        }
        public void SwitchAmmunitionStack(bool onMorpball)
        {
            if (onMorpball && currentStackSelection == SelectMorphAmmunition)
                return;
            if (!onMorpball && currentStackSelection == SelectRegularAmmunition)
                return;
            UnselectCurrentAmmunition();
            SelectBeam(SelectedBeamName);
            if (onMorpball)
            {
                currentStackSelection = SelectMorphAmmunition;
                onMorphStackSelected?.Invoke();
            }
            else
            {
                currentStackSelection = SelectRegularAmmunition;
                onRegularStackSelected?.Invoke();
            }
        }
        public void DisableInputWhilePlayerHurt()
        {
            cannonInput.SetFire(false);
        }
        public void TryResetAfterPlayerHurt()
        {
            if (!overheatIndicator.IsOverheated)
                cannonInput.SetFire(true);
        }
        public void LoadDefaultData(BaseData baseData)
        {
            SelectBeam("small_beam");

            if (baseData.ContainsMissiles())
            {
                InitialAmmunitionsSelected++;
                AddNewAmmunition("missile", baseData.missiles);
            }

            if (baseData.ContainsSupers())
            {
                InitialAmmunitionsSelected++;
                AddNewAmmunition("super_missile", baseData.superMissiles);
            }

            if (baseData.ContainsPowerBombs())
            {
                InitialAmmunitionsSelected++;
                AddNewAmmunition("power_bomb", baseData.powerBombs);
            }

            if (baseData.ContainsStickyBombs())
            {
                InitialAmmunitionsSelected++;
                AddNewAmmunition("sticky_bomb", baseData.stickyBombs);
            }

            InitStacks();

            currentStackSelection = SelectRegularAmmunition;
        }
        void InitStacks()
        {
            ammunitionKeysStack = new string[]{
                "missile","super_missile","sticky_bomb"
            };
            morphAmmunitionKeysStack = new string[]{
                "power_bomb"
            };
        }
        private void SelectBeam(string beamName)
        {
            SelectedBeamName = beamName;
            SetNormalShoot();
            GameObject gObj = itemManager.GetBeamPrefab(beamName);
            pool.InitializeBeamPool(gObj);
        }
        void UnselectCurrentAmmunition()
        {
            ammunitionSelected?.Select(false);
            ammunitionSelected = null;
        }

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
            CancelInvoke(nameof(SetBeamCharge));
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
                    if (ammunitionIndex >= 0)
                        SetLimitedShoot();
                    else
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
                if (isChargedAvailable && canShootBeams)
                {
                    StopCoroutine(nameof(CancelFire));
                    FireMode = ShootMode.Charging;
                    Charge(true);
                    Invoke(nameof(SetBeamCharge), 1.5f);
                }
            }
        }
        public void OnTabStart(InputAction.CallbackContext context)
        {
            if (context.interaction is PressInteraction)
                currentStackSelection();
        }
        public void OnTabPerform(InputAction.CallbackContext context)
        {
            if (context.interaction is HoldInteraction && ammunitionSelected != null)
            {
                UnselectCurrentAmmunition();
                SelectBeam(SelectedBeamName);
            }
        }

        public GameObject GetSelectedBeam()
        {
            return itemManager.GetBeamPrefab(SelectedBeamName);
        }


        public void LoadFromSaveFileData(PersistentData data)
        {
            SelectBeam(data.selectedBeam);
            currentStackSelection = SelectRegularAmmunition;
            InitStacks();
            InitialAmmunitionsSelected = data.initialAmmunitionsSelected;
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