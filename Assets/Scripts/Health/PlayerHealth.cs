using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using MetroidDX.Game;
using MetroidDX.Data;
using MetroidDX.Events;
using MetroidDX.Enemies;
using System.Collections.Generic;
using System.Linq;
using MetroidDX.Scriptables;

namespace MetroidDX.Player
{
    public class PlayerHealth : Health, IFreezeable, IDataLoader, IBurnable
    {
        #region Properties
        [SerializeField] SkinSwapper skinSwapper;
        [SerializeField] Material freeze, defaultMaterial;
        [SerializeField] UnityEvent<int, int> supplyTextChange;
        [SerializeField] UnityEvent enableHealthReserve;
        public int HealthRounds { get => ETanks + 1; }
        public int CurrentETanks { get; private set; }
        public bool HasMaxHealth => MyHealth * (CurrentETanks + 1) == HealthRounds * maxHealth;
        public int ETanks { get; set; }
        public int EReserves { get; private set; }
        public int EMaxReserves { get; private set; }
        public bool HasHealth => CurrentETanks > 0 || (MyHealth > 0 && CurrentETanks == 0);
        public bool HasEnoughtHealthForShineSpark => MyHealth * (CurrentETanks + 1) > 20;
        private PlayerController player;
        public AudioClip damageClip;
        public bool Invulnerable { get; set; }
        public bool freezed { get; set; }
        private bool freezeInvulnerablility;
        private Coroutine healingCoroutine, reserveFill;
        private Dictionary<int, Burn> burnCoroutines = new();
        public bool IsFullHealth => HealthRounds * MyHealth == HealthRounds * maxHealth;
        public bool unFreezing { get; set; }
        #endregion
        #region Unity Methods
        private void Start()
        {
            anim = GetComponentInChildren<Animator>();
            rb2d = GetComponent<Rigidbody2D>();
            audioSource = GetComponent<AudioSource>();
            player = GetComponent<PlayerController>();
            _renderer = GetComponentInChildren<SpriteRenderer>();
            PlayerEvents.current.OnVariaSelected += VariaSuitSelected;
        }
        private void OnEnable()
        {
            PlayerEvents.current.OnHealthFlash += CrystalFlashHealth;
        }
        private void OnDisable()
        {
            PlayerEvents.current.OnHealthFlash -= CrystalFlashHealth;
        }
        #endregion
        #region Public Methods
        public void FreezeMe()
        {
            if (!freezeInvulnerablility)
            {
                CancelInvoke(nameof(Unfreeze));
                StopAllCoroutines();
                Invoke(nameof(Unfreeze), 4f);
                _renderer.material = freeze;
                player.Freeze(true);
                freezed = freezeInvulnerablility = true;
                StartCoroutine(FreezeVisualFeedBack());
                PlayerEvents.current.Freezed(true);
            }
        }
        public void LoadDefaultData(BaseData baseData)
        {
            MyHealth = baseData.health;
            maxHealth = baseData.health;
            FillHealth(baseData.energyTanks);
        }
        public void Unfreeze()
        {
            Invoke(nameof(CanBeFreezed), 2.5f);
            _renderer.material = defaultMaterial;
            player.Freeze(false);
            freezed = false;
            PlayerEvents.current.Freezed(false);
        }
        public void AddEnergyReserve(int amount)
        {
            EReserves += amount;
            EMaxReserves += amount;
            supplyTextChange?.Invoke(EReserves, EMaxReserves);
            TryStartReserveFill();
        }
        IEnumerator FillReserve()
        {
            while (true)
            {
                yield return new WaitForSecondsRealtime(skinSwapper.CurrentReserveFillingRate);
                if (EReserves < EMaxReserves)
                {
                    EReserves++;
                    supplyTextChange?.Invoke(EReserves, EMaxReserves);
                }
            }
        }
        void TryStartReserveFill()
        {
            reserveFill ??= StartCoroutine(nameof(FillReserve));
        }
        public void ReserveHealing()
        {
            if (healingCoroutine == null && !HasMaxHealth)
            {
                healingCoroutine = StartCoroutine(nameof(Fill));
            }
            else if (healingCoroutine != null)
            {
                StopCoroutine(healingCoroutine);
                healingCoroutine = null;
            }
            TryStartReserveFill();
        }
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Enemy"))
            {
                bool hasHealth = other.TryGetComponent(out EnemyHealth enemyHealth);
                if (!hasHealth)
                    return;
                if (!enemyHealth.inv.speedBooster && player.IsSpeedBooster)
                    enemyHealth.Take(999);
            }
        }
        private IEnumerator Fill()
        {
            while (EReserves > 0 && !HasMaxHealth)
            {
                Add(1);
                EReserves--;
                supplyTextChange?.Invoke(EReserves, EMaxReserves);
                yield return new WaitForSecondsRealtime(.035f);
            }
            healingCoroutine = null;
        }
        /// <summary>
        /// Adds a tank to the total tanks count and refill the player health
        /// </summary>
        public void FillHealth(int eTanks = 1)
        {
            this.ETanks += eTanks;
            MyHealth = maxHealth;
            CurrentETanks = this.ETanks;
            GameEvents.instance.UpdateHealth(MyHealth, CurrentETanks, HealthRounds);
        }
        /// <summary>
        /// Sets damage to the player
        /// </summary>
        /// <param name="amount">amount of damage received</param>
        public override void Take(int amount)
        {
            if (!Invulnerable)
            {
                Invulnerable = true;
                SetDamage(amount);
            }
        }
        public IEnumerator HitByBurn(int amount, float rate, int originId, float time = 999)
        {
            float elapsedTime = 0;
            while (elapsedTime <= time)
            {
                if (Time.timeScale > 0)
                {
                    if (!audioSource.isPlaying)
                    {
                        if (audioSource.clip != damageClip)
                            audioSource.clip = damageClip;

                        audioSource.Play();
                    }
                    Damage(amount, true);
                }
                yield return new WaitForSeconds(rate);
                elapsedTime += rate;
            }
            burnCoroutines.Remove(originId);
        }
        public bool TakeByBurn(int amount, float rate, Burn burnClass, float time = 999)
        {
            if (burnClass.burnType == BurnType.Lava)
            {
                if (!skinSwapper.IsUsingVaria)
                {
                    AddBurnCoroutine();
                    return true;
                }
            }
            else
            {
                AddBurnCoroutine();
            }
            return false;

            void AddBurnCoroutine()
            {
                int originId = burnClass.originId;
                burnClass.BurnCoroutineAssociated = StartCoroutine(HitByBurn(amount, rate, originId, time));
                burnCoroutines.Add(burnClass.originId, burnClass);
            }
        }
        public void StopBurn(int id)
        {
            if (burnCoroutines.ContainsKey(id))
            {
                StopCoroutine(burnCoroutines[id].BurnCoroutineAssociated);
                burnCoroutines.Remove(id);
            }
        }
        public void VariaSuitSelected(bool isSelected)
        {
            if (isSelected)
            {
                List<Burn> burningByLavaCoroutines = burnCoroutines
                                            .Values
                                            .Where(x => x.burnType == BurnType.Lava)
                                            .ToList();
                burningByLavaCoroutines.ForEach(item =>
                {
                    StopCoroutine(item.BurnCoroutineAssociated);
                    burnCoroutines.Remove(item.originId);
                });
            }
        }
        /// <summary>
        /// Adds health points to player health count
        /// </summary>
        /// <param name="amount">amount of health earned</param>
        public void Add(int amount)
        {
            MyHealth += amount;
            if (MyHealth >= maxHealth)
                MyHealth = 100;
            if (MyHealth + amount > maxHealth && CurrentETanks < HealthRounds - 1)
            {
                int healthNext = MyHealth + amount - maxHealth;
                CurrentETanks++;
                MyHealth = healthNext;
            }
            GameEvents.instance.UpdateHealth(MyHealth, CurrentETanks, HealthRounds);
        }
        public void HugeHit()
        {
            MyHealth = 30;
            CurrentETanks = 0;
            GameEvents.instance.UpdateHealth(MyHealth, CurrentETanks, HealthRounds);
        }
        #endregion
        #region Private Methods
        private bool CrystalFlashHealth() => MyHealth <= 50 && CurrentETanks == 0;
        private IEnumerator InvulnerableFeedback()
        {
            StartCoroutine(InvulnerableFade());
            yield return new WaitForSeconds(skinSwapper.CurrentInvulnerableTime);
            StopCoroutine(InvulnerableFade());
            Invulnerable = false;
            _renderer.material.SetFloat("_Fade", 0);
            PlayerEvents.current.Vulnerable();
        }
        private IEnumerator InvulnerableFade()
        {
            while (Invulnerable)
            {
                _renderer.material.SetFloat("_Fade", .2f);
                for (int i = 0; i < 12; i++)
                    yield return new WaitForEndOfFrame();
                _renderer.material.SetFloat("_Fade", .3f);
                for (int i = 0; i < 12; i++)
                    yield return new WaitForEndOfFrame();
                _renderer.material.SetFloat("_Fade", .4f);
                for (int i = 0; i < 12; i++)
                    yield return new WaitForEndOfFrame();
            }
            _renderer.material.SetFloat("_Fade", 0);
        }
        private void CanBeFreezed() => freezeInvulnerablility = false;
        public IEnumerator FreezeVisualFeedBack()
        {
            _renderer.color = _renderer.color.Default();
            yield return new WaitForSeconds(2f);
            while (freezed)
            {
                for (float i = 1; i >= 0.5f; i -= .5f)
                {
                    Color color = _renderer.color;
                    _renderer.color = color.SetColorRGB(i);
                    yield return new WaitForSeconds(0.05f);
                }
                for (float i = 0.5f; i <= 1; i += .5f)
                {
                    Color color = _renderer.color;
                    _renderer.color = color.SetColorRGB(i);
                    yield return new WaitForSeconds(0.05f);
                }
            }
        }

