using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using MetroidDX.Game;
using MetroidDX.Data;
using MetroidDX.Events;
using MetroidDX.Enemies;

namespace MetroidDX.Player.Health
{
    public class PlayerHealth : Health<int>, IFreezeable, IDataLoader
    {
        #region Properties
        [SerializeField] SkinSwapper skinSwapper;
        [SerializeField] Material freeze, defaultMaterial;
        [SerializeField] float invTime;
        [SerializeField] UnityEvent<int, int> supplyTextChange;
        public int healthRound { get => eTanks + 1; }
        public int currentETanks { get; private set; }
        private int CurrentHealth => (currentETanks + 1) * maxHealth - (maxHealth - health);
        public int healthDiff => healthRound * maxHealth - CurrentHealth;
        public int eTanks { get; set; }
        public int eReserves { get; private set; }
        public int eMaxReserves { get; private set; }
        public bool HasHealth => CurrentHealth > 0;
        private PlayerController player;
        private PersistentData data;
        public AudioClip damageClip;
        public bool invulnerable { get; set; }
        public bool freezed { get; set; }
        private bool freezeInvulnerablility;
        private Coroutine healingCoroutine;
        public bool isFullHealth => healthRound * health == healthRound * maxHealth;
        public bool unFreezing { get; set; }
        #endregion
        #region Unity Methods
        private void Start()
        {
            anim = GetComponentInChildren<Animator>();
            rb2d = GetComponent<Rigidbody2D>();
            audioSource = GetComponent<AudioSource>();
            player = GetComponent<PlayerController>();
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
                CancelInvoke("Unfreeze");
                StopAllCoroutines();
                Invoke("Unfreeze", 4f);
                _renderer.material = freeze;
                player.Freeze(true);
                freezed = freezeInvulnerablility = true;
                StartCoroutine(FreezeVisualFeedBack());
            }
        }
        public void LoadDefaultData(BaseData baseData)
        {
            baseData.SetHealthData(this);
        }
        public void Unfreeze()
        {
            Invoke("CanBeFreeze", 2.5f);
            _renderer.material = defaultMaterial;
            player.Freeze(false);
            freezed = false;
        }
        public void LoadHealth(PersistentData data)
        {
            this.data = data;
            eTanks = data.totalETanks;
            currentETanks = data.currentETanks;
            health = data.health;
            GameEvents.instance.UpdateHealth(health, currentETanks, healthRound);
        }
        public void AddEnergyReserve(int amount)
        {
            this.eReserves += amount;
            this.eMaxReserves += amount;
            supplyTextChange?.Invoke(this.eReserves, this.eMaxReserves);
        }
        public void ReserveHealing()
        {
            if (healingCoroutine == null && healthDiff > 0)
                healingCoroutine = StartCoroutine(nameof(Fill));
            else if (healingCoroutine != null)
            {
                StopCoroutine(healingCoroutine);
                healingCoroutine = null;
            }
        }
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Enemy"))
            {
                EnemyHealth enemyHealth = other.GetComponent<EnemyHealth>();
                if (!enemyHealth.inv.speedBooster && player.OnSpeedBooster)
                    enemyHealth.Take(999);
            }
        }
        private IEnumerator Fill()
        {
            while (this.eReserves > 0 && healthDiff > 0)
            {
                Add(1);
                this.eReserves--;
                supplyTextChange?.Invoke(this.eReserves, this.eMaxReserves);
                yield return new WaitForSecondsRealtime(.035f);
            }
            healingCoroutine = null;
        }
        /// <summary>
        /// Adds a tank to the total tanks count and refill the player health
        /// </summary>
        public void FillHealth(int eTanks = 1)
        {
            this.eTanks += eTanks;
            this.health = maxHealth;
            currentETanks = this.eTanks;
            GameEvents.instance.UpdateHealth(health, currentETanks, healthRound);
        }
        /// <summary>
        /// Sets damage to the player
        /// </summary>
        /// <param name="amount">amount of damage received</param>
        public override void Take(int amount)
        {
            if (!invulnerable)
            {
                invulnerable = true;
                SetDamage(amount);
            }
        }
        public void TakeByBurn(int damageAmount) => Damage(damageAmount, true);
        public void TakeByDrain(int damageAmount) => Damage(damageAmount, false);
        /// <summary>
        /// Adds health points to player health count
        /// </summary>
        /// <param name="amount">amount of health earned</param>
        public void Add(int amount)
        {
            health += amount;
            health = Mathf.Clamp(health, 0, maxHealth);
            if (health + amount > maxHealth && currentETanks < healthRound - 1)
            {
                int healthNext = health + amount - maxHealth;
                currentETanks++;
                health = healthNext;
            }
            GameEvents.instance.UpdateHealth(health, currentETanks, healthRound);
        }
        public void One()
        {
            health = 1;
            currentETanks = 0;
            GameEvents.instance.UpdateHealth(health, currentETanks, healthRound);
        }
        #endregion
        #region Private Methods
        private bool CrystalFlashHealth() => CurrentHealth <= 50;
        private IEnumerator InvulnerableFeedback()
        {
            yield return new WaitForSeconds(invTime);
            invulnerable = false;
            PlayerEvents.current.Vulnerable();
        }
        private void CanBeFreeze() => freezeInvulnerablility = false;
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
            StartCoroutine("InvulnerableFeedback");

            if (!audioSource.isPlaying)
            {
                audioSource.loop = false;
                audioSource.clip = damageClip;
                audioSource.Play();
            }
        }
        private void Damage(int amount, bool burnDamage = true)
        {
            if (skinSwapper.IsUsingVaria && burnDamage)
                return;
            if (skinSwapper.IsUsingGravity)
                amount = (int)(amount * 0.75f);

            health -= amount;
            if (CurrentHealth <= 0)
            {
                health = 0;
                GameEvents.instance.UpdateHealth(0, 0, 0);
                OnDeath();
                return;
            }
            else if (health + amount < amount && HasHealth)
            {
                currentETanks--;
                health = maxHealth - Mathf.Abs(health);
            }
            GameEvents.instance.UpdateHealth(health, currentETanks, healthRound);
        }
        private void OnDeath()
        {
            player.SetDeathState();
            CancelInvoke();
            StopAllCoroutines();
            PlayerEvents.current.PlayerDeathStart();
        }
        public void SetFullCapacity()
        {
            this.health = maxHealth;
            currentETanks = eTanks;
            GameEvents.instance.UpdateHealth(health, currentETanks, healthRound);
        }

        public override void SetDide(float side)
        {
        }
        #endregion
    }
}