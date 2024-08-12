using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using MetroidDX.Game;
using MetroidDX.Data;
using MetroidDX.Events;
using MetroidDX.Enemies;
using MetroidDX.Scriptables;

namespace MetroidDX.Player
{
    public class PlayerHealth : Health, IFreezeable, IDataLoader
    {
        #region Properties
        [SerializeField] SkinSwapper skinSwapper;
        [SerializeField] Material freeze, defaultMaterial;
        [SerializeField] UnityEvent<int, int> supplyTextUpdate;
        [SerializeField] UnityEvent activateEnergyReserves;
        private PlayerRunningController runningController;
        public EnergyReserves energyReserves { get; private set; } = null;
        public HealthStats stats { get; private set; } = null;
        public AudioClip damageClip;
        public bool Invulnerable { get; set; }
        public bool IsFreezed { get; set; }
        private Coroutine healingCoroutine;
        public bool unFreezing { get; set; }
        #endregion
        #region Unity Methods
        private void Start()
        {
            runningController = GetComponent<PlayerRunningController>();
            audioSource = GetComponent<AudioSource>();
            _renderer = GetComponentInChildren<SpriteRenderer>();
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
        public bool FreezeMe(int damage)
        {
            if (!IsFreezed)
            {
                Take(damage);
                StopAllCoroutines();
                StartCoroutine(FreezeVisualFeedBack());
                Invoke(nameof(Unfreeze), 4f);
                Invulnerable = false;
                _renderer.material = freeze;
                GetComponent<PlayerController>().Freeze(true);
                IsFreezed = true;
                PlayerEvents.current.Freezed(true);
            }
            return IsFreezed;
        }
        public void LoadDefaultData(BaseData baseData)
        {
            MyHealth = baseData.health;
            maxHealth = baseData.health;
            stats = new(baseData.energyTanks, MyHealth, maxHealth);
            GameEvents.instance.UpdateHealth(MyHealth, stats);
        }
        public void Unfreeze()
        {
            _renderer.material = defaultMaterial;
            GetComponent<PlayerController>().Freeze(false);
            IsFreezed = false;
            PlayerEvents.current.Freezed(false);
        }
        public void AddEnergyReserve(int amount)
        {

            if (energyReserves == null)
            {
                activateEnergyReserves?.Invoke();
                energyReserves = new(amount);
                StartCoroutine(FillReserve(energyReserves));
            }
            else
            {
                energyReserves.AddEnergyReservesAmount(amount);
            }
            supplyTextUpdate?.Invoke(energyReserves.TotalEnergyReserves, energyReserves.MaxEnergyReserves);
        }
        public void ReserveHealing()
        {
            if (healingCoroutine == null && !stats.HasMaxHealth())
            {
                healingCoroutine = StartCoroutine(FillEnergy(energyReserves));
            }
            else if (healingCoroutine != null)
            {
                StopCoroutine(healingCoroutine);
            }
        }
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag(Utilities.enemyTag))
            {
                bool hasHealth = other.TryGetComponent(out EnemyHealth enemyHealth);
                if (!hasHealth)
                    return;
                if (!enemyHealth.inv.speedBooster && runningController.IsSpeedBoosterActivated)
                    enemyHealth.Take(999);
            }
        }
        private IEnumerator FillReserve(EnergyReserves energyReserves)
        {
            while (true)
            {
                if (!energyReserves.HasMaxEnergyReserves())
                {
                    int energy = energyReserves.TotalEnergyReserves++;
                    int maxEnergy = energyReserves.MaxEnergyReserves;
                    supplyTextUpdate?.Invoke(energy, maxEnergy);
                }
                yield return new WaitForSecondsRealtime(skinSwapper.CurrentReserveFillingRate);
            }
        }
        private IEnumerator FillEnergy(EnergyReserves energyReserves)
        {
            int maxEnergy = energyReserves.MaxEnergyReserves;
            while (energyReserves.TotalEnergyReserves > 0 && !stats.HasMaxHealth())
            {
                Add(1);
                int energy = energyReserves.TotalEnergyReserves--;
                supplyTextUpdate?.Invoke(energy, maxEnergy);
                yield return new WaitForSecondsRealtime(.02f);
            }
            healingCoroutine = null;
        }
        /// <summary>
        /// Adds a energy tank to count
        /// </summary>
        public void FillHealth(int eTanks = 1)
        {
            MyHealth = stats.AddEnergyTankCapacity(eTanks);
            GameEvents.instance.UpdateHealth(MyHealth, stats);
        }
        /// <summary>
        /// Sets damage to the player. If player is freezed, the player will receive the damage avoiding the invulnerable status.
        /// </summary>
        /// <param name="amount">amount of damage received</param>
        public override void Take(int amount)
        {
            if (IsFreezed)
            {
                ApplyDamage(amount, false);
                PlayDamageClip();
                return;
            }
            if (!Invulnerable)
            {
                Invulnerable = true;
                ApplyDamage(amount, false);
                StartInvulnerableFeedback();
                PlayDamageClip();
            }
        }
        void PlayDamageClip()
        {
            if (!audioSource.isPlaying)
            {
                audioSource.loop = false;
                audioSource.clip = damageClip;
                audioSource.Play();
            }
        }
        /// <summary>
        /// Sets burn damage to the player
        /// </summary>
        /// <param name="amount">amount of damage received</param>
        public void Burn(int amount)
        {
            SetBurnDamage(amount);
            StartInvulnerableFeedback();
        }
        public bool TryApplyBurnEffect(BurnType burnEffect)
        {
            return burnEffect switch
            {
                BurnType.Lava => !skinSwapper.IsUsingVaria,
                BurnType.Drain => !inv.drain,
                BurnType.Poison => !inv.poison,
                _ => true,
            };
        }
        /// <summary>
        /// Adds health points to player health count
        /// </summary>
        /// <param name="amount">amount of health earned</param>
        public bool Add(int amount)
        {
            if (stats.HasMaxHealth())
                return true;
            MyHealth = stats.AddHealth(amount);
            GameEvents.instance.UpdateHealth(MyHealth, stats);
            return false;
        }
        public void HugeHit()
        {
            MyHealth = stats.HugeHit();
            GameEvents.instance.UpdateHealth(MyHealth, stats);
        }
        #endregion
        #region Private Methods
        private void StartInvulnerableFeedback()
        {
            StartCoroutine(nameof(InvulnerableFeedback));
        }
        private bool CrystalFlashHealth() => MyHealth <= 50 && !stats.HasEnergyTank();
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
                for (int i = 1; i < 4; i++)
                {
                    _renderer.material.SetFloat("_Fade", i * .1f);
                    yield return new WaitForSeconds(.1f);
                }
            }
            _renderer.material.SetFloat("_Fade", 0);
        }
        public IEnumerator FreezeVisualFeedBack()
        {
            _renderer.color = _renderer.color.Default();
            yield return new WaitForSeconds(2f);
            while (IsFreezed)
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
        private void SetBurnDamage(int amount)
        {
            ApplyDamage(amount, true);
            PlayDamageClip();
        }
        private void ApplyDamage(int amount, bool burnDamage = true)
        {
            if (!stats.HasHealth())
                return;
            if (!burnDamage)
                amount = (int)(amount - (float)amount * skinSwapper.CurrentDefense);


            (int newHealth, bool isDead) = stats.TakeHealth(amount);
            MyHealth = newHealth;

            if (isDead)
                OnDeath();

            GameEvents.instance.UpdateHealth(MyHealth, stats);
        }
        private new void OnDeath()
        {
            Unfreeze();
            PlayerEvents.current.PlayerDeathStart();

            CancelInvoke();
            StopAllCoroutines();
            Destroy(this);
        }
        public void SetFullCapacity()
        {
            MyHealth = stats.RefillHealth();
            GameEvents.instance.UpdateHealth(MyHealth, stats);
        }

        public override void OnSideDamage(float side)
        {
        }

        public void LoadFromSaveFileData(PersistentData data)
        {
            stats = data.healthStats;
            maxHealth = stats.MaxHealth;
            MyHealth = stats.CurrentHealth;
            if (data.energyReserves != null)
            {
                activateEnergyReserves?.Invoke();
                energyReserves = data.energyReserves;
                StartCoroutine(FillReserve(energyReserves));
            }
            GameEvents.instance.UpdateHealth(MyHealth, stats);
        }

        #endregion

    }
}