        private void SetDamage(int amount)
        {
            Damage(amount, false);
            StartCoroutine(nameof(InvulnerableFeedback));

            if (!audioSource.isPlaying)
            {
                audioSource.loop = false;
                audioSource.clip = damageClip;
                audioSource.Play();
            }
        }
        private void Damage(int amount, bool burnDamage = true)
        {
            if (!burnDamage)
                amount = (int)(amount - (float)amount * skinSwapper.CurrentDefense);

            MyHealth -= amount;
            if (!HasHealth)
            {
                MyHealth = 0;
                GameEvents.instance.UpdateHealth(0, 0, 0);
                OnDeath();
                return;
            }
            else
            {
                if (MyHealth <= 0)
                {
                    MyHealth = maxHealth - Mathf.Abs(MyHealth);
                    CurrentETanks--;
                }
            }
            GameEvents.instance.UpdateHealth(MyHealth, CurrentETanks, HealthRounds);
        }
        private new void OnDeath()
        {
            player.SetDeathState();
            CancelInvoke();
            StopAllCoroutines();
            PlayerEvents.current.PlayerDeathStart();
        }
        public void SetFullCapacity()
        {
            MyHealth = maxHealth;
            CurrentETanks = ETanks;
            GameEvents.instance.UpdateHealth(MyHealth, CurrentETanks, HealthRounds);
        }

        public override void SetDide(float side)
        {
        }

        public void LoadFromSaveFileData(PersistentData data)
        {
            ETanks = data.totalETanks;
            CurrentETanks = data.currentETanks;
            MyHealth = data.health;
            maxHealth = data.maxHealth;
            EMaxReserves = data.eMaxReserves;
            EReserves = data.eReserves;
            enableHealthReserve?.Invoke();
            if (EMaxReserves > 0)
            {
                supplyTextChange?.Invoke(this.EReserves, this.EMaxReserves);
                TryStartReserveFill();
            }
            GameEvents.instance.UpdateHealth(MyHealth, CurrentETanks, HealthRounds);
        }

        #endregion
    }
